using System;
using System.Reflection;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace ExtraSlots.Compatibility;

internal static class PathOfValheimanCompat
{
    internal const string GUID = "treextr.pathofvalheiman";

    private static ConfigEntry<bool> showSkillsButton;
    private static ConfigEntry<Vector2> skillsButtonOffset;

    private static ConstructorInfo boardConstructor;
    private static FieldInfo currentBoard;
    private static PropertyInfo boardRoot;
    private static MethodInfo showBoard, fitBoard, tickBoard, disposeBoard;
    private static Func<bool> enchantOpen;
    private static Action closeEnchant;
    private static bool available;
    private static SkillsView view;

    internal static void CheckForCompatibility()
    {
        showSkillsButton = ExtraSlots.instance.Config.Bind("Mods compatibility", "Path of Valheiman - Show Skills button", true,
            "Show the Skills button below the equipment panel when Path of Valheiman is installed.");
        skillsButtonOffset = ExtraSlots.instance.Config.Bind("Mods compatibility", "Path of Valheiman - Skills button offset", Vector2.zero,
            "Offset from the default Skills button position. Positive X moves the button right. Positive Y moves it down.");
        showSkillsButton.SettingChanged += (sender, args) => view?.UpdateButtonVisibility();
        skillsButtonOffset.SettingChanged += (sender, args) => UpdateButtonPosition();

        if (ExtraSlots.IsDedicated || !Chainloader.PluginInfos.TryGetValue(GUID, out var plugin))
            return;

        try
        {
            Assembly assembly = plugin.Instance.GetType().Assembly;
            Type boardType = assembly.GetType("PassiveTree.Gems.GemBoardPanel", true);
            boardConstructor = AccessTools.Constructor(boardType, new[] { typeof(RectTransform), typeof(TMP_FontAsset), typeof(InventoryGui) })
                ?? throw new MissingMethodException(boardType.FullName, ".ctor");
            currentBoard = AccessTools.DeclaredField(boardType, "Current");
            boardRoot = AccessTools.DeclaredProperty(boardType, "Root");
            if (currentBoard == null || !currentBoard.IsStatic || currentBoard.FieldType != boardType
                || boardRoot == null || boardRoot.PropertyType != typeof(RectTransform))
                throw new MissingMemberException(boardType.FullName, "Current/Root");

            showBoard = RequireMethod(boardType, "Show", false, typeof(bool));
            fitBoard = RequireMethod(boardType, "Fit", false, typeof(Vector2), typeof(Vector2));
            tickBoard = RequireMethod(boardType, "Tick", false, typeof(Player));
            disposeBoard = RequireMethod(boardType, "Dispose", false);
            MethodInfo showSkills = RequireMethod(assembly.GetType("PassiveTree.Gear.Module", true), "ShowSkills", true);

            Type enchantType = assembly.GetType("PassiveTree.UI.EnchantWindow", true);
            FieldInfo enchantField = AccessTools.DeclaredField(enchantType, "open");
            if (enchantField == null || !enchantField.IsStatic || enchantField.FieldType != typeof(bool))
                throw new MissingFieldException(enchantType.FullName, "open");
            closeEnchant = (Action)Delegate.CreateDelegate(typeof(Action), RequireMethod(enchantType, "Close", true));
            enchantOpen = () => (bool)enchantField.GetValue(null);

            Harmony harmony = ExtraSlots.instance.harmony;
            harmony.Patch(showSkills, postfix: Patch(nameof(ShowSkillsPostfix)));
            harmony.Patch(AccessTools.Method(typeof(InventoryGui), nameof(InventoryGui.Update)),
                postfix: Patch(nameof(UpdatePostfix)));
            harmony.Patch(AccessTools.Method(typeof(InventoryGui), nameof(InventoryGui.Show)),
                prefix: Patch(nameof(ShowPrefix)));
            harmony.Patch(AccessTools.Method(typeof(InventoryGui), nameof(InventoryGui.Hide)),
                postfix: Patch(nameof(HidePostfix)));
            harmony.Patch(AccessTools.Method(typeof(InventoryGui), nameof(InventoryGui.OnDestroy)),
                prefix: Patch(nameof(DestroyPrefix)));
            HarmonyMethod blockCrafting = new HarmonyMethod(AccessTools.DeclaredMethod(typeof(PathOfValheimanCompat), nameof(AllowCrafting)))
                { before = new[] { GUID }, priority = Priority.First };
            harmony.Patch(AccessTools.Method(typeof(InventoryGui), nameof(InventoryGui.OnCraftPressed)),
                prefix: blockCrafting);
            harmony.Patch(AccessTools.Method(typeof(InventoryGui), nameof(InventoryGui.OnRepairPressed)),
                prefix: blockCrafting);
            harmony.Patch(AccessTools.Method(typeof(InventoryGui), nameof(InventoryGui.UpdateRecipeGamepadInput)),
                prefix: blockCrafting);
            available = true;
            ExtraSlots.LogInfo("Path of Valheiman Skills compatibility enabled.");
        }
        catch (Exception error)
        {
            ExtraSlots.LogWarning($"Path of Valheiman Skills compatibility unavailable: {error.GetBaseException().Message}");
        }
    }

    private static HarmonyMethod Patch(string name) =>
        new HarmonyMethod(AccessTools.DeclaredMethod(typeof(PathOfValheimanCompat), name)) { after = new[] { GUID }, priority = Priority.Last };

    private static MethodInfo RequireMethod(Type type, string name, bool isStatic, params Type[] args)
    {
        MethodInfo method = AccessTools.DeclaredMethod(type, name, args);
        if (method == null || method.IsStatic != isStatic || method.ReturnType != typeof(void))
            throw new MissingMethodException(type.FullName, name);
        return method;
    }

    private static SkillsView GetView(InventoryGui gui, Player player)
    {
        if (view != null && (view.Gui != gui || view.Player != player))
            ReleaseView();
        return view ??= new SkillsView(gui, player);
    }

    internal static void UpdateButtonPosition() => view?.PositionButton();

    private static void UpdatePostfix(InventoryGui __instance)
    {
        if (!available)
            return;

        Player player = Player.m_localPlayer;
        if (view != null && (view.Gui != __instance || view.Player != player))
            ReleaseView();

        if (!player || player.IsDead() || !__instance.m_animator.GetBool("visible"))
            return;

        SkillsView current = GetView(__instance, player);
        if (current.Failed)
            return;

        try
        {
            current.EnsureButton();
            current.Update();
        }
        catch (Exception error)
        {
            current.Fail(error);
        }
    }

    // Awakening Chisel uses PoV's own entry point. Do not replace its unlock logic.
    private static void ShowSkillsPostfix()
    {
        InventoryGui gui = InventoryGui.instance;
        Player player = Player.m_localPlayer;
        if (!available || !gui || !player || player.IsDead() || !gui.m_animator.GetBool("visible"))
            return;

        GetView(gui, player).OpenSkills();
    }

    private static bool AllowCrafting(InventoryGui __instance) =>
        view == null || view.Gui != __instance || !view.Open;

    private static void ShowPrefix(InventoryGui __instance) => CloseFor(__instance);
    private static void HidePostfix(InventoryGui __instance) => CloseFor(__instance);

    private static void CloseFor(InventoryGui gui)
    {
        if (view != null && view.Gui == gui)
            view.CloseSkills();
    }

    private static void DestroyPrefix(InventoryGui __instance)
    {
        if (view != null && view.Gui == __instance)
            ReleaseView();
    }

    private static void ReleaseView()
    {
        SkillsView old = view;
        view = null;
        old?.Dispose();
    }

    internal static void Shutdown()
    {
        available = false;
        ReleaseView();
    }

    private sealed class SkillsView
    {
        internal readonly InventoryGui Gui;
        internal readonly Player Player;
        internal bool Open { get; private set; }
        internal bool Failed { get; private set; }

        private Button button;
        private RectTransform buttonRect;
        private TMP_Text label;
        private RectTransform host;
        private object board;
        private Action<bool> show;
        private Action<Vector2, Vector2> fit;
        private Action<Player> tick;
        private Action dispose;
        private Vector2 fittedSize;

        private CanvasGroup craftingGroup;
        private bool ownsCraftingGroup;
        private bool masked;
        private float originalAlpha;
        private bool originalInteractable, originalRaycasts;

        internal SkillsView(InventoryGui gui, Player player)
        {
            Gui = gui;
            Player = player;
        }

        private bool CanOpen => Gui.m_animator.GetBool("visible") && Gui.m_crafting.gameObject.activeInHierarchy
            && Gui.m_craftTimer < 0f && Gui.m_dragItem == null && !Gui.m_splitDialog.IsActive;

        internal void EnsureButton()
        {
            if (button || !showSkillsButton.Value || !EquipmentPanel.equipmentBackground)
                return;

            // Create a text button using the native Craft tab's visual style.
            Button source = Gui.m_tabCraft;
            buttonRect = new GameObject("ExtraSlots PoV Skills", typeof(RectTransform), typeof(Image), typeof(Button))
                .GetComponent<RectTransform>();
            buttonRect.SetParent(Gui.m_player, false);
            buttonRect.gameObject.layer = Gui.m_player.gameObject.layer;
            buttonRect.anchorMin = buttonRect.anchorMax = buttonRect.pivot = new Vector2(0f, 1f);
            buttonRect.sizeDelta = new Vector2(90f, 30f);

            button = buttonRect.GetComponent<Button>();
            Image image = buttonRect.GetComponent<Image>();
            Image sourceImage = source.image;
            image.sprite = sourceImage.sprite;
            image.type = sourceImage.type;
            image.material = sourceImage.material;
            image.color = sourceImage.color;
            image.pixelsPerUnitMultiplier = sourceImage.pixelsPerUnitMultiplier;
            button.targetGraphic = image;
            button.colors = source.colors;
            button.spriteState = source.spriteState;
            button.transition = source.transition == Selectable.Transition.SpriteSwap
                ? Selectable.Transition.SpriteSwap : Selectable.Transition.ColorTint;
            button.navigation = new Navigation { mode = Navigation.Mode.None };

            label = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TMP_Text>();
            label.gameObject.layer = button.gameObject.layer;
            label.rectTransform.SetParent(buttonRect, false);
            label.rectTransform.anchorMin = Vector2.zero;
            label.rectTransform.anchorMax = Vector2.one;
            label.rectTransform.offsetMin = new Vector2(3f, 2f);
            label.rectTransform.offsetMax = new Vector2(-3f, -2f);
            TMP_Text sourceLabel = source.GetComponentInChildren<TMP_Text>(true);
            label.font = sourceLabel.font;
            label.color = sourceLabel.color;
            label.fontSize = 16f;
            label.enableAutoSizing = true;
            label.fontSizeMin = 10f;
            label.fontSizeMax = 16f;
            label.alignment = TextAlignmentOptions.Center;
            label.raycastTarget = false;
            UpdateLabel();
            PositionButton();
            button.onClick.AddListener(ToggleSkills);
        }

        internal void PositionButton()
        {
            RectTransform panel = EquipmentPanel.equipmentBackground;
            if (!buttonRect || !panel || panel.parent != buttonRect.parent)
                return;

            // The equipment background is centered on its rectangle with top-left anchors.
            Vector2 offset = skillsButtonOffset.Value;
            buttonRect.anchoredPosition = panel.anchoredPosition
                + new Vector2(-panel.sizeDelta.x * 0.5f - 5f + offset.x, -panel.sizeDelta.y * 0.5f - 10f - offset.y);
        }

        internal void UpdateButtonVisibility()
        {
            if (!showSkillsButton.Value)
                CloseSkills();

            if (button)
                button.gameObject.SetActive(showSkillsButton.Value);
        }

        private void UpdateLabel()
        {
            if (label)
                label.text = Open ? Localization.instance.Localize("$hud_crafting") : "Skills";
        }

        private void ToggleSkills()
        {
            if (Open)
                CloseSkills();
            else
                OpenSkills();
        }

        internal void OpenSkills()
        {
            if (Failed || Open || !CanOpen)
                return;

            try
            {
                if (enchantOpen())
                {
                    closeEnchant();
                    Gui.OnTabCraftPressed();
                }

                if (board == null)
                    CreateBoard();

                host.gameObject.SetActive(true);
                SyncBoardRect(forceFit: true);
                MaskCrafting();
                Open = true;
                show(true);
                UpdateLabel();
            }
            catch (Exception error)
            {
                Fail(error);
            }
        }

        private void CreateBoard()
        {
            // PoV owns a singleton. Do not take over a board created by another host.
            if (currentBoard.GetValue(null) != null)
                throw new InvalidOperationException("Path of Valheiman already has a Skills panel.");

            RectTransform craft = Gui.m_crafting;
            host = new GameObject("ExtraSlots PoV Gem Board", typeof(RectTransform)).GetComponent<RectTransform>();
            host.gameObject.layer = craft.gameObject.layer;
            host.SetParent(craft.parent, false);
            host.SetSiblingIndex(craft.GetSiblingIndex() + 1);
            SyncBoardRect(forceFit: false);

            try
            {
                TMP_FontAsset font = Gui.m_tabCraft.GetComponentInChildren<TMP_Text>(true).font;
                board = boardConstructor.Invoke(new object[] { host, font, Gui });
                dispose = (Action)Delegate.CreateDelegate(typeof(Action), board, disposeBoard);
                show = (Action<bool>)Delegate.CreateDelegate(typeof(Action<bool>), board, showBoard);
                fit = (Action<Vector2, Vector2>)Delegate.CreateDelegate(typeof(Action<Vector2, Vector2>), board, fitBoard);
                tick = (Action<Player>)Delegate.CreateDelegate(typeof(Action<Player>), board, tickBoard);
            }
            catch
            {
                // A failed constructor may have published Current before finishing its UI.
                if (board == null)
                {
                    object partial = currentBoard.GetValue(null);
                    if (partial != null && boardRoot.GetValue(partial) is RectTransform root && root && root.IsChildOf(host))
                        board = partial;
                }
                throw;
            }
        }

        private void SyncBoardRect(bool forceFit)
        {
            RectTransform craft = Gui.m_crafting;
            if (host.anchorMin != craft.anchorMin) host.anchorMin = craft.anchorMin;
            if (host.anchorMax != craft.anchorMax) host.anchorMax = craft.anchorMax;
            if (host.pivot != craft.pivot) host.pivot = craft.pivot;
            if (host.sizeDelta != craft.sizeDelta) host.sizeDelta = craft.sizeDelta;
            if (host.anchoredPosition3D != craft.anchoredPosition3D) host.anchoredPosition3D = craft.anchoredPosition3D;
            if (host.localScale != craft.localScale) host.localScale = craft.localScale;
            if (host.localRotation != craft.localRotation) host.localRotation = craft.localRotation;

            Vector2 size = host.rect.size;
            if (fit != null && (forceFit || fittedSize != size))
            {
                fit(Vector2.zero, size);
                fittedSize = size;
            }
        }

        internal void Update()
        {
            if (button && showSkillsButton.Value)
                button.interactable = Open || CanOpen;

            if (!Open)
                return;

            SyncBoardRect(forceFit: false);
            tick(Player);
        }

        private void MaskCrafting()
        {
            if (!craftingGroup)
            {
                craftingGroup = Gui.m_crafting.GetComponent<CanvasGroup>();
                if (!craftingGroup)
                {
                    craftingGroup = Gui.m_crafting.gameObject.AddComponent<CanvasGroup>();
                    ownsCraftingGroup = true;
                }
            }

            originalAlpha = craftingGroup.alpha;
            originalInteractable = craftingGroup.interactable;
            originalRaycasts = craftingGroup.blocksRaycasts;
            masked = true;
            craftingGroup.alpha = 0f;
            craftingGroup.interactable = false;
            craftingGroup.blocksRaycasts = false;
        }

        private void RestoreCrafting()
        {
            if (!masked)
                return;

            masked = false;
            if (craftingGroup)
            {
                craftingGroup.alpha = originalAlpha;
                craftingGroup.interactable = originalInteractable;
                craftingGroup.blocksRaycasts = originalRaycasts;
            }
        }

        private void CloseBoard()
        {
            bool wasOpen = Open;
            Open = false;
            try
            {
                if (wasOpen)
                    show(false);
            }
            finally
            {
                RestoreCrafting();
                if (host)
                    host.gameObject.SetActive(false);
                UpdateLabel();
            }
        }

        internal void CloseSkills()
        {
            if (!Open)
                return;
            try { CloseBoard(); }
            catch (Exception error) { Fail(error); }
        }

        internal void Fail(Exception error)
        {
            Failed = true;
            ExtraSlots.LogWarning($"Path of Valheiman Skills panel unavailable: {error.GetBaseException().Message}");
            Dispose();
        }

        internal void Dispose()
        {
            try { CloseBoard(); }
            catch (Exception error) { ExtraSlots.LogWarning($"Path of Valheiman Skills panel close failed: {error.GetBaseException().Message}"); }

            try
            {
                if (dispose != null)
                    dispose();
                else if (board != null)
                    disposeBoard.Invoke(board, null);
            }
            catch (Exception error)
            {
                ExtraSlots.LogWarning($"Path of Valheiman Skills panel disposal failed: {error.GetBaseException().Message}");
            }
            finally
            {
                if (host) Object.Destroy(host.gameObject);
                if (buttonRect) Object.Destroy(buttonRect.gameObject);
                if (ownsCraftingGroup && craftingGroup) Object.Destroy(craftingGroup);
                host = null;
                button = null;
                buttonRect = null;
                label = null;
                board = null;
                show = null;
                fit = null;
                tick = null;
                dispose = null;
                craftingGroup = null;
            }
        }
    }
}
