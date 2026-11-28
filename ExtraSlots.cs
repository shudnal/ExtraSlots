using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using HarmonyLib;
using ConditionalConfigSync;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;

namespace ExtraSlots
{
    [BepInIncompatibility("aedenthorn.ExtendedPlayerInventory")]
    [BepInIncompatibility("Azumatt.AzuExtendedPlayerInventory")]
    [BepInIncompatibility("com.bruce.valheim.comfyquickslots")]
    [BepInIncompatibility("randyknapp.mods.equipmentandquickslots")]
    [BepInIncompatibility("moreslots")]
    [BepInIncompatibility("randyknapp.mods.auga")]
    [BepInIncompatibility("toombe.EquipMultipleUtilityItemsUpdate")] // https://thunderstore.io/c/valheim/p/JackFrostCC/ToombeEquipMultipleUtilityItemsUnofficialUpdate/
    [BepInIncompatibility("aedenthorn.EquipMultipleUtilityItems")] // https://www.nexusmods.com/valheim/mods/1348
    [BepInDependency(Compatibility.EpicLootCompat.GUID, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(Compatibility.BetterArcheryCompat.GUID, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(Compatibility.ValheimPlusCompat.GUID, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(Compatibility.PlantEasilyCompat.GUID, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(Compatibility.BetterProgressionCompat.GUID, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(Compatibility.AzuAutoStore.GUID, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(Compatibility.QuickStackStore.GUID, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(Compatibility.BBHCompat.GUID, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(Compatibility.SimpleSort.GUID, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(Compatibility.Recycle_N_Reclaim.GUID, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(Compatibility.RequipMeCompat.GUID, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(Compatibility.ZenUICompat.GUID, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(Compatibility.PathOfValheimanCompat.GUID, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("_shudnal.ConditionalConfigSync", BepInDependency.DependencyFlags.HardDependency)]
    [BepInPlugin(pluginID, pluginName, pluginVersion)]
    public class ExtraSlots : BaseUnityPlugin
    {
        public const string pluginID = "shudnal.ExtraSlots";
        public const string pluginName = "Extra Slots";
        public const string pluginVersion = "1.2.24";

        internal readonly Harmony harmony = new Harmony(pluginID);

        internal static readonly ConfigSync configSync = new ConfigSync(pluginID) { DisplayName = pluginName, CurrentVersion = pluginVersion, MinimumRequiredVersion = pluginVersion, ModRequired = false };

        internal static ExtraSlots instance;

        internal static ConfigEntry<bool> configLocked;
        internal static ConfigEntry<bool> loggingEnabled;
        internal static ConfigEntry<bool> loggingDebugEnabled;

        public static ConfigEntry<bool> fixContainerPosition;
        public static ConfigEntry<bool> hotbarPreventStackAll;
        public static ConfigEntry<bool> preventAutoPickup;

        public static ConfigEntry<int> extraRows;
        public static ConfigEntry<int> quickSlotsAmount;
        public static ConfigEntry<int> extraUtilitySlotsAmount;
        public static ConfigEntry<bool> regularEquipmentSlotsEnabled;
        public static ConfigEntry<bool> foodSlotsEnabled;
        public static ConfigEntry<bool> miscSlotsEnabled;
        public static ConfigEntry<bool> ammoSlotsEnabled;
        public static ConfigEntry<bool> backupEnabled;
        public static ConfigEntry<string> preventUniqueUtilityItemsEquip;
        public static ConfigEntry<bool> useSingleHotbarItem;
        public static ConfigEntry<bool> showExtraUtilityItems;
        public static ConfigEntry<bool> customSlotItemsCanUseRegularEquipmentSlots;

        public static ConfigEntry<bool> slotsTombstoneAutoEquipWeaponShield;
        public static ConfigEntry<bool> slotsTombstoneAutoEquipEnabled;
        public static ConfigEntry<bool> slotsTombstoneAutoEquipCarryWeightItemsEnabled;
        public static ConfigEntry<bool> slotsTombstoneAutoEquipManualTakeAll;
        
        public static ConfigEntry<string> slotsTombstoneAutoEquipWhiteList;
        public static ConfigEntry<string> slotsTombstoneAutoEquipBlackList;
        public static ConfigEntry<string> slotsTombstoneAutoEquipItemList;

        public static ConfigEntry<bool> keepOnDeathEquipmentSlots;
        public static ConfigEntry<bool> keepOnDeathQuickSlots;
        public static ConfigEntry<bool> keepOnDeathFoodSlots;
        public static ConfigEntry<bool> keepOnDeathAmmoSlots;
        public static ConfigEntry<bool> keepOnDeathMiscSlots;
        public static ConfigEntry<bool> keepOnDeathEquippedState;

        public static ConfigEntry<string> keepOnDeathItemList;
        public static ConfigEntry<string> keepOnDeathWhiteList;
        public static ConfigEntry<string> keepOnDeathBlackList;

        public static ConfigEntry<float> itemWeightFactorEquipmentSlots;
        public static ConfigEntry<float> itemWeightFactorQuickSlots;
        public static ConfigEntry<float> itemWeightFactorFoodSlots;
        public static ConfigEntry<float> itemWeightFactorAmmoSlots;
        public static ConfigEntry<float> itemWeightFactorMiscSlots;

        public static ConfigEntry<int> lightenedSlotsStartIndex;
        public static ConfigEntry<float> lightenedSlotsWeightFactor;
        public static ConfigEntry<bool> lightenedSlotsOnlyExtraRows;
        public static ConfigEntry<string> lightenedSlotsPlayerKey;
        public static ConfigEntry<string> lightenedSlotsItemDiscovered;
        public static ConfigEntry<bool> lightenedSlotsShowHintImage;
        public static ConfigEntry<bool> lightenedSlotsShowTooltip;

        public static ConfigEntry<string> vanillaSlotsOrder;
        public static ConfigEntry<SlotsAlignment> equipmentSlotsAlignment;
        public static ConfigEntry<Vector2> equipmentPanelOffset;
        public static ConfigEntry<bool> equipmentPanelSticky;
        public static ConfigEntry<float> equipmentPanelStickyDistance;
        public static ConfigEntry<Vector2> equipmentPanelTooltipOffset;

        public static ConfigEntry<bool> panelsDraggable;
        public static ConfigEntry<KeyboardShortcut> panelsDragKey;
        public static ConfigEntry<bool> vanillaHotbarRowsEnabled;
        public static ConfigEntry<bool> vanillaHotbarGamepadRowSwitching;
        public static ConfigEntry<HotBars.HotbarRows.RowMode> vanillaHotbarRowMode;
        public static ConfigEntry<KeyboardShortcut> vanillaHotbarRowModifier;
        public static ConfigEntry<int> vanillaHotbarHoldRow;
        public static ConfigEntry<bool> vanillaHotbarScrollToSwitch;
        public static ConfigEntry<KeyboardShortcut> vanillaHotbarPreviousRow;
        public static ConfigEntry<KeyboardShortcut> vanillaHotbarNextRow;
        public static ConfigEntry<bool> queuedEquipFade;
        public static ConfigEntry<bool> quickSlotsAlwaysShowEmpty;
        public static ConfigEntry<bool> ammoSlotsAlwaysShowEmpty;
        public static ConfigEntry<bool> foodSlotsAlwaysShowEmpty;
        public static ConfigEntry<bool> quickSlotsAlignmentCenter;
        public static ConfigEntry<bool> equipmentSlotsShowTooltip;
        public static ConfigEntry<bool> equipmentSlotsPreventStackAll;

        public static ConfigEntry<bool> foodSlotsHotBarEnabled;
        public static ConfigEntry<bool> foodSlotsHotBarHidden;
        public static ConfigEntry<Vector2> foodSlotsHotBarOffset;
        public static ConfigEntry<RectTransformExtensions.ElementAnchor> foodSlotsHotBarAnchor;
        public static ConfigEntry<float> foodSlotsHotBarScale;
        public static ConfigEntry<bool> foodSlotsShowLabel;
        public static ConfigEntry<bool> foodSlotsShowHintImage;
        public static ConfigEntry<bool> foodSlotsShowTooltip;
        public static ConfigEntry<bool> foodSlotsHideStackSize;
        public static ConfigEntry<int> foodSlotsWidthInElements;
        public static ConfigEntry<bool> foodSlotsFillDirectionUp;
        public static ConfigEntry<float> foodSlotsElementSpace;
        public static ConfigEntry<string> foodSlotsTooltipNameFormat;
        public static ConfigEntry<Color> foodSlotsStackColor;
        public static ConfigEntry<bool> foodSlotsPreventStackAll;
        public static ConfigEntry<string> foodSlotsItemList;
        public static ConfigEntry<string> foodSlotsItemBlackList;

        public static ConfigEntry<KeyboardShortcut> foodSlotHotKey1;
        public static ConfigEntry<KeyboardShortcut> foodSlotHotKey2;
        public static ConfigEntry<KeyboardShortcut> foodSlotHotKey3;

        public static ConfigEntry<string> foodSlotHotKey1Text;
        public static ConfigEntry<string> foodSlotHotKey2Text;
        public static ConfigEntry<string> foodSlotHotKey3Text;

        public static ConfigEntry<bool> miscSlotsShowLabel;
        public static ConfigEntry<bool> miscSlotsShowHintImage;
        public static ConfigEntry<bool> miscSlotsShowTooltip;
        public static ConfigEntry<Color> miscSlotsStackColor;
        public static ConfigEntry<bool> miscSlotsPreventStackAll;
        public static ConfigEntry<string> miscSlotsItemList;
        public static ConfigEntry<string> miscSlotsItemBlackList;

        public static ConfigEntry<bool> ammoSlotsHotBarEnabled;
        public static ConfigEntry<bool> ammoSlotsHotBarHidden;
        public static ConfigEntry<Vector2> ammoSlotsHotBarOffset;
        public static ConfigEntry<RectTransformExtensions.ElementAnchor> ammoSlotsHotBarAnchor;
        public static ConfigEntry<float> ammoSlotsHotBarScale;
        public static ConfigEntry<bool> ammoSlotsShowLabel;
        public static ConfigEntry<bool> ammoSlotsShowHintImage;
        public static ConfigEntry<bool> ammoSlotsShowTooltip;
        public static ConfigEntry<bool> ammoSlotsHideStackSize;
        public static ConfigEntry<int> ammoSlotsWidthInElements;
        public static ConfigEntry<bool> ammoSlotsFillDirectionUp;
        public static ConfigEntry<float> ammoSlotsElementSpace;
        public static ConfigEntry<string> ammoSlotsTooltipNameFormat;
        public static ConfigEntry<Color> ammoSlotsStackColor;
        public static ConfigEntry<bool> ammoSlotsPreventStackAll;
        public static ConfigEntry<string> ammoSlotsItemList;
        public static ConfigEntry<bool> ammoSlotsAllowThrowables;
        public static ConfigEntry<string> ammoSlotsItemBlackList;

        public static ConfigEntry<KeyboardShortcut> ammoSlotHotKey1;
        public static ConfigEntry<KeyboardShortcut> ammoSlotHotKey2;
        public static ConfigEntry<KeyboardShortcut> ammoSlotHotKey3;

        public static ConfigEntry<string> ammoSlotHotKey1Text;
        public static ConfigEntry<string> ammoSlotHotKey2Text;
        public static ConfigEntry<string> ammoSlotHotKey3Text;

        public static ConfigEntry<bool> quickSlotsHotBarEnabled;
        public static ConfigEntry<bool> quickSlotsHotBarHidden;
        public static ConfigEntry<Vector2> quickSlotsHotBarOffset;
        public static ConfigEntry<RectTransformExtensions.ElementAnchor> quickSlotsHotBarAnchor;
        public static ConfigEntry<float> quickSlotsHotBarScale;
        public static ConfigEntry<bool> quickSlotsShowLabel;
        public static ConfigEntry<bool> quickSlotsShowHintImage;
        public static ConfigEntry<bool> quickSlotsShowTooltip;
        public static ConfigEntry<bool> quickSlotsHideStackSize;
        public static ConfigEntry<int> quickSlotsWidthInElements;
        public static ConfigEntry<bool> quickSlotsFillDirectionUp;
        public static ConfigEntry<float> quickSlotsElementSpace;
        public static ConfigEntry<string> quickSlotsTooltipNameFormat;
        public static ConfigEntry<Color> quickSlotsStackColor;
        public static ConfigEntry<bool> quickSlotsPreventStackAll;

        public static ConfigEntry<KeyboardShortcut> quickSlotHotKey1;
        public static ConfigEntry<KeyboardShortcut> quickSlotHotKey2;
        public static ConfigEntry<KeyboardShortcut> quickSlotHotKey3;
        public static ConfigEntry<KeyboardShortcut> quickSlotHotKey4;
        public static ConfigEntry<KeyboardShortcut> quickSlotHotKey5;
        public static ConfigEntry<KeyboardShortcut> quickSlotHotKey6;

        public static ConfigEntry<string> quickSlotHotKey1Text;
        public static ConfigEntry<string> quickSlotHotKey2Text;
        public static ConfigEntry<string> quickSlotHotKey3Text;
        public static ConfigEntry<string> quickSlotHotKey4Text;
        public static ConfigEntry<string> quickSlotHotKey5Text;
        public static ConfigEntry<string> quickSlotHotKey6Text;

        public static ConfigEntry<TMPro.HorizontalAlignmentOptions> equipmentSlotLabelAlignment;
        public static ConfigEntry<TMPro.TextWrappingModes> equipmentSlotLabelWrappingMode;
        public static ConfigEntry<Vector4> equipmentSlotLabelMargin;
        public static ConfigEntry<Vector2> equipmentSlotLabelFontSize;
        public static ConfigEntry<Color> equipmentSlotLabelFontColor;

        public static ConfigEntry<TMPro.HorizontalAlignmentOptions> quickSlotLabelAlignment;
        public static ConfigEntry<TMPro.TextWrappingModes> quickSlotLabelWrappingMode;
        public static ConfigEntry<Vector4> quickSlotLabelMargin;
        public static ConfigEntry<Vector2> quickSlotLabelFontSize;
        public static ConfigEntry<Color> quickSlotLabelFontColor;

        public static ConfigEntry<TMPro.HorizontalAlignmentOptions> ammoSlotLabelAlignment;
        public static ConfigEntry<TMPro.TextWrappingModes> ammoSlotLabelWrappingMode;
        public static ConfigEntry<Vector4> ammoSlotLabelMargin;
        public static ConfigEntry<Vector2> ammoSlotLabelFontSize;
        public static ConfigEntry<Color> ammoSlotLabelFontColor;

        public static ConfigEntry<bool> slotsProgressionEnabled;

        public static ConfigEntry<string> quickSlotGlobalKey1;
        public static ConfigEntry<string> quickSlotGlobalKey2;
        public static ConfigEntry<string> quickSlotGlobalKey3;
        public static ConfigEntry<string> quickSlotGlobalKey4;
        public static ConfigEntry<string> quickSlotGlobalKey5;
        public static ConfigEntry<string> quickSlotGlobalKey6;

        public static ConfigEntry<string> ammoSlotsGlobalKey;
        public static ConfigEntry<string> foodSlotsGlobalKey;
        public static ConfigEntry<string> miscSlotsGlobalKey;

        public static ConfigEntry<string> utilitySlotGlobalKey1;
        public static ConfigEntry<string> utilitySlotGlobalKey2;
        public static ConfigEntry<string> utilitySlotGlobalKey3;
        public static ConfigEntry<string> utilitySlotGlobalKey4;

        public static ConfigEntry<string> utilitySlotItemDiscovered1;
        public static ConfigEntry<string> utilitySlotItemDiscovered2;
        public static ConfigEntry<string> utilitySlotItemDiscovered3;
        public static ConfigEntry<string> utilitySlotItemDiscovered4;

        public static ConfigEntry<string> quickSlotItemDiscovered1;
        public static ConfigEntry<string> quickSlotItemDiscovered2;
        public static ConfigEntry<string> quickSlotItemDiscovered3;
        public static ConfigEntry<string> quickSlotItemDiscovered4;
        public static ConfigEntry<string> quickSlotItemDiscovered5;
        public static ConfigEntry<string> quickSlotItemDiscovered6;

        public static ConfigEntry<bool> ammoSlotsAvailableAfterDiscovery;
        public static ConfigEntry<bool> utilitySlotAvailableAfterDiscovery;
        public static ConfigEntry<bool> foodSlotsAvailableAfterDiscovery;
        public static ConfigEntry<bool> equipmentSlotsAvailableAfterDiscovery;

        public static ConfigEntry<bool> rowsProgressionEnabled;

        public static ConfigEntry<string> extraRowPlayerKeyMinus2;
        public static ConfigEntry<string> extraRowPlayerKeyMinus1;
        public static ConfigEntry<string> extraRowPlayerKeyVanilla;
        public static ConfigEntry<string> extraRowPlayerKey1;
        public static ConfigEntry<string> extraRowPlayerKey2;
        public static ConfigEntry<string> extraRowPlayerKey3;
        public static ConfigEntry<string> extraRowPlayerKey4;
        public static ConfigEntry<string> extraRowPlayerKey5;

        public static ConfigEntry<string> extraRowItemDiscoveredMinus2;
        public static ConfigEntry<string> extraRowItemDiscoveredMinus1;
        public static ConfigEntry<string> extraRowItemDiscoveredVanilla;
        public static ConfigEntry<string> extraRowItemDiscovered1;
        public static ConfigEntry<string> extraRowItemDiscovered2;
        public static ConfigEntry<string> extraRowItemDiscovered3;
        public static ConfigEntry<string> extraRowItemDiscovered4;
        public static ConfigEntry<string> extraRowItemDiscovered5;

        public static ConfigEntry<float> epicLootMagicItemUnequippedAlpha;
        public static ConfigEntry<bool> epicLootExcludeMiscItemsFromSacrifice;
        public static ConfigEntry<bool> bbhArrowsFindingAndCounting;
        public static ConfigEntry<bool> recycle_N_ReclaimExcludeExtraSlots;
        public static ConfigEntry<KeyCode> rebindConnectPanel;
        
        public static ConfigEntry<string> reducedInventoryPanel1;
        public static ConfigEntry<string> reducedInventoryPanel2;
        public static ConfigEntry<string> reducedInventoryPanel3;
        public static ConfigEntry<string> reducedInventoryPanelVisibility1;
        public static ConfigEntry<string> reducedInventoryPanelVisibility2;
        public static ConfigEntry<string> reducedInventoryPanelVisibility3;

        public static string configDirectory;

        public static bool HasServerCharactersActive => !ZNet.IsSinglePlayer && Chainloader.PluginInfos.ContainsKey(Compatibility.ServerCharactersCompat.GUID);

        public static bool IsDedicated => SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null;

        public enum SlotsAlignment
        {
            VerticalTopHorizontalLeft,
            VerticalTopHorizontalMiddle,
            VerticalMiddleHorizontalLeft
        }

        private void Awake()
        {
            LocalizationManager.Localizer.Initialize();

            instance = this;

            ConfigInit();
            _ = configSync.AddLockingConfigEntry(configLocked);
            LocalizationManager.Localizer.ApplyCurrentLocalization();

            configDirectory = Path.Combine(Paths.ConfigPath, pluginID);

            Game.isModded = true;

            LoadIcons();

            Slots.InitializeSlots();

            EquipmentPanel.ReorderVanillaSlots();

            if (loggingDebugEnabled.Value || loggingEnabled.Value)
                LogCurrentLogLevel();

            Compatibility.CompatibilityHelper.CheckForCompatibility();

            harmony.PatchAll();
        }

        private void LateUpdate()
        {
            if (InventoryGui.instance && !IsAwaitingForSlotsUpdate() && ItemsSlotsValidation.HasPendingValidation)
                ItemsSlotsValidation.Validate();
        }

        private void OnDestroy()
        {
            Compatibility.PathOfValheimanCompat.Shutdown();
            Compatibility.EpicLootCompat.UnregisterCompatibility();
            Config.Save();
            instance = null;
            harmony?.UnpatchSelf();
        }

        private ConfigDescription GetDescriptionSeparatedStrings(string description) =>
            Chainloader.PluginInfos.ContainsKey("_shudnal.ConfigurationManager")
                    ? new ConfigDescription(description)
                    : new ConfigDescription(description, null, new CustomConfigs.ConfigurationManagerAttributes { CustomDrawer = CustomConfigs.DrawSeparatedStrings(",") });

        public void ConfigInit()
        {

            configLocked = serverConfig("General", "Lock Configuration", defaultValue: true, "Configuration is locked and can be changed by server admins only. [Synced with Server]");
            loggingEnabled = config("General", "Logging enabled", defaultValue: false, "Enable logging.");
            loggingDebugEnabled = config("General", "Logging debug enabled", defaultValue: false, "Enable debug logging.");
            fixContainerPosition = config("General", "Fix container position for extra rows", defaultValue: true, "Moves container lower if there are extra inventory rows." +
                                                                                                                "\nDisable this if you have other mods repositioning the container grid element");
            hotbarPreventStackAll = config("General", "Prevent Stack All of hotbar items", defaultValue: true, "Prevent items from hotbar slots (1-8) to be placed into container when Stack All feature is used.");
            preventAutoPickup = config("General", "Prevent items auto pickup in extra slots", defaultValue: false, "Should extra slots be used for items auto pickup. If enabled - item from ground will not be put into extra slots." +
                                                                                                                   "\nIt will not prevent autostacking similar items.");

            loggingEnabled.SettingChanged += (s, e) => LogCurrentLogLevel();
            loggingDebugEnabled.SettingChanged += (s, e) => LogCurrentLogLevel();

            quickSlotsAmount = serverConfig("Extra slots", "Amount of quick slots", defaultValue: 3, new ConfigDescription("How much quick slots should be added. [Synced with Server]", new AcceptableValueRange<int>(0, 6)));
            extraUtilitySlotsAmount = serverConfig("Extra slots", "Amount of extra utility slots", defaultValue: 2, new ConfigDescription("How much extra utility slots should be added [Synced with Server]", new AcceptableValueRange<int>(0, 4)));
            extraRows = serverConfig("Extra slots", "Amount of extra inventory rows", defaultValue: 0, new ConfigDescription("How much rows to add or remove from regular inventory [Synced with Server]", new AcceptableValueRange<int>(-3, 5)));
            ammoSlotsEnabled = serverConfig("Extra slots", "Enable ammo slots", defaultValue: true, "Enable 3 slots for ammo [Synced with Server]");
            foodSlotsEnabled = serverConfig("Extra slots", "Enable food slots", defaultValue: true, "Enable 3 slots for food [Synced with Server]");
            miscSlotsEnabled = serverConfig("Extra slots", "Enable misc slots", defaultValue: true, "Enable up to 2 slots for trophies, coins, fish, miscellaneous, keys and quest items. [Synced with Server]" +
                                                                         "\n1 slot comes with Food slots, 1 slot comes with Ammo slots." +
                                                                         "\nIf both Food and Ammo slots are disabled there will be no Misc slots." + 
                                                                         "\nIf there are no Quick slots there will be no Misc slots.");
            backupEnabled = serverConfig("Extra slots", "Slots backup enabled", defaultValue: true, "Back up extra-slot items when the character is saved. [Synced with Server]" +
                                                                                        "\nOnly the latest snapshot is kept. Each new backup replaces the previous snapshot and any unresolved records." +
                                                                                        "\nMissing extra-slot items can be restored from that snapshot when the character is loaded with ExtraSlots installed.");
            slotsProgressionEnabled = serverConfig("Extra slots", "Slots progression enabled", defaultValue: true, "Enabled slot obtaining progression. If disabled - all enabled slots will be available from the start. [Synced with Server]");
            rowsProgressionEnabled = serverConfig("Extra slots", "Inventory rows progression enabled", defaultValue: false, "Enabled inventory rows obtaining progression. [Synced with Server]");
            preventUniqueUtilityItemsEquip = serverConfig("Extra slots", "Unique utility items", "BeltStrength:BeltYmir_TW:InfusedBeltStrength", 
                GetDescriptionSeparatedStrings("Comma-separated list of \":\" separated tuples of items that should not be equipped at the same time [Synced with Server]" +
                                            "\nIf you just want one item to be unique-equipped just add its name without \":\"" +
                                            "\nWorks with prefab names (like BeltStrength) and item names (like $item_beltstrength)."));


            useSingleHotbarItem = config("Extra slots", "Use single hotbar item", defaultValue: true, "Enabled - only item from the first slot will be used with slots priority (Quick -> Ammo -> Food)\n" +
                                                                                                      "Disabled - all items with similar hotkey will be used at once. [Synced with Server]", synchronizedSetting: true);
            showExtraUtilityItems = config("Extra slots", "Show extra utility items", defaultValue: true, "Show extra utility items on player model. [Synced with Server]", synchronizedSetting: true);
            regularEquipmentSlotsEnabled = config("Extra slots", "Enable regular equipment slots", defaultValue: true,
                "Enable the six regular armor, utility and trinket equipment slots. When disabled, items in these slots move to regular inventory if space is available. Custom equipment slots are unaffected.");
            regularEquipmentSlotsEnabled.SettingChanged += (s, e) => API.UpdateSlotActivation();
            customSlotItemsCanUseRegularEquipmentSlots = config("Extra slots", "Custom slot items can use regular equipment slots", defaultValue: false, "If enabled, items matching custom slots will try custom slots first and then fall back to regular compatible equipment slots. [Synced with Server]" +
                                                                                                                                    "\nIf disabled, such items will only be placed into custom slots, unless they have a valid saved previous slot.", synchronizedSetting: true);


            extraRows.SettingChanged += (s, e) => API.UpdateSlots();
            rowsProgressionEnabled.SettingChanged += (s, e) => API.UpdateSlots();
            
            extraUtilitySlotsAmount.SettingChanged += (s, e) => API.UpdateSlotActivation();
            quickSlotsAmount.SettingChanged += (s, e) => API.UpdateSlotActivation();
            foodSlotsEnabled.SettingChanged += (s, e) => API.UpdateSlotActivation();
            miscSlotsEnabled.SettingChanged += (s, e) => API.UpdateSlotActivation();
            ammoSlotsEnabled.SettingChanged += (s, e) => API.UpdateSlotActivation();
            slotsProgressionEnabled.SettingChanged += (s, e) => API.UpdateSlotActivation();
            customSlotItemsCanUseRegularEquipmentSlots.SettingChanged += (s, e) => API.UpdateSlotActivation();
            preventUniqueUtilityItemsEquip.SettingChanged += (s, e) => ExtraUtilitySlots.UpdateUniqueEquipped();
            showExtraUtilityItems.SettingChanged += (s,e) => Player.m_localPlayer?.SetupEquipment();

            slotsTombstoneAutoEquipEnabled = serverConfig("Extra slots - Auto equip on tombstone pickup", "Equip all equipment slots", defaultValue: false, "Auto equip items in equipment slots if tombstone was successfully taken as whole. [Synced with Server]");
            slotsTombstoneAutoEquipCarryWeightItemsEnabled = serverConfig("Extra slots - Auto equip on tombstone pickup", "Equip items increasing carry weight", defaultValue: true, "Auto equip items in equipment slots that increase max carry weight (like Megingjord) if tombstone was successfully taken as whole. [Synced with Server]" +
                "\nThese items are unaffected by black and white lists");
            slotsTombstoneAutoEquipManualTakeAll = serverConfig("Extra slots - Auto equip on tombstone pickup", "Apply after manual Take All", defaultValue: false, "Apply tombstone auto-equip settings after using the Take All button on an opened tombstone. [Synced with Server]");
            slotsTombstoneAutoEquipWeaponShield = serverConfig("Extra slots - Auto equip on tombstone pickup", "Equip previous weapon and shield", defaultValue: false, "Auto equip weapon and shield that was equipped on death. [Synced with Server]" +
                "\nThese items are unaffected by black and white lists");
            slotsTombstoneAutoEquipWhiteList = serverConfig("Extra slots - Auto equip on tombstone pickup", "Items white list", defaultValue: "", "If this list is filled - only these items will be auto equipped. Works with prefab names (like BeltStrength) and item names (like $item_beltstrength). [Synced with Server]");
            slotsTombstoneAutoEquipBlackList = serverConfig("Extra slots - Auto equip on tombstone pickup", "Items black list", defaultValue: "", "Items from this list will not be auto equipped. Works with prefab names (like BeltStrength) and item names (like $item_beltstrength). [Synced with Server]");
            slotsTombstoneAutoEquipItemList = serverConfig("Extra slots - Auto equip on tombstone pickup", "Items list to always equip", defaultValue: "", "Items from this list will always be auto equipped. Works with prefab names (like BeltStrength) and item names (like $item_beltstrength). [Synced with Server]");

            slotsTombstoneAutoEquipWhiteList.SettingChanged += (sender, args) => TombStoneInteraction.UpdateItemLists();
            slotsTombstoneAutoEquipBlackList.SettingChanged += (sender, args) => TombStoneInteraction.UpdateItemLists();
            slotsTombstoneAutoEquipItemList.SettingChanged += (sender, args) => TombStoneInteraction.UpdateItemLists();

            keepOnDeathEquipmentSlots = serverConfig("Extra slots - Death tweaks", "Keep items at equipment slots", defaultValue: false, "Keep items in equipment slots after death. [Synced with Server]");
            keepOnDeathQuickSlots = serverConfig("Extra slots - Death tweaks", "Keep items at quick slots", defaultValue: false, "Keep items in quick slots after death. [Synced with Server]");
            keepOnDeathFoodSlots = serverConfig("Extra slots - Death tweaks", "Keep items at food slots", defaultValue: false, "Keep items in food slots after death. [Synced with Server]");
            keepOnDeathAmmoSlots = serverConfig("Extra slots - Death tweaks", "Keep items at ammo slots", defaultValue: false, "Keep items in ammo slots after death. [Synced with Server]");
            keepOnDeathMiscSlots = serverConfig("Extra slots - Death tweaks", "Keep items at misc slots", defaultValue: false, "Keep items in misc slots after death. [Synced with Server]");
            keepOnDeathEquippedState = serverConfig("Extra slots - Death tweaks", "Keep equipped state", defaultValue: false, "Items that are kept on death and were equipped will be equipped again after respawn. [Synced with Server]");
            keepOnDeathItemList = serverConfig("Extra slots - Death tweaks", "Keep items fixed list", defaultValue: "", "Items from this list will always be kept on death. Works with prefab names (like BeltStrength) and item names (like $item_beltstrength). [Synced with Server]");
            keepOnDeathWhiteList = serverConfig("Extra slots - Death tweaks", "Keep items white list", defaultValue: "", "If this list is filled - only these items will be kept after death. Works with prefab names (like BeltStrength) and item names (like $item_beltstrength). [Synced with Server]");
            keepOnDeathBlackList = serverConfig("Extra slots - Death tweaks", "Keep items black list", defaultValue: "", "Items from this list will not be kept after death. Works with prefab names (like BeltStrength) and item names (like $item_beltstrength). [Synced with Server]");

            keepOnDeathItemList.SettingChanged += (sender, args) => TombStoneInteraction.UpdateItemLists();
            keepOnDeathWhiteList.SettingChanged += (sender, args) => TombStoneInteraction.UpdateItemLists();
            keepOnDeathBlackList.SettingChanged += (sender, args) => TombStoneInteraction.UpdateItemLists();

            itemWeightFactorEquipmentSlots = serverConfig("Extra slots - Item weight factor", "Equipment slots", defaultValue: 1.0f, 
                              new ConfigDescription("Weight factor for items in equipment slots. [Synced with Server]", new AcceptableValueRange<float>(0f, 1f)));
            itemWeightFactorQuickSlots = serverConfig("Extra slots - Item weight factor", "Quick slots", defaultValue: 1.0f, 
                              new ConfigDescription("Weight factor for items in quick slots. [Synced with Server]", new AcceptableValueRange<float>(0f, 1f)));
            itemWeightFactorFoodSlots = serverConfig("Extra slots - Item weight factor", "Food slots", defaultValue: 1.0f, 
                              new ConfigDescription("Weight factor for items in food slots. [Synced with Server]", new AcceptableValueRange<float>(0f, 1f)));
            itemWeightFactorAmmoSlots = serverConfig("Extra slots - Item weight factor", "Ammo slots", defaultValue: 1.0f, 
                              new ConfigDescription("Weight factor for items in ammo slots. [Synced with Server]", new AcceptableValueRange<float>(0f, 1f)));
            itemWeightFactorMiscSlots = serverConfig("Extra slots - Item weight factor", "Misc slots", defaultValue: 1.0f, 
                              new ConfigDescription("Weight factor for items in misc slots. [Synced with Server]", new AcceptableValueRange<float>(0f, 1f)));

            itemWeightFactorEquipmentSlots.SettingChanged += (s, e) => InventoryInteraction.UpdateTotalWeight();
            itemWeightFactorQuickSlots.SettingChanged += (s, e) => InventoryInteraction.UpdateTotalWeight();
            itemWeightFactorFoodSlots.SettingChanged += (s, e) => InventoryInteraction.UpdateTotalWeight();
            itemWeightFactorAmmoSlots.SettingChanged += (s, e) => InventoryInteraction.UpdateTotalWeight();
            itemWeightFactorMiscSlots.SettingChanged += (s, e) => InventoryInteraction.UpdateTotalWeight();

            lightenedSlotsStartIndex = serverConfig("Extra slots - Lightened slots", "First row index", defaultValue: -2, new ConfigDescription("Defines which inventory rows will apply the weight-reduction effect. [Synced with Server]" +
                "\nValue < 0: number of bottom rows to affect. Default value -2 means - apply to the last 2 rows" +
                "\nValue = 0: feature disabled" +
                "\nValue > 0: index of the first affected row (inclusive)", new AcceptableValueRange<int>(-9, 9)));
            lightenedSlotsWeightFactor = serverConfig("Extra slots - Lightened slots", "Weight factor. Item weight will be multiplied by this value.", defaultValue: 0.5f, 
                    new ConfigDescription("Weight factor for items in lightened slots. [Synced with Server]", new AcceptableValueRange<float>(0f, 1f)));
            lightenedSlotsOnlyExtraRows = serverConfig("Extra slots - Lightened slots", "Only extra rows", defaultValue: false, "Set if only rows added by ExtraSlots after the native inventory rows should be affected. [Synced with Server]");
            lightenedSlotsPlayerKey = serverConfig("Extra slots - Lightened slots", "Progression - Player key", defaultValue: "GP_Yagluth", "Comma-separated list of Player unique keys. [Synced with Server]" +
                "\nLightened slots will be active only if any key is enabled or list is not set");
            lightenedSlotsItemDiscovered = serverConfig("Extra slots - Lightened slots", "Progression - Item", defaultValue: "YagluthDrop", "Comma-separated list of items. [Synced with Server]" +
                "\nLightened slots will be active only if any item is discovered or list is not set.");

            lightenedSlotsShowHintImage = config("Extra slots - Lightened slots", "Show hint image", defaultValue: true, "Show slot background hint image");
            lightenedSlotsShowTooltip = config("Extra slots - Lightened slots", "Show help tooltip", defaultValue: true, "Show tooltip with slot info");

            lightenedSlotsStartIndex.SettingChanged += (s, e) => LightenedSlots.UpdateState();
            lightenedSlotsWeightFactor.SettingChanged += (s, e) => InventoryInteraction.UpdateTotalWeight();
            lightenedSlotsOnlyExtraRows.SettingChanged += (s, e) => LightenedSlots.UpdateState();
            lightenedSlotsPlayerKey.SettingChanged += (s, e) => LightenedSlots.UpdateState();
            lightenedSlotsItemDiscovered.SettingChanged += (s, e) => LightenedSlots.UpdateState();

            quickSlotHotKey1 = config("Hotkeys", "Quickslot 1", new KeyboardShortcut(KeyCode.Z, KeyCode.LeftAlt), "Use configuration manager to set shortcuts.");
            quickSlotHotKey2 = config("Hotkeys", "Quickslot 2", new KeyboardShortcut(KeyCode.X, KeyCode.LeftAlt), "Use configuration manager to set shortcuts.");
            quickSlotHotKey3 = config("Hotkeys", "Quickslot 3", new KeyboardShortcut(KeyCode.C, KeyCode.LeftAlt), "Use configuration manager to set shortcuts.");
            quickSlotHotKey4 = config("Hotkeys", "Quickslot 4", new KeyboardShortcut(KeyCode.V, KeyCode.LeftAlt), "Use configuration manager to set shortcuts.");
            quickSlotHotKey5 = config("Hotkeys", "Quickslot 5", new KeyboardShortcut(KeyCode.Q, KeyCode.LeftAlt), "Use configuration manager to set shortcuts.");
            quickSlotHotKey6 = config("Hotkeys", "Quickslot 6", new KeyboardShortcut(KeyCode.R, KeyCode.LeftAlt), "Use configuration manager to set shortcuts.");

            quickSlotHotKey1Text = config("Hotkeys", "Quickslot 1 Text", "Alt + Z", "Hotkey 1 Display Text. Leave blank to use the hotkey itself.");
            quickSlotHotKey2Text = config("Hotkeys", "Quickslot 2 Text", "Alt + X", "Hotkey 2 Display Text. Leave blank to use the hotkey itself.");
            quickSlotHotKey3Text = config("Hotkeys", "Quickslot 3 Text", "Alt + C", "Hotkey 3 Display Text. Leave blank to use the hotkey itself.");
            quickSlotHotKey4Text = config("Hotkeys", "Quickslot 4 Text", "Alt + V", "Hotkey 4 Display Text. Leave blank to use the hotkey itself.");
            quickSlotHotKey5Text = config("Hotkeys", "Quickslot 5 Text", "Alt + Q", "Hotkey 5 Display Text. Leave blank to use the hotkey itself.");
            quickSlotHotKey6Text = config("Hotkeys", "Quickslot 6 Text", "Alt + R", "Hotkey 6 Display Text. Leave blank to use the hotkey itself.");

            ammoSlotHotKey1 = config("Hotkeys", "Ammo 1", new KeyboardShortcut(KeyCode.Alpha1, KeyCode.LeftAlt), "Use configuration manager to set shortcuts.");
            ammoSlotHotKey2 = config("Hotkeys", "Ammo 2", new KeyboardShortcut(KeyCode.Alpha2, KeyCode.LeftAlt), "Use configuration manager to set shortcuts.");
            ammoSlotHotKey3 = config("Hotkeys", "Ammo 3", new KeyboardShortcut(KeyCode.Alpha3, KeyCode.LeftAlt), "Use configuration manager to set shortcuts.");

            ammoSlotHotKey1Text = config("Hotkeys", "Ammo 1 Text", "Alt + 1", "Hotkey 1 Display Text. Leave blank to use the hotkey itself.");
            ammoSlotHotKey2Text = config("Hotkeys", "Ammo 2 Text", "Alt + 2", "Hotkey 2 Display Text. Leave blank to use the hotkey itself.");
            ammoSlotHotKey3Text = config("Hotkeys", "Ammo 3 Text", "Alt + 3", "Hotkey 3 Display Text. Leave blank to use the hotkey itself.");

            foodSlotHotKey1 = config("Hotkeys", "Food 1", new KeyboardShortcut(KeyCode.Q, KeyCode.LeftAlt), "Use configuration manager to set shortcuts.");
            foodSlotHotKey2 = config("Hotkeys", "Food 2", new KeyboardShortcut(KeyCode.E, KeyCode.LeftAlt), "Use configuration manager to set shortcuts.");
            foodSlotHotKey3 = config("Hotkeys", "Food 3", new KeyboardShortcut(KeyCode.R, KeyCode.LeftAlt), "Use configuration manager to set shortcuts.");

            foodSlotHotKey1Text = config("Hotkeys", "Food 1 Text", "Alt + Q", "Hotkey 1 Display Text. Leave blank to use the hotkey itself.");
            foodSlotHotKey2Text = config("Hotkeys", "Food 2 Text", "Alt + E", "Hotkey 2 Display Text. Leave blank to use the hotkey itself.");
            foodSlotHotKey3Text = config("Hotkeys", "Food 3 Text", "Alt + R", "Hotkey 3 Display Text. Leave blank to use the hotkey itself.");

            vanillaHotbarRowsEnabled = config("Panels - Vanilla hotbar", "Switch inventory rows", defaultValue: false,
                "Enable keyboard and mouse switching between regular inventory rows. This is a client-side setting.");
            vanillaHotbarGamepadRowSwitching = config("Panels - Vanilla hotbar", "Switch inventory rows with gamepad", defaultValue: false,
                "Hold the controller's alternate-action button and press D-pad Left/Right to cycle regular inventory rows. The selected row remains active after release. This works independently of keyboard switching and replaces the same shortcut used to zoom the minimap.");
            vanillaHotbarRowMode = config("Panels - Vanilla hotbar", "Switch mode", HotBars.HotbarRows.RowMode.Hold,
                "Keyboard and mouse mode. Hold: show another row only while the modifier is held. Persistent: use the row selected by shortcuts or modifier + mouse wheel.");
            vanillaHotbarRowModifier = config("Panels - Vanilla hotbar", "Modifier shortcut", new KeyboardShortcut(KeyCode.LeftAlt),
                "Hold to show the alternate row in Hold mode, or hold while scrolling in Persistent mode.");
            vanillaHotbarHoldRow = config("Panels - Vanilla hotbar", "Hold mode row", defaultValue: 2,
                "Row shown while the modifier is held. 1 = first row, 2 = second row, -1 = last regular row, -2 = second from last. 0 uses the first row. Values are limited to regular inventory rows.");
            vanillaHotbarScrollToSwitch = config("Panels - Vanilla hotbar", "Switch rows with mouse wheel", defaultValue: true,
                "Persistent mode only. Hold the modifier and scroll to select a row. The mouse wheel does not zoom the camera during selection.");
            vanillaHotbarPreviousRow = config("Panels - Vanilla hotbar", "Previous row shortcut", new KeyboardShortcut(KeyCode.PageUp),
                "Persistent mode only. Show the previous regular inventory row; wraps from the first to the last.");
            vanillaHotbarNextRow = config("Panels - Vanilla hotbar", "Next row shortcut", new KeyboardShortcut(KeyCode.PageDown),
                "Persistent mode only. Show the next regular inventory row; wraps from the last to the first.");

            vanillaSlotsOrder = config("Panels - Equipment slots", "Regular equipment slots order", Slots.VanillaOrder,
                new ConfigDescription("Comma separated list defining order of vanilla equipment slots", null, new CustomConfigs.ConfigurationManagerAttributes { CustomDrawer = CustomConfigs.DrawOrderedFixedStrings(",") }));

            equipmentSlotsAlignment = config("Panels - Equipment slots", "Equipment slots alignment", SlotsAlignment.VerticalTopHorizontalLeft, "Equipment slots alignment");
            equipmentPanelOffset = config("Panels - Equipment slots", "Offset", Vector2.zero, "Offset relative to the upper right corner of the inventory (side elements included)");
            equipmentPanelSticky = config("Panels - Equipment slots", "Sticky", defaultValue: true, "Snap the equipment panel to its default attachment or nearby inventory UI panels while dragging");
            equipmentPanelStickyDistance = config("Panels - Equipment slots", "Sticky distance", defaultValue: 20f, new ConfigDescription("Maximum distance at which the equipment panel snaps to a nearby compatible UI edge", new AcceptableValueRange<float>(0f, 100f)));
            quickSlotsAlignmentCenter = config("Panels - Equipment slots", "Quick slots alignment middle", defaultValue: false, "Place quickslots in the middle under equipment slots");
            equipmentSlotsShowTooltip = config("Panels - Equipment slots", "Show help tooltip", defaultValue: true, "Show tooltip with slot info");
            equipmentPanelTooltipOffset = config("Panels - Equipment slots", "Gamepad Tooltip Offset", Vector2.zero, "Offset relative to original position of tooltip at upper right corner of the inventory (side elements included)");
            equipmentSlotsPreventStackAll = config("Panels - Equipment slots", "Prevent Stack All", defaultValue: true, "Prevent items from equipment slots to be placed into container when Stack All feature is used.");

            panelsDraggable = config("Panels - Equipment slots", "Always allow dragging", defaultValue: false, "Allow dragging the equipment panel without holding the drag key");
            panelsDragKey = config("Panels - Equipment slots", "Drag key", new KeyboardShortcut(KeyCode.LeftAlt), "Hold this key while dragging the equipment panel");
            queuedEquipFade = config("Panels - Item indicators", "Fade queued equip indicator", defaultValue: true, "Fade the yellow queued indicator from opaque to transparent while an item is being equipped");
            queuedEquipFade.SettingChanged += (s, e) => QueuedEquipIndicator.OnSettingChanged();

            vanillaSlotsOrder.SettingChanged += (s, e) => EquipmentPanel.ReorderVanillaSlots();
            equipmentSlotsAlignment.SettingChanged += (s, e) => EquipmentPanel.UpdatePanel();
            equipmentPanelOffset.SettingChanged += (s, e) => EquipmentPanel.UpdatePanel();
            equipmentPanelSticky.SettingChanged += (s, e) => EquipmentPanel.MarkDirty();
            equipmentPanelStickyDistance.SettingChanged += (s, e) => EquipmentPanel.MarkDirty();
            equipmentPanelTooltipOffset.SettingChanged += (s, e) => EquipmentPanel.MarkDirty();

            miscSlotsShowLabel = config("Panels - Misc slots", "Show label", defaultValue: false, "Show slot label");
            miscSlotsShowHintImage = config("Panels - Misc slots", "Show hint image", defaultValue: true, "Show slot background hint image");
            miscSlotsShowTooltip = config("Panels - Misc slots", "Show help tooltip", defaultValue: true, "Show tooltip with slot info");
            miscSlotsStackColor = config("Panels - Misc slots", "Stack size color", defaultValue: Color.clear, "Color of stack size label.");
            miscSlotsPreventStackAll = config("Panels - Misc slots", "Prevent Stack All", defaultValue: true, "Prevent items from misc slots to be placed into container when Stack All feature is used.");
            miscSlotsItemList = serverConfig("Panels - Misc slots", "Custom item list", defaultValue: "AncientSeed,WitheredBone,BellFragment,DvergrKeyFragment",
                    GetDescriptionSeparatedStrings("Comma separated list of items that should be treated as misc items" +
                                            "\nWorks with prefab names (like BeltStrength) and item names (like $item_beltstrength). [Synced with Server]"));
            miscSlotsItemBlackList = serverConfig("Panels - Misc slots", "Custom item black list", defaultValue: "",
                    GetDescriptionSeparatedStrings("Comma separated list of items that should NOT be treated as misc items" +
                                            "\nWorks with prefab names (like BeltStrength) and item names (like $item_beltstrength). [Synced with Server]"));

            miscSlotsItemList.SettingChanged += (s, e) =>
            {
                Slots.UpdateMiscSlotCustomItemList();
                API.UpdateSlotActivation();
            };
            miscSlotsItemBlackList.SettingChanged += (s, e) =>
            {
                Slots.UpdateMiscSlotCustomItemList();
                API.UpdateSlotActivation();
            };

            quickSlotsHotBarEnabled = serverConfig("Panels - Quick slots", "Enabled", defaultValue: true, "Enable hotbar with quick slots [Synced with Server]");
            quickSlotsHotBarHidden = config("Panels - Quick slots", "Hide hotbar", defaultValue: false, "Hide the quick slots hotbar without disabling its hotkeys. Keep Enabled on to use hotkeys. Inventory slots remain visible; the hidden bar is excluded from gamepad hotbar navigation.");
            quickSlotsHotBarOffset = config("Panels - Quick slots", "Offset", defaultValue: new Vector2(230f, 156f), "On screen position of quick slots hotbar panel");
            quickSlotsHotBarAnchor = config("Panels - Quick slots", "Offset Anchor", defaultValue: RectTransformExtensions.ElementAnchor.BottomLeft, "Anchor point for quick slots hotbar panel");
            quickSlotsHotBarScale = config("Panels - Quick slots", "Scale", defaultValue: 1f, "Relative size");
            quickSlotsAlwaysShowEmpty = config("Panels - Quick slots", "Always show empty slots", defaultValue: false, "Keep all currently available quick hotbar slots visible even when they are empty");
            quickSlotsShowLabel = config("Panels - Quick slots", "Show label", defaultValue: false, "Show slot label");
            quickSlotsShowHintImage = config("Panels - Quick slots", "Show hint image", defaultValue: true, "Show slot background hint image");
            quickSlotsShowTooltip = config("Panels - Quick slots", "Show help tooltip", defaultValue: true, "Show tooltip with slot info");
            quickSlotsHideStackSize = config("Panels - Quick slots", "Hide stack size in hotbar", defaultValue: false, "Hide stack size and left only current amount for consumable and equipable items in hotbar");
            quickSlotsWidthInElements = config("Panels - Quick slots", "Hotbar width in elements", defaultValue: 6, new ConfigDescription("How much quick slots should be displayed in one line", new AcceptableValueRange<int>(1, 6)));
            quickSlotsFillDirectionUp = config("Panels - Quick slots", "Hotbar fill direction is up", defaultValue: false, "Quickslots hotbar will fill from bottom to top");
            quickSlotsElementSpace = config("Panels - Quick slots", "Hotbar element space", defaultValue: 70f, "Quickslots hotbar element size. Defines space between elements as well.");
            quickSlotsTooltipNameFormat = config("Panels - Quick slots", "Tooltip name format", defaultValue: "{0} ({1})", "Where {0} is slot name and {1} is slot shortcut.");
            quickSlotsStackColor = config("Panels - Quick slots", "Stack size color", defaultValue: Color.clear, "Color of stack size label.");
            quickSlotsPreventStackAll = config("Panels - Quick slots", "Prevent Stack All", defaultValue: true, "Prevent items from quick slots to be placed into container when Stack All feature is used.");

            quickSlotsAlwaysShowEmpty.SettingChanged += (s, e) => HotBars.QuickBars.InvalidateRendering();
            quickSlotsHideStackSize.SettingChanged += (s, e) => HotBars.QuickBars.InvalidateRendering();
            quickSlotsHotBarEnabled.SettingChanged += (s, e) => HotBars.QuickSlotsHotBar.MarkDirty();
            quickSlotsHotBarHidden.SettingChanged += (s, e) => HotBars.QuickSlotsHotBar.MarkDirty();
            quickSlotsHotBarOffset.SettingChanged += (s, e) => HotBars.QuickSlotsHotBar.MarkDirty();
            quickSlotsHotBarAnchor.SettingChanged += (s, e) => HotBars.QuickSlotsHotBar.MarkDirty();
            quickSlotsHotBarScale.SettingChanged += (s, e) => HotBars.QuickSlotsHotBar.MarkDirty();

            ammoSlotsHotBarEnabled = serverConfig("Panels - Ammo slots", "Enabled", defaultValue: true, "Enable hotbar with Ammo slots [Synced with Server]");
            ammoSlotsHotBarHidden = config("Panels - Ammo slots", "Hide hotbar", defaultValue: false, "Hide the ammo slots hotbar without disabling its hotkeys. Keep Enabled on to use hotkeys. Inventory slots remain visible; the hidden bar is excluded from gamepad hotbar navigation.");
            ammoSlotsHotBarOffset = config("Panels - Ammo slots", "Offset", defaultValue: new Vector2(230f, 228f), "On screen position of ammo slots hotbar panel");
            ammoSlotsHotBarAnchor = config("Panels - Ammo slots", "Offset Anchor", defaultValue: RectTransformExtensions.ElementAnchor.BottomLeft, "Anchor point for ammo slots hotbar panel");
            ammoSlotsHotBarScale = config("Panels - Ammo slots", "Scale", defaultValue: 1f, "Relative size");
            ammoSlotsAlwaysShowEmpty = config("Panels - Ammo slots", "Always show empty slots", defaultValue: false, "Keep all currently available ammo hotbar slots visible even when they are empty");
            ammoSlotsShowLabel = config("Panels - Ammo slots", "Show label", defaultValue: false, "Show slot label");
            ammoSlotsShowHintImage = config("Panels - Ammo slots", "Show hint image", defaultValue: true, "Show slot background hint image");
            ammoSlotsShowTooltip = config("Panels - Ammo slots", "Show help tooltip", defaultValue: true, "Show tooltip with slot info");
            ammoSlotsHideStackSize = config("Panels - Ammo slots", "Hide stack size in hotbar", defaultValue: false, "Hide stack size and left only current amount for consumable and equipable items in hotbar");
            ammoSlotsWidthInElements = config("Panels - Ammo slots", "Hotbar width in elements", defaultValue: 3, new ConfigDescription("How much ammo slots should be displayed in one line", new AcceptableValueRange<int>(1, 3)));
            ammoSlotsFillDirectionUp = config("Panels - Ammo slots", "Hotbar fill direction is up", defaultValue: false, "Ammo slots hotbar will fill from bottom to top");
            ammoSlotsElementSpace = config("Panels - Ammo slots", "Hotbar element space", defaultValue: 70f, "Ammo slots hotbar element size. Defines space between elements as well.");
            ammoSlotsTooltipNameFormat = config("Panels - Ammo slots", "Tooltip name format", defaultValue: "{0} ({1})", "Where {0} is slot name and {1} is slot shortcut.");
            ammoSlotsStackColor = config("Panels - Ammo slots", "Stack size color", defaultValue: Color.clear, "Color of stack size label.");
            ammoSlotsPreventStackAll = config("Panels - Ammo slots", "Prevent Stack All", defaultValue: true, "Prevent items from ammo slots to be placed into container when Stack All feature is used.");
            ammoSlotsAllowThrowables = config("Panels - Ammo slots", "Allow throwables", defaultValue: true, "Should bombs and other throwables be allowed to be placed into ammo slots");
            ammoSlotsItemList = serverConfig("Panels - Ammo slots", "Custom item list", defaultValue: "",
                    GetDescriptionSeparatedStrings("Comma separated list of items that should be treated as ammo items to fit in ammo slots" +
                                            "\nWorks with prefab names (like BeltStrength) and item names (like $item_beltstrength). [Synced with Server]"));
            ammoSlotsItemBlackList = serverConfig("Panels - Ammo slots", "Custom item black list", defaultValue: "",
                    GetDescriptionSeparatedStrings("Comma separated list of items that should NOT be treated as ammo items to fit in ammo slots" +
                                            "\nWorks with prefab names (like BeltStrength) and item names (like $item_beltstrength). [Synced with Server]"));

            ammoSlotsItemList.SettingChanged += (s, e) =>
            {
                Slots.UpdateAmmoSlotCustomItemList();
                API.UpdateSlotActivation();
            };
            ammoSlotsItemBlackList.SettingChanged += (s, e) =>
            {
                Slots.UpdateAmmoSlotCustomItemList();
                API.UpdateSlotActivation();
            };

            ammoSlotsAlwaysShowEmpty.SettingChanged += (s, e) => HotBars.QuickBars.InvalidateRendering();
            ammoSlotsHideStackSize.SettingChanged += (s, e) => HotBars.QuickBars.InvalidateRendering();
            ammoSlotsHotBarEnabled.SettingChanged += (s, e) => HotBars.AmmoSlotsHotBar.MarkDirty();
            ammoSlotsHotBarHidden.SettingChanged += (s, e) => HotBars.AmmoSlotsHotBar.MarkDirty();
            ammoSlotsHotBarOffset.SettingChanged += (s, e) => HotBars.AmmoSlotsHotBar.MarkDirty();
            ammoSlotsHotBarAnchor.SettingChanged += (s, e) => HotBars.AmmoSlotsHotBar.MarkDirty();
            ammoSlotsHotBarScale.SettingChanged += (s, e) => HotBars.AmmoSlotsHotBar.MarkDirty();

            foodSlotsHotBarEnabled = serverConfig("Panels - Food slots", "Enabled", defaultValue: true, "Enable hotbar with Food slots [Synced with Server]");
            foodSlotsHotBarHidden = config("Panels - Food slots", "Hide hotbar", defaultValue: false, "Hide the food slots hotbar without disabling its hotkeys. Keep Enabled on to use hotkeys. Inventory slots remain visible; the hidden bar is excluded from gamepad hotbar navigation.");
            foodSlotsHotBarOffset = config("Panels - Food slots", "Offset", defaultValue: new Vector2(230f, 84f), "On screen position of Food slots hotbar panel");
            foodSlotsHotBarAnchor = config("Panels - Food slots", "Offset Anchor", defaultValue: RectTransformExtensions.ElementAnchor.BottomLeft, "Anchor point for Food slots hotbar panel");
            foodSlotsHotBarScale = config("Panels - Food slots", "Scale", defaultValue: 1f, "Relative size");
            foodSlotsAlwaysShowEmpty = config("Panels - Food slots", "Always show empty slots", defaultValue: false, "Keep all currently available food hotbar slots visible even when they are empty");
            foodSlotsShowLabel = config("Panels - Food slots", "Show label", defaultValue: false, "Show slot label");
            foodSlotsShowHintImage = config("Panels - Food slots", "Show hint image", defaultValue: true, "Show slot background hint image");
            foodSlotsShowTooltip = config("Panels - Food slots", "Show help tooltip", defaultValue: true, "Show tooltip with slot info");
            foodSlotsHideStackSize = config("Panels - Food slots", "Hide stack size in hotbar", defaultValue: false, "Hide stack size and left only current amount for consumable and equipable items in hotbar");
            foodSlotsWidthInElements = config("Panels - Food slots", "Hotbar width in elements", defaultValue: 3, new ConfigDescription("How much Food slots should be displayed in one line", new AcceptableValueRange<int>(1, 3)));
            foodSlotsFillDirectionUp = config("Panels - Food slots", "Hotbar fill direction is up", defaultValue: false, "Food slots hotbar will fill from bottom to top");
            foodSlotsElementSpace = config("Panels - Food slots", "Hotbar element space", defaultValue: 70f, "Food slots hotbar element size. Defines space between elements as well.");
            foodSlotsTooltipNameFormat = config("Panels - Food slots", "Tooltip name format", defaultValue: "{0} ({1})", "Where {0} is slot name and {1} is slot shortcut.");
            foodSlotsStackColor = config("Panels - Food slots", "Stack size color", defaultValue: Color.clear, "Color of stack size label.");
            foodSlotsPreventStackAll = config("Panels - Food slots", "Prevent Stack All", defaultValue: true, "Prevent items from food slots to be placed into container when Stack All feature is used.");
            foodSlotsItemList = serverConfig("Panels - Food slots", "Custom item list", defaultValue: "",
                    GetDescriptionSeparatedStrings("Comma separated list of items that should be treated as food items to fit in food slots" +
                                            "\nWorks with prefab names (like BeltStrength) and item names (like $item_beltstrength)."));
            foodSlotsItemBlackList = serverConfig("Panels - Food slots", "Custom item black list", defaultValue: "",
                    GetDescriptionSeparatedStrings("Comma separated list of items that should NOT be treated as food items to fit in food slots" +
                                            "\nWorks with prefab names (like BeltStrength) and item names (like $item_beltstrength)."));

            foodSlotsItemList.SettingChanged += (s, e) =>
            {
                Slots.UpdateFoodSlotCustomItemList();
                API.UpdateSlotActivation();
            };
            foodSlotsItemBlackList.SettingChanged += (s, e) =>
            {
                Slots.UpdateFoodSlotCustomItemList();
                API.UpdateSlotActivation();
            };

            foodSlotsAlwaysShowEmpty.SettingChanged += (s, e) => HotBars.QuickBars.InvalidateRendering();
            foodSlotsHideStackSize.SettingChanged += (s, e) => HotBars.QuickBars.InvalidateRendering();
            foodSlotsHotBarEnabled.SettingChanged += (s, e) => HotBars.FoodSlotsHotBar.MarkDirty();
            foodSlotsHotBarHidden.SettingChanged += (s, e) => HotBars.FoodSlotsHotBar.MarkDirty();
            foodSlotsHotBarOffset.SettingChanged += (s, e) => HotBars.FoodSlotsHotBar.MarkDirty();
            foodSlotsHotBarAnchor.SettingChanged += (s, e) => HotBars.FoodSlotsHotBar.MarkDirty();
            foodSlotsHotBarScale.SettingChanged += (s, e) => HotBars.FoodSlotsHotBar.MarkDirty();

            equipmentSlotLabelAlignment = config("Panels - Equipment slots - Label style", "Horizontal alignment", TMPro.HorizontalAlignmentOptions.Left, "Horizontal alignment of text component in equipment slot label");
            equipmentSlotLabelWrappingMode = config("Panels - Equipment slots - Label style", "Text wrapping mode", TMPro.TextWrappingModes.Normal, "Size of text component in slot label");
            equipmentSlotLabelMargin = config("Panels - Equipment slots - Label style", "Margin", new Vector4(5f, 0f, 5f, 0f), "Margin: left top right bottom");
            equipmentSlotLabelFontSize = config("Panels - Equipment slots - Label style", "Font size", new Vector2(10f, 14f), "Min and Max text size in slot label");
            equipmentSlotLabelFontColor = config("Panels - Equipment slots - Label style", "Font color", new Color(0.596f, 0.816f, 1f), "Text color in slot label");

            equipmentSlotLabelAlignment.SettingChanged += (s, e) => EquipmentPanel.MarkDirty();
            equipmentSlotLabelWrappingMode.SettingChanged += (s, e) => EquipmentPanel.MarkDirty();
            equipmentSlotLabelMargin.SettingChanged += (s, e) => EquipmentPanel.MarkDirty();
            equipmentSlotLabelFontSize.SettingChanged += (s, e) => EquipmentPanel.MarkDirty();
            equipmentSlotLabelFontColor.SettingChanged += (s, e) => EquipmentPanel.MarkDirty();

            quickSlotLabelAlignment = config("Panels - Quick slots - Label style", "Horizontal alignment", TMPro.HorizontalAlignmentOptions.Left, "Horizontal alignment of text component in slot label");
            quickSlotLabelWrappingMode = config("Panels - Quick slots - Label style", "Text wrapping mode", TMPro.TextWrappingModes.Normal, "Size of text component in slot label");
            quickSlotLabelMargin = config("Panels - Quick slots - Label style", "Margin", new Vector4(3f, 0f, 3f, 0f), "Margin: left top right bottom");
            quickSlotLabelFontSize = config("Panels - Quick slots - Label style", "Font size", new Vector2(10f, 14f), "Min and Max text size in slot label");
            quickSlotLabelFontColor = config("Panels - Quick slots - Label style", "Font color", new Color(0.596f, 0.816f, 1f), "Text color in slot label");

            quickSlotLabelAlignment.SettingChanged += (s, e) => EquipmentPanel.MarkDirty();
            quickSlotLabelWrappingMode.SettingChanged += (s, e) => EquipmentPanel.MarkDirty();
            quickSlotLabelMargin.SettingChanged += (s, e) => EquipmentPanel.MarkDirty();
            quickSlotLabelFontSize.SettingChanged += (s, e) => EquipmentPanel.MarkDirty();
            quickSlotLabelFontColor.SettingChanged += (s, e) => EquipmentPanel.MarkDirty();

            ammoSlotLabelAlignment = config("Panels - Ammo slots - Label style", "Horizontal alignment", TMPro.HorizontalAlignmentOptions.Left, "Horizontal alignment of text component in slot label");
            ammoSlotLabelWrappingMode = config("Panels - Ammo slots - Label style", "Text wrapping mode", TMPro.TextWrappingModes.Normal, "Size of text component in slot label");
            ammoSlotLabelMargin = config("Panels - Ammo slots - Label style", "Margin", new Vector4(3f, 0f, 3f, 0f), "Margin: left top right bottom");
            ammoSlotLabelFontSize = config("Panels - Ammo slots - Label style", "Font size", new Vector2(10f, 14f), "Min and Max text size in slot label");
            ammoSlotLabelFontColor = config("Panels - Ammo slots - Label style", "Font color", new Color(0.596f, 0.816f, 1f), "Text color in slot label");

            ammoSlotLabelAlignment.SettingChanged += (s, e) => EquipmentPanel.MarkDirty();
            ammoSlotLabelWrappingMode.SettingChanged += (s, e) => EquipmentPanel.MarkDirty();
            ammoSlotLabelMargin.SettingChanged += (s, e) => EquipmentPanel.MarkDirty();
            ammoSlotLabelFontSize.SettingChanged += (s, e) => EquipmentPanel.MarkDirty();
            ammoSlotLabelFontColor.SettingChanged += (s, e) => EquipmentPanel.MarkDirty();

            quickSlotGlobalKey1 = serverConfig("Progression - Global keys", "Quickslot 1", "defeated_gdking", "Comma-separated list of global keys and player unique keys. Slot will be active only if any key is enabled or list is not set. [Synced with Server]");
            quickSlotGlobalKey2 = serverConfig("Progression - Global keys", "Quickslot 2", "defeated_gdking", "Comma-separated list of global keys and player unique keys. Slot will be active only if any key is enabled or list is not set. [Synced with Server]");
            quickSlotGlobalKey3 = serverConfig("Progression - Global keys", "Quickslot 3", "defeated_bonemass", "Comma-separated list of global keys and player unique keys. Slot will be active only if any key is enabled or list is not set. [Synced with Server]");
            quickSlotGlobalKey4 = serverConfig("Progression - Global keys", "Quickslot 4", "defeated_dragon", "Comma-separated list of global keys and player unique keys. Slot will be active only if any key is enabled or list is not set. [Synced with Server]");
            quickSlotGlobalKey5 = serverConfig("Progression - Global keys", "Quickslot 5", "defeated_goblinking", "Comma-separated list of global keys and player unique keys. Slot will be active only if any key is enabled or list is not set. [Synced with Server]");
            quickSlotGlobalKey6 = serverConfig("Progression - Global keys", "Quickslot 6", "defeated_queen", "Comma-separated list of global keys and player unique keys. Slot will be active only if any key is enabled or list is not set. [Synced with Server]");

            ammoSlotsGlobalKey = serverConfig("Progression - Global keys", "Ammo slots", "", "Comma-separated list of global keys and player unique keys. Slots will be active only if any key is enabled or list is not set. [Synced with Server]");
            foodSlotsGlobalKey = serverConfig("Progression - Global keys", "Food slots", "", "Comma-separated list of global keys and player unique keys. Slots will be active only if any key is enabled or list is not set. [Synced with Server]");
            miscSlotsGlobalKey = serverConfig("Progression - Global keys", "Misc slots", "", "Comma-separated list of global keys and player unique keys. Slots will be active only if any key is enabled or list is not set. [Synced with Server]");

            utilitySlotGlobalKey1 = serverConfig("Progression - Global keys", "Extra utility slot 1", "defeated_bonemass", "Comma-separated list of global keys and player unique keys. Slot will be active only if any key is enabled or list is not set. [Synced with Server]");
            utilitySlotGlobalKey2 = serverConfig("Progression - Global keys", "Extra utility slot 2", "defeated_goblinking", "Comma-separated list of global keys and player unique keys. Slot will be active only if any key is enabled or list is not set. [Synced with Server]");
            utilitySlotGlobalKey3 = serverConfig("Progression - Global keys", "Extra utility slot 3", "defeated_queen", "Comma-separated list of global keys and player unique keys. Slot will be active only if any key is enabled or list is not set. [Synced with Server]");
            utilitySlotGlobalKey4 = serverConfig("Progression - Global keys", "Extra utility slot 4", "defeated_queen", "Comma-separated list of global keys and player unique keys. Slot will be active only if any key is enabled or list is not set. [Synced with Server]");

            ammoSlotsAvailableAfterDiscovery = serverConfig("Progression - Discovery", "Ammo slots", true, "Ammo slots will be active after acquiring first ammo item [Synced with Server]");
            utilitySlotAvailableAfterDiscovery = serverConfig("Progression - Discovery", "Utility slots", true, "Utility slots will be active after acquiring first utility item [Synced with Server]");
            foodSlotsAvailableAfterDiscovery = serverConfig("Progression - Discovery", "Food slots", true, "Food slots will be active after acquiring first food item [Synced with Server]");
            equipmentSlotsAvailableAfterDiscovery = serverConfig("Progression - Discovery", "Equipment slots", true, "Corresponding equipment slot will be active after acquiring first item [Synced with Server]");

            quickSlotGlobalKey1.SettingChanged += (s, e) => API.UpdateSlotActivation();
            quickSlotGlobalKey2.SettingChanged += (s, e) => API.UpdateSlotActivation();
            quickSlotGlobalKey3.SettingChanged += (s, e) => API.UpdateSlotActivation();
            quickSlotGlobalKey4.SettingChanged += (s, e) => API.UpdateSlotActivation();
            quickSlotGlobalKey5.SettingChanged += (s, e) => API.UpdateSlotActivation();
            quickSlotGlobalKey6.SettingChanged += (s, e) => API.UpdateSlotActivation();

            ammoSlotsGlobalKey.SettingChanged += (s, e) => API.UpdateSlotActivation();
            foodSlotsGlobalKey.SettingChanged += (s, e) => API.UpdateSlotActivation();
            miscSlotsGlobalKey.SettingChanged += (s, e) => API.UpdateSlotActivation();

            utilitySlotGlobalKey1.SettingChanged += (s, e) => API.UpdateSlotActivation();
            utilitySlotGlobalKey2.SettingChanged += (s, e) => API.UpdateSlotActivation();
            utilitySlotGlobalKey3.SettingChanged += (s, e) => API.UpdateSlotActivation();
            utilitySlotGlobalKey4.SettingChanged += (s, e) => API.UpdateSlotActivation();

            ammoSlotsAvailableAfterDiscovery.SettingChanged += (s, e) => API.UpdateSlotActivation();
            utilitySlotAvailableAfterDiscovery.SettingChanged += (s, e) => API.UpdateSlotActivation();
            foodSlotsAvailableAfterDiscovery.SettingChanged += (s, e) => API.UpdateSlotActivation();
            equipmentSlotsAvailableAfterDiscovery.SettingChanged += (s, e) => API.UpdateSlotActivation();

            utilitySlotItemDiscovered1 = serverConfig("Progression - Items", "Extra utility slot 1", "Wishbone", "Comma-separated list of items. Slot will be active only if any item is discovered or list is not set. [Synced with Server]");
            utilitySlotItemDiscovered2 = serverConfig("Progression - Items", "Extra utility slot 2", "Demister,GoldRubyRing,SilverRing", "Comma-separated list of items. Slot will be active only if any item is discovered or list is not set. [Synced with Server]");
            utilitySlotItemDiscovered3 = serverConfig("Progression - Items", "Extra utility slot 3", "", "Comma-separated list of items. Slot will be active only if any item is discovered or list is not set. [Synced with Server]");
            utilitySlotItemDiscovered4 = serverConfig("Progression - Items", "Extra utility slot 4", "", "Comma-separated list of items. Slot will be active only if any item is discovered or list is not set. [Synced with Server]");

            utilitySlotItemDiscovered1.SettingChanged += (s, e) => API.UpdateSlotActivation();
            utilitySlotItemDiscovered2.SettingChanged += (s, e) => API.UpdateSlotActivation();
            utilitySlotItemDiscovered3.SettingChanged += (s, e) => API.UpdateSlotActivation();
            utilitySlotItemDiscovered4.SettingChanged += (s, e) => API.UpdateSlotActivation();

            quickSlotItemDiscovered1 = serverConfig("Progression - Items", "Quickslot 1", "CryptKey", "Comma-separated list of items. Slot will be active only if any item is discovered or list is not set. [Synced with Server]");
            quickSlotItemDiscovered2 = serverConfig("Progression - Items", "Quickslot 2", "CryptKey", "Comma-separated list of items. Slot will be active only if any item is discovered or list is not set. [Synced with Server]");
            quickSlotItemDiscovered3 = serverConfig("Progression - Items", "Quickslot 3", "Wishbone", "Comma-separated list of items. Slot will be active only if any item is discovered or list is not set. [Synced with Server]");
            quickSlotItemDiscovered4 = serverConfig("Progression - Items", "Quickslot 4", "", "Comma-separated list of items. Slot will be active only if any item is discovered or list is not set. [Synced with Server]");
            quickSlotItemDiscovered5 = serverConfig("Progression - Items", "Quickslot 5", "", "Comma-separated list of items. Slot will be active only if any item is discovered or list is not set. [Synced with Server]");
            quickSlotItemDiscovered6 = serverConfig("Progression - Items", "Quickslot 6", "", "Comma-separated list of items. Slot will be active only if any item is discovered or list is not set. [Synced with Server]");

            quickSlotItemDiscovered1.SettingChanged += (s, e) => API.UpdateSlotActivation();
            quickSlotItemDiscovered2.SettingChanged += (s, e) => API.UpdateSlotActivation();
            quickSlotItemDiscovered3.SettingChanged += (s, e) => API.UpdateSlotActivation();
            quickSlotItemDiscovered4.SettingChanged += (s, e) => API.UpdateSlotActivation();
            quickSlotItemDiscovered5.SettingChanged += (s, e) => API.UpdateSlotActivation();
            quickSlotItemDiscovered6.SettingChanged += (s, e) => API.UpdateSlotActivation();

            extraRowPlayerKey1 = serverConfig("Progression - Inventory - Player keys", "Extra row 1", "GP_Bonemass", "Comma-separated list of Player unique keys. Extra inventory row will be active only if any key is enabled or list is not set. [Synced with Server]");
            extraRowPlayerKey2 = serverConfig("Progression - Inventory - Player keys", "Extra row 2", "GP_Moder", "Comma-separated list of Player unique keys. Extra inventory row will be active only if any key is enabled or list is not set. [Synced with Server]");
            extraRowPlayerKey3 = serverConfig("Progression - Inventory - Player keys", "Extra row 3", "GP_Yagluth", "Comma-separated list of Player unique keys. Extra inventory row will be active only if any key is enabled or list is not set. [Synced with Server]");
            extraRowPlayerKey4 = serverConfig("Progression - Inventory - Player keys", "Extra row 4", "GP_Queen", "Comma-separated list of Player unique keys. Extra inventory row will be active only if any key is enabled or list is not set. [Synced with Server]");
            extraRowPlayerKey5 = serverConfig("Progression - Inventory - Player keys", "Extra row 5", "GP_Fader", "Comma-separated list of Player unique keys. Extra inventory row will be active only if any key is enabled or list is not set. [Synced with Server]");

            extraRowPlayerKeyMinus2 = serverConfig("Progression - Inventory - Player keys", "Regular row 2", "", "Comma-separated list of Player unique keys. Regular inventory row will be active only if any key is enabled or list is not set. [Synced with Server]");
            extraRowPlayerKeyMinus1 = serverConfig("Progression - Inventory - Player keys", "Regular row 3", "GP_Eikthyr", "Comma-separated list of Player unique keys. Regular inventory row will be active only if any key is enabled or list is not set. [Synced with Server]");
            extraRowPlayerKeyVanilla = serverConfig("Progression - Inventory - Player keys", "Regular row 4", "GP_TheElder", "Comma-separated list of Player unique keys. Regular inventory row will be active only if any key is enabled or list is not set. [Synced with Server]");

            extraRowPlayerKey1.SettingChanged += (s, e) => API.UpdateSlots();
            extraRowPlayerKey2.SettingChanged += (s, e) => API.UpdateSlots();
            extraRowPlayerKey3.SettingChanged += (s, e) => API.UpdateSlots();
            extraRowPlayerKey4.SettingChanged += (s, e) => API.UpdateSlots();
            extraRowPlayerKey5.SettingChanged += (s, e) => API.UpdateSlots();

            extraRowPlayerKeyMinus2.SettingChanged += (s, e) => API.UpdateSlots();
            extraRowPlayerKeyMinus1.SettingChanged += (s, e) => API.UpdateSlots();
            extraRowPlayerKeyVanilla.SettingChanged += (s, e) => API.UpdateSlots();

            extraRowItemDiscovered1 = serverConfig("Progression - Inventory - Items", "Extra row 1", "Wishbone", "Comma-separated list of items. Extra inventory row will be active only if any item is discovered or list is not set. [Synced with Server]");
            extraRowItemDiscovered2 = serverConfig("Progression - Inventory - Items", "Extra row 2", "DragonTear", "Comma-separated list of items. Extra inventory row will be active only if any item is discovered or list is not set. [Synced with Server]");
            extraRowItemDiscovered3 = serverConfig("Progression - Inventory - Items", "Extra row 3", "YagluthDrop", "Comma-separated list of items. Extra inventory row will be active only if any item is discovered or list is not set. [Synced with Server]");
            extraRowItemDiscovered4 = serverConfig("Progression - Inventory - Items", "Extra row 4", "QueenDrop", "Comma-separated list of items. Extra inventory row will be active only if any item is discovered or list is not set. [Synced with Server]");
            extraRowItemDiscovered5 = serverConfig("Progression - Inventory - Items", "Extra row 5", "FaderDrop", "Comma-separated list of items. Extra inventory row will be active only if any item is discovered or list is not set. [Synced with Server]");

            extraRowItemDiscoveredMinus2 = serverConfig("Progression - Inventory - Items", "Regular row 2", "", "Comma-separated list of items. Regular inventory row will be active only if any item is discovered or list is not set. [Synced with Server]");
            extraRowItemDiscoveredMinus1 = serverConfig("Progression - Inventory - Items", "Regular row 3", "HardAntler", "Comma-separated list of items. Regular inventory row will be active only if any item is discovered or list is not set. [Synced with Server]");
            extraRowItemDiscoveredVanilla = serverConfig("Progression - Inventory - Items", "Regular row 4", "CryptKey", "Comma-separated list of items. Regular inventory row will be active only if any item is discovered or list is not set. [Synced with Server]");

            extraRowItemDiscovered1.SettingChanged += (s, e) => API.UpdateSlots();
            extraRowItemDiscovered2.SettingChanged += (s, e) => API.UpdateSlots();
            extraRowItemDiscovered3.SettingChanged += (s, e) => API.UpdateSlots();
            extraRowItemDiscovered4.SettingChanged += (s, e) => API.UpdateSlots();
            extraRowItemDiscovered5.SettingChanged += (s, e) => API.UpdateSlots();

            extraRowItemDiscoveredMinus2.SettingChanged += (s, e) => API.UpdateSlots();
            extraRowItemDiscoveredMinus1.SettingChanged += (s, e) => API.UpdateSlots();
            extraRowItemDiscoveredVanilla.SettingChanged += (s, e) => API.UpdateSlots();

            epicLootMagicItemUnequippedAlpha = config("Mods compatibility", "EpicLoot unequipped item alpha", 0.2f, "Make unequipped enchanted item more visible in equipment panel by making its background image more transparent.");
            epicLootExcludeMiscItemsFromSacrifice = config("Mods compatibility", "EpicLoot exclude misc items from sacrifice", defaultValue: true, "When Epic Loot hides equipped and hotbar items from sacrifice, also exclude items in misc slots.");
            bbhArrowsFindingAndCounting = config("Mods compatibility", "Fix best fit arrows finding when using BowsBeforeHoes Quiver", defaultValue: true, "Make BBH quiver respect item type and ammo type when game tries to find ammo and count it. Game restart is required after change.");
            recycle_N_ReclaimExcludeExtraSlots = config("Mods compatibility", "Prevent Recycle_N_Reclaim from recycling items in extra slots", defaultValue: true, "Recycle_N_Reclaim ignores items in hotbar only. Make it ignore items in extra slots");
            rebindConnectPanel = config("Mods compatibility", "Rebind Connect Panel", defaultValue: KeyCode.F2, "Change the key which used to open Connect Panel with current data");

            reducedInventoryPanel1 = config("Mods compatibility - Reduced inventory size", "Side panels group 1", defaultValue: "Armor", "Names of transforms, comma-separated, which should be positioned in top group ");
            reducedInventoryPanel2 = config("Mods compatibility - Reduced inventory size", "Side panels group 2", defaultValue: "Jewelcrafting Synergy,Trash", "Names of transforms, comma-separated, which should be positioned in middle group");
            reducedInventoryPanel3 = config("Mods compatibility - Reduced inventory size", "Side panels group 3", defaultValue: "Weight", "Names of transforms, comma-separated, which should be positioned in bottom group");

            reducedInventoryPanelVisibility1 = config("Mods compatibility - Reduced inventory size", "Panels to show with 1 row", defaultValue: "Weight", "Names of transforms, comma-separated, which should be shown with given inventory size");
            reducedInventoryPanelVisibility2 = config("Mods compatibility - Reduced inventory size", "Panels to show with 2 rows", defaultValue: "Armor,Weight", "Names of transforms, comma-separated, which should be shown with given inventory size");
            reducedInventoryPanelVisibility3 = config("Mods compatibility - Reduced inventory size", "Panels to show with 3 rows", defaultValue: "Armor,Weight,Jewelcrafting Synergy,Trash", "Names of transforms, comma-separated, which should be shown with given inventory size");

            reducedInventoryPanel1.SettingChanged += (s, e) => EquipmentPanel.UpdateSidePanels();
            reducedInventoryPanel2.SettingChanged += (s, e) => EquipmentPanel.UpdateSidePanels();
            reducedInventoryPanel3.SettingChanged += (s, e) => EquipmentPanel.UpdateSidePanels();

            reducedInventoryPanelVisibility1.SettingChanged += (s, e) => EquipmentPanel.UpdateSidePanels();
            reducedInventoryPanelVisibility2.SettingChanged += (s, e) => EquipmentPanel.UpdateSidePanels();
            reducedInventoryPanelVisibility3.SettingChanged += (s, e) => EquipmentPanel.UpdateSidePanels();

            // new default values were updated for new anchor point
            if (ammoSlotsHotBarOffset.Value == new Vector2(230f, 850f) && ammoSlotsHotBarAnchor.Value == RectTransformExtensions.ElementAnchor.BottomLeft)
                ammoSlotsHotBarOffset.Value = (Vector2)ammoSlotsHotBarOffset.DefaultValue;

            if (foodSlotsHotBarOffset.Value == new Vector2(230f, 996f) && foodSlotsHotBarAnchor.Value == RectTransformExtensions.ElementAnchor.BottomLeft)
                foodSlotsHotBarOffset.Value = (Vector2)foodSlotsHotBarOffset.DefaultValue;
                
            if (quickSlotsHotBarOffset.Value == new Vector2(230f, 923f) && quickSlotsHotBarAnchor.Value == RectTransformExtensions.ElementAnchor.BottomLeft)
                quickSlotsHotBarOffset.Value = (Vector2)quickSlotsHotBarOffset.DefaultValue;

            GetHotkeysConfigs().Do(cfg => cfg.SettingChanged += (s, e) => HotBars.PreventSimilarHotkeys.FillSimilarHotkey());
        }

        internal static IEnumerable<ConfigEntry<KeyboardShortcut>> GetHotkeysConfigs() => instance.Config.Where(kvp => kvp.Value.SettingType == typeof(KeyboardShortcut)).Select(kvp => kvp.Value as ConfigEntry<KeyboardShortcut>);

        public static void LogDebug(object data)
        {
            if (!loggingDebugEnabled.Value)
                return;

            try
            {
                instance.Logger.LogInfo(data);
            }
            catch
            {
                // Never let a broken BepInEx listener affect game/mod logic.
            }
        }

        public static void LogInfo(object data)
        {
            if (!loggingEnabled.Value)
                return;

            try
            {
                instance.Logger.LogInfo(data);
            }
            catch
            {
                // Never let a broken BepInEx listener affect game/mod logic.
            }
        }

        public static void LogMessage(object data)
        {
            try
            {
                instance.Logger.LogMessage(data);
            }
            catch
            {
                // Never let a broken BepInEx listener affect game/mod logic.
            }
        }

        public static void LogWarning(object data)
        {
            try
            {
                instance.Logger.LogWarning(data);
            }
            catch
            {
                // Never let a broken BepInEx listener affect game/mod logic.
            }
        }

        public static void LogCurrentLogLevel() => LogInfo($"Logging: Info {loggingEnabled.Value}, Debug {loggingDebugEnabled.Value}");

#pragma warning disable IDE1006 // Naming Styles
        ConfigEntry<T> config<T>(string group, string name, T defaultValue, ConfigDescription description, bool synchronizedSetting = false)
        {
            return configSync.AddConfigEntry(
                Config,
                group,
                name,
                defaultValue,
                description,
                syncMode: ConfigSyncMode.Conditional,
                serverControlledByDefault: synchronizedSetting).SourceConfig;
        }

        ConfigEntry<T> serverConfig<T>(string group, string name, T defaultValue, ConfigDescription description)
        {
            return configSync.AddConfigEntry(
                Config,
                group,
                name,
                defaultValue,
                description,
                syncMode: ConfigSyncMode.AlwaysServerControlled,
                serverControlledByDefault: true).SourceConfig;
        }

        ConfigEntry<T> config<T>(string group, string name, T defaultValue, string description, bool synchronizedSetting = false) => config(group, name, defaultValue, new ConfigDescription(description), synchronizedSetting);

        ConfigEntry<T> serverConfig<T>(string group, string name, T defaultValue, string description) => serverConfig(group, name, defaultValue, new ConfigDescription(description));
#pragma warning restore IDE1006 // Naming Styles

        private void LoadIcons()
        {
            LoadIcon("ammoslot.png", ref EquipmentPanel.ammoSlot);
            LoadIcon("miscslot.png", ref EquipmentPanel.miscSlot);
            LoadIcon("quickslot.png", ref EquipmentPanel.quickSlot);
            LoadIcon("lightenedslot.png", ref EquipmentPanel.lightenedSlot);

            LoadIcon("background.png", ref EquipmentPanel.background);
        }

        internal static void LoadIcon(string filename, ref Sprite icon)
        {
            Texture2D tex = new Texture2D(2, 2);
            if (LoadTexture(filename, ref tex))
                icon = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero);
            else
                Destroy(tex);
        }

        internal static bool LoadTextureFromConfigDirectory(string filename, ref Texture2D tex)
        {
            string fileInConfigFolder = Path.Combine(configDirectory, filename);
            if (!File.Exists(fileInConfigFolder))
                return false;

            LogInfo($"Loaded image from config folder: {filename}");
            return tex.LoadImage(File.ReadAllBytes(fileInConfigFolder));
        }

        internal static bool LoadTexture(string filename, ref Texture2D tex)
        {
            if (LoadTextureFromConfigDirectory(filename, ref tex))
                return true;

            tex.name = Path.GetFileNameWithoutExtension(filename);
            return tex.LoadImage(GetEmbeddedFileData(filename), true);
        }

        internal static byte[] GetEmbeddedFileData(string filename)
        {
            Assembly executingAssembly = Assembly.GetExecutingAssembly();

            string name = executingAssembly.GetManifestResourceNames().SingleOrDefault(str => str.EndsWith(filename));
            if (name.IsNullOrWhiteSpace())
                return null;

            Stream resourceStream = executingAssembly.GetManifestResourceStream(name);

            byte[] data = new byte[resourceStream.Length];
            resourceStream.Read(data, 0, data.Length);

            return data;
        }

        internal static bool IsAwaitingForSlotsUpdate() => instance.slotsUpdater != null;

        private System.Collections.IEnumerator slotsUpdater;

        internal void StartSlotsUpdateNextFrame()
        {
            if (IsAwaitingForSlotsUpdate())
                return;

            slotsUpdater = UpdateSlotsNextFrame();
            instance.StartCoroutine(slotsUpdater);
        }

        private static readonly WaitForEndOfFrame waitForFrame = new WaitForEndOfFrame();

        private System.Collections.IEnumerator UpdateSlotsNextFrame()
        {
            yield return waitForFrame;

            LogInfo("UpdateSlots delayed update");

            API.UpdateSlots();

            slotsUpdater = null;
        }
    }
}
