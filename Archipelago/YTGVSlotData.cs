using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEngine;
using YellowTaxiAP.Helpers;
using YellowTaxiAP.Managers;

namespace YellowTaxiAP.Archipelago
{
    public class YTGVSlotData
    {
        /// <summary>
        /// Backwards compatibility. Lowest x.y.0 version supported, where y is the lowest supported minor version
        /// </summary>
        public const int LowestSupportedMajorVersion = 0;
        /// <summary>
        /// Backwards compatibility. Lowest supported minor version in the lowest supported major version.
        /// </summary>
        public const int LowestSupportedMinorVersion = 7;
        /// <summary>
        /// Highest x.y.# version supported, where y is in the highest supported minor version
        /// Should be up to date with latest APWorld whenever a new version is released.
        /// </summary>
        public const int HighestSupportedMajorVersion = 0;
        /// <summary>
        /// Highest supported minor version in the highest supported major version.
        /// Should be up to date with latest APWorld whenever a new version is released.
        /// </summary>
        public const int HighestSupportedMinorVersion = 8;
        public bool FailedValidation { get; private set; }
        public long APWorldMajorVersion { get; set; }
        public long APWorldMinorVersion { get; set; }
        public long APWorldBuildVersion { get; set; }
        public string APWorldVersionString { get; set; }
        public static bool Loaded { get; private set; }

        public enum GoalType : long
        {
            Bombeach = 0,
            ToslaOffices = 1,
            MauriziosCity = 2,
            Moon = 3,
        }
        public GoalType Goal { get; private set; }

        public int ExpertLevel { get; private set; }
        public int TotalGears { get; private set; }
        public int TotalBunnies { get; private set; }
        public int GoalPortalCost { get; private set; }
        public bool RemoveGoalPortalLocations { get; private set; }

        public bool DeathLink { get; private set; }
        public int DeathLinkAmnesty { get; set; }
        public bool RingLink { get; private set; }
        public bool TrapLink { get; private set; }
        public bool TrapLinkUsesWhitelist { get; private set; }
        public List<string> TrapLinkWhiteList { get; private set; }
        public int PurchaseRebatePercent { get; private set; }
        public bool ShuffleGelaToni { get; private set; }
        public bool ShufflePizzaKing { get; private set; }
        public bool ShuffleOrangeSwitch { get; private set; }
        public bool ShuffleMoriosPassword { get; private set; }
        public bool ShuffleRocket { get; private set; }
        public bool ShuffleFullGame { get; private set; }
        public DemoPortalMode DemoPortalBehavior { get; private set; }
        public enum DemoPortalMode : long
        {
            Open = -1,
            Default = 2,
            NextFest = 3,
            Influencers = 4,
        }

        public bool ShufflePsychoTaxi { get; private set; }
        public bool ShuffleRat { get; private set; }
        public bool Bunnysanity { get; private set; }
        //public bool Checkpointsanity { get; private set; }
        //public bool Safesanity { get; private set; }
        //public bool Chestsanity { get; private set; }
        //public bool Coinbagsanity { get; private set; }
        //public bool Coinsanity { get; private set; }
        public bool Cheesesanity { get; private set; }
        public bool Pizzasanity { get; private set; }
        public byte PizzasanityCount { get; private set; }

        public enum HatsanityType : long
        {
            Disabled = 0,
            Hatsanity = 1,
            Shopsanity = 2,
        }
        public HatsanityType Hatsanity { get; private set; }
        public bool ExtraDemoCollectables { get; private set; }
        public enum MoveRandoType : long
        {
            Disabled = 0,
            Global = 3,
            PerLevel = 4,
        }
        public MoveRandoType ShuffleFlipOWill { get; private set; }

        public bool ShuffleSpinAttack { get; private set; }
        public bool ShuffleGlide { get; private set; }

        public bool ShuffleWorldMap { get; private set; }

        public bool ShuffleGoldenSpring { get; private set; }
        public bool ShuffleGoldenPropeller { get; private set; }
        public bool CanPacManJump { get; set; }

        public enum PizzaWheelsMode : long
        {
            Disabled = 0,
            Progression = 3,
            Useful = 2,
            Filler = 1,
        }

        public PizzaWheelsMode PizzaWheels { get; private set; }

        // Early location states, and explicitly excluded hubworld items
        public bool EarlyGelaToni { get; private set; }
        public bool EarlyPizzaKing { get; private set; }
        public bool EarlyRat { get; private set; }
        public bool EarlyBackflip { get; private set; }
        public bool EarlyPsychoTaxi { get; private set; }
        public bool EarlyOrangeSwitch { get; private set; }
        public bool EarlyGoldenSpring { get; private set; }
        public bool EarlyGoldenPropeller { get; private set; }
        public bool EarlyMoriosPassword { get; private set; }
        public bool EarlyRocket { get; private set; }
        public bool EarlySewerIsland { get; private set; }
        public bool EarlyPizzaWheels { get; private set; }
        public bool ExcludeSpikeBunny { get; private set; }
        public bool ExcludeTopBunny { get; private set; }
        public byte? BunniesPerKaizoLevel { get; private set; }

        public bool OpenGrannysIsland { get; private set; }
        public bool LockedMoriosLab { get; private set; }
        public bool StartInLab { get; private set; }
        public bool LockedMoriosWardrobe { get; private set; }

        public string FunnyFaces { get; private set; }

        public bool EasyAlienMosk { get; private set; }

        public enum MoriosMindLaserBehavior : long
        {
            Enabled = 0,
            Disabled = 1,
            MoriosBrainHat = 2,
            InceptionTopHat = 3,
            MoriosBrainOrInceptionTopHat = 4,
        }
        public MoriosMindLaserBehavior MindLaserBehavior { get; set; }

        public bool QuickPickups { get; private set; }
        public bool CollectedGearsAddTime { get; private set; }

        public int TaxiSkin { get; private set; }

        public enum LevelUnlockCondition : long
        {
            Special = -1,
            Open = 0,
            FullGame = 1,
            Item = 2,
            Exclude = 3,
        }
        public LevelUnlockCondition DreamMachineUnlockCondition { get; private set; }
        public LevelUnlockCondition GymGearsUnlockCondition { get; private set; }
        public LevelUnlockCondition FecalMattersUnlockCondition { get; private set; }
        public LevelUnlockCondition FlushedAwayUnlockCondition { get; private set; }

        public enum ShopHintType : long
        {
            Disabled = 0,
            Progression = 3,
            ProgressionAndUseful = 2,
            All = 1,
        }
        public ShopHintType ShopHints { get; private set; }

        public MorioCostume MorioHolidayCostume { get; private set; }

        public enum MorioCostume : long
        {
            RandomCostumePartsEveryLoad = -3,
            RandomCostumeEveryLoad = -2,
            Default = -1,
            None = 0,
            Halloween = 1,
            Christmas = 2,
            ValentinesDay = 3,
        }

        public enum CosmeticLoadOption : long
        {
            Special = -1,
            Vanilla = 0,
            Consistent = 1,
            RandomEveryLoad = 2,
            Singularity = 3,
        }

        public CosmeticLoadOption RandomizeMusic { get; private set; }
        public CosmeticLoadOption RandomizeSkyboxes { get; private set; }

        public enum GlitchedTaxiSkinType
        {
            Vanilla,
            GhostGreen,
            GhostGold,
            Custom,
            RandomPerLoad,
            RandomPerFlip,
        }
        
        public GlitchedTaxiSkinType GlitchedTaxiSkin { get; private set; }

        public Color? GlitchedTaxiCustomColor;

        public enum GearSkinType : long
        {
            Vanilla = 0,
            Inverse = 1,
            Solid = 2,
            Ghost = 3,
            RandomPerGear = 4,
        }
        public GearSkinType GearSkin { get; private set; }

        public enum SolidGearColorType
        {
            Vanilla,
            Green,
            Blue,
            Custom,
            RandomPerGear,
        }
        public SolidGearColorType SolidGearColor { get; private set; }

        public Color SolidGearCustomColor;

        public enum GhostGearColorType
        {
            Green,
            Gold,
            Custom,
            RandomPerGear,
        }
        public GhostGearColorType GhostGearColor { get; private set; }

        public Color GhostGearCustomColor;

        public YTGVSlotData()
        {
            // Defaults
        }

        public YTGVSlotData(Dictionary<string, object> slotData)
        {
            Plugin.Log("Getting Slot Data", true);
            if (slotData.TryGetValue("minor_version", out var minorVersion) && slotData.TryGetValue("major_version", out var majorVersion))
            {
                APWorldMajorVersion = (long)majorVersion;
                APWorldMinorVersion = (long)minorVersion;
                var buildVersionString = "X";
                if (slotData.TryGetValue("build_version", out var buildVersion))
                {
                    APWorldBuildVersion = (long)buildVersion;
                    buildVersionString = APWorldBuildVersion.ToString();
                }

                APWorldVersionString = $"{APWorldMajorVersion}.{APWorldMinorVersion}.{buildVersionString}";
                if (APWorldMajorVersion < LowestSupportedMajorVersion || (APWorldMajorVersion == LowestSupportedMajorVersion && APWorldMinorVersion < LowestSupportedMinorVersion))
                {
                    ArchipelagoClient.Authenticated = false;
                    Plugin.Log($"ERROR: Game was generated on version {APWorldVersionString} which is lower than lowest supported APWorld version {LowestSupportedMajorVersion}.{LowestSupportedMinorVersion}.0. Please update your APWorld or use an older version of the mod.", true);
                    FailedValidation = true;
                    return;
                }
                if (APWorldMajorVersion > HighestSupportedMajorVersion || (APWorldMajorVersion == HighestSupportedMajorVersion && APWorldMinorVersion > HighestSupportedMinorVersion))
                {
                    ArchipelagoClient.Authenticated = false;
                    Plugin.Log($"ERROR: Game was generated on version {APWorldVersionString} which is higher than highest supported APWorld version {HighestSupportedMajorVersion}.{HighestSupportedMinorVersion}.X. Please update your game mod.", true);
                    FailedValidation = true;
                    return;
                }
            }
            else
            {
                APWorldVersionString = "Unknown";
                Plugin.Log("No slot data for version found");
                ArchipelagoClient.Authenticated = false;
                Plugin.Log("ERROR: Game was generated on an unknown version, make sure your APWorld and game mod are up-to-date!", true);
                FailedValidation = true;
                return;
            }

            if (slotData.ContainsKey("goal"))
            {
                Goal = (GoalType) slotData["goal"];
            }
            else
            {
                Plugin.Log("No slot data for goal found");
            }

            if (slotData.ContainsKey("total_gears"))
            {
                TotalGears = (int) (long) slotData["total_gears"];
            }
            else
            {
                Plugin.Log("No slot data for total_gears found");
            }

            if (slotData.ContainsKey("total_bunnies"))
            {
                TotalBunnies = (int) (long) slotData["total_bunnies"];
            }
            else
            {
                Plugin.Log("No slot data for total_bunnies found");
            }

            if (slotData.ContainsKey("goal_portal_cost"))
            {
                GoalPortalCost = (int) (long) slotData["goal_portal_cost"];
            }
            else
            {
                Plugin.Log("No slot data for goal_portal_cost found");
            }

            if (slotData.ContainsKey("expert_level"))
            {
                ExpertLevel = (int)(long)slotData["expert_level"];
            }
            else
            {
                Plugin.Log("No slot data for expert_level found");
            }

            if (slotData.ContainsKey("remove_goal_portal_locations"))
            {
                RemoveGoalPortalLocations = (bool)slotData["remove_goal_portal_locations"];
            }
            else
            {
                Plugin.Log("No slot data for remove_goal_portal_locations found");
            }

            if (slotData.ContainsKey("death_link"))
            {
                DeathLink = (bool) slotData["death_link"];
            }
            else
            {
                Plugin.Log("No slot data for death_link found");
            }

            if (slotData.ContainsKey("death_link_amnesty"))
            {
                DeathLinkAmnesty = (int)(long) slotData["death_link_amnesty"];
            }
            else
            {
                DeathLinkAmnesty = 1;
                Plugin.Log("No slot data for death_link_amnesty found");
            }

            if (slotData.ContainsKey("ring_link"))
            {
                RingLink = (bool) slotData["ring_link"];
            }
            else
            {
                Plugin.Log("No slot data for ring_link found");
            }

            if (slotData.ContainsKey("trap_link"))
            {
                TrapLink = (bool)slotData["trap_link"];
            }
            else
            {
                Plugin.Log("No slot data for trap_link found");
            }

            if (slotData.ContainsKey("trap_link_whitelist"))
            {
                Plugin.Log("Trap Link Whitelist Loading");
                Plugin.Log(slotData["trap_link_whitelist"].GetType().ToString());
                TrapLinkWhiteList = [];
                TrapLinkUsesWhitelist = true;
                foreach (var trap in (JArray)slotData["trap_link_whitelist"])
                {
                    TrapLinkWhiteList.Add(trap.ToString());
                    // Ensure basic variants are accounted for
                    if (trap.ToString().Equals("Screen Flip Trap"))
                    {
                        TrapLinkWhiteList.Add("Flip Horizontal Trap");
                        TrapLinkWhiteList.Add("Flip Vertical Trap");
                    }
                    else if (trap.ToString().Equals("Slip Trap"))
                    {
                        TrapLinkWhiteList.Add("Banana Trap");
                    }
                }
            }
            else
            {
                TrapLinkUsesWhitelist = false;
                Plugin.Log("No slot data for trap_link_whitelist found");
            }

            if (slotData.ContainsKey("purchase_rebate_percent"))
            {
                PurchaseRebatePercent = (int)(long) slotData["purchase_rebate_percent"];
            }
            else
            {
                Plugin.Log("No slot data for purchase_rebate_percent found");
            }

            if (slotData.ContainsKey("shuffle_gela_toni"))
            {
                ShuffleGelaToni = (bool) slotData["shuffle_gela_toni"];
            }
            else
            {
                Plugin.Log("No slot data for shuffle_gela_toni found");
            }

            if (slotData.ContainsKey("shuffle_pizza_king"))
            {
                ShufflePizzaKing = (bool) slotData["shuffle_pizza_king"];
            }
            else
            {
                Plugin.Log("No slot data for shuffle_pizza_king found");
            }

            if (slotData.ContainsKey("shuffle_orange_switch"))
            {
                ShuffleOrangeSwitch = (bool) slotData["shuffle_orange_switch"];
            }
            else
            {
                Plugin.Log("No slot data for shuffle_orange_switch found");
            }

            if (slotData.ContainsKey("shuffle_morios_password"))
            {
                ShuffleMoriosPassword = (bool) slotData["shuffle_morios_password"];
            }
            else
            {
                Plugin.Log("No slot data for shuffle_morios_password found");
            }

            if (slotData.ContainsKey("rocket_unlock_condition"))
            {
                switch ((LevelUnlockCondition)(long)slotData["rocket_unlock_condition"])
                {
                    case LevelUnlockCondition.Exclude:
                        ShuffleRocket = false;
                        break;
                    case LevelUnlockCondition.Open:
                        ShuffleRocket = true;
                        APAreaStateManager.RocketEnabled = true;
                        break;
                    case LevelUnlockCondition.Item:
                        ShuffleRocket = true;
                        break;
                }
            }
            else if (slotData.ContainsKey("shuffle_rocket"))
            {
                ShuffleRocket = (bool) slotData["shuffle_rocket"];
            }
            else
            {
                Plugin.Log("No slot data for rocket_unlock_condition found");
            }

            if (slotData.ContainsKey("shuffle_full_game"))
            {
                ShuffleFullGame = (bool) slotData["shuffle_full_game"];
            }
            else
            {
                Plugin.Log("No slot data for shuffle_full_game found");
            }

            if (!ShuffleFullGame)
            {
                APAreaStateManager.FullGameUnlocked = true;
            }

            if (slotData.ContainsKey("demo_portal_mode"))
            {
                DemoPortalBehavior = (DemoPortalMode) slotData["demo_portal_mode"];
            }
            else
            {
                Plugin.Log("No slot data for demo_portal_mode found");
            }


            if (slotData.ContainsKey("psycho_taxi_unlock_condition"))
            {
                switch ((LevelUnlockCondition)(long)slotData["psycho_taxi_unlock_condition"])
                {
                    case LevelUnlockCondition.Exclude:
                        ShufflePsychoTaxi = false;
                        break;
                    case LevelUnlockCondition.Open:
                        ShufflePsychoTaxi = true;
                        Data.psychoTaxiMode1_Unlocked[Data.gameDataIndex] = true;
                        break;
                    case LevelUnlockCondition.Item:
                        ShufflePsychoTaxi = true;
                        break;
                }
            }
            else if (slotData.ContainsKey("shuffle_psycho_taxi"))
            {
                ShufflePsychoTaxi = (bool) slotData["shuffle_psycho_taxi"];
            }
            else
            {
                Plugin.Log("No slot data for psycho_taxi_unlock_condition found");
            }

            if (slotData.ContainsKey("dream_machine_unlock_condition"))
            {
                DreamMachineUnlockCondition = (LevelUnlockCondition)(long)slotData["dream_machine_unlock_condition"];
            }
            else
            {
                DreamMachineUnlockCondition = LevelUnlockCondition.FullGame;
                Plugin.Log("No slot data for dream_machine_unlock_condition found");
            }

            if (slotData.ContainsKey("shuffle_rat"))
            {
                ShuffleRat = (bool) slotData["shuffle_rat"];
            }
            else
            {
                Plugin.Log("No slot data for shuffle_rat found");
            }

            if (slotData.ContainsKey("bunnysanity"))
            {
                Bunnysanity = (bool) slotData["bunnysanity"];
            }
            else
            {
                Plugin.Log("No slot data for bunnysanity found");
            }

            if (slotData.ContainsKey("cheesesanity"))
            {
                Cheesesanity = (bool) slotData["cheesesanity"];
            }
            else
            {
                Plugin.Log("No slot data for cheesesanity found");
            }

            if (slotData.ContainsKey("pizzasanity"))
            {
                Pizzasanity = (bool)slotData["pizzasanity"];
            }
            else
            {
                Plugin.Log("No slot data for pizzasanity found");
            }

            if (slotData.ContainsKey("pizzasanity_count"))
            {
                PizzasanityCount = (byte)(long)slotData["pizzasanity_count"];
            }
            else
            {
                PizzasanityCount = 5;
                Plugin.Log("No slot data for pizzasanity_count found");
            }

            if (slotData.ContainsKey("hatsanity"))
            {
                Hatsanity = (HatsanityType)(long) slotData["hatsanity"];
            }
            else
            {
                Plugin.Log("No slot data for hatsanity found");
                Hatsanity = HatsanityType.Disabled;
            }

            if (slotData.ContainsKey("shuffle_flip_o_will"))
            {
                ShuffleFlipOWill = (MoveRandoType) (long) slotData["shuffle_flip_o_will"];
            }
            else
            {
                Plugin.Log("No slot data for shuffle_flip_o_will found");
            }

            if (slotData.ContainsKey("allow_top_down_jumps"))
            {
                CanPacManJump = (bool)slotData["allow_top_down_jumps"];
            }
            else
            {
                Plugin.Log("No slot data for allow_top_down_jumps found");
            }

            if (slotData.ContainsKey("shuffle_spin_attack"))
            {
                // TODO: Whenever I remove backwards compatibility for v0.7.0, bool version is deprecated
                if (slotData["shuffle_spin_attack"] is long l)
                {
                    ShuffleSpinAttack = l != 0;
                }
                else if (slotData["shuffle_spin_attack"] is bool b)
                {
                    ShuffleSpinAttack = b;
                }
            }
            else
            {
                Plugin.Log("No slot data for shuffle_spin_attack found");
                ShuffleSpinAttack = ShuffleFlipOWill != MoveRandoType.Disabled;
            }

            if (slotData.ContainsKey("shuffle_glide"))
            {
                ShuffleGlide = (bool) slotData["shuffle_glide"];
            }
            else
            {
                Plugin.Log("No slot data for shuffle_glide found");
            }

            if (slotData.ContainsKey("shuffle_world_map"))
            {
                ShuffleWorldMap = (bool)slotData["shuffle_world_map"];
            }
            else
            {
                Plugin.Log("No slot data for shuffle_world_map found");
            }

            if (slotData.ContainsKey("shuffle_golden_spring"))
            {
                ShuffleGoldenSpring = (bool) slotData["shuffle_golden_spring"];
            }
            else
            {
                Plugin.Log("No slot data for shuffle_golden_spring found");
            }

            if (slotData.ContainsKey("pizza_wheels"))
            {
                PizzaWheels = (PizzaWheelsMode)(long) slotData["pizza_wheels"];
            }
            else
            {
                Plugin.Log("No slot data for pizza_wheels found");
            }

            if (slotData.ContainsKey("shuffle_golden_propeller"))
            {
                ShuffleGoldenPropeller = (bool) slotData["shuffle_golden_propeller"];
            }
            else
            {
                Plugin.Log("No slot data for shuffle_golden_propeller found");
            }

            if (slotData.ContainsKey("extra_demo_collectables"))
            {
                ExtraDemoCollectables = (bool) slotData["extra_demo_collectables"];
            }
            else
            {
                Plugin.Log("No slot data for extra_demo_collectables found");
            }

            if (slotData.ContainsKey("early_gela_toni"))
            {
                EarlyGelaToni = (bool) slotData["early_gela_toni"];
            }
            else
            {
                Plugin.Log("No slot data for early_gela_toni found");
            }

            if (slotData.ContainsKey("early_pizza_king"))
            {
                EarlyPizzaKing = (bool) slotData["early_pizza_king"];
            }
            else
            {
                Plugin.Log("No slot data for early_pizza_king found");
            }

            if (slotData.ContainsKey("early_rat"))
            {
                EarlyRat = (bool) slotData["early_rat"];
            }
            else
            {
                Plugin.Log("No slot data for early_rat found");
            }

            if (slotData.ContainsKey("early_backflip"))
            {
                EarlyBackflip = (bool) slotData["early_backflip"];
            }
            else
            {
                Plugin.Log("No slot data for early_backflip found");
            }

            if (slotData.ContainsKey("early_psycho_taxi"))
            {
                EarlyPsychoTaxi = (bool) slotData["early_psycho_taxi"];
            }
            else
            {
                Plugin.Log("No slot data for early_psycho_taxi found");
            }

            if (slotData.ContainsKey("early_orange_switch"))
            {
                EarlyOrangeSwitch = (bool) slotData["early_orange_switch"];
            }
            else
            {
                Plugin.Log("No slot data for early_orange_switch found");
            }

            if (slotData.ContainsKey("early_golden_spring"))
            {
                EarlyGoldenSpring = (bool) slotData["early_golden_spring"];
            }
            else
            {
                Plugin.Log("No slot data for early_golden_spring found");
            }

            if (slotData.ContainsKey("early_golden_propeller"))
            {
                EarlyGoldenPropeller = (bool) slotData["early_golden_propeller"];
            }
            else
            {
                Plugin.Log("No slot data for early_golden_propeller found");
            }

            if (slotData.ContainsKey("early_morios_password"))
            {
                EarlyMoriosPassword = (bool) slotData["early_morios_password"];
            }
            else
            {
                Plugin.Log("No slot data for early_morios_password found");
            }

            if (slotData.ContainsKey("early_rocket"))
            {
                EarlyRocket = (bool) slotData["early_rocket"];
            }
            else
            {
                Plugin.Log("No slot data for early_rocket found");
            }

            if (slotData.ContainsKey("exclude_spike_bunny"))
            {
                ExcludeSpikeBunny = (bool) slotData["exclude_spike_bunny"];
            }
            else
            {
                Plugin.Log("No slot data for exclude_spike_bunny found");
            }

            if (slotData.ContainsKey("exclude_top_bunny"))
            {
                ExcludeTopBunny = (bool) slotData["exclude_top_bunny"];
            }
            else
            {
                Plugin.Log("No slot data for exclude_top_bunny found");
            }


            if (slotData.ContainsKey("bunnies_per_kaizo_level"))
            {
                BunniesPerKaizoLevel = (byte)(long)slotData["bunnies_per_kaizo_level"];
                Plugin.Log($"Bunnies per kaizo level: {BunniesPerKaizoLevel.Value}");
            }
            else
            {
                // This means use the level bunny count
                BunniesPerKaizoLevel = null;
            }

            if (slotData.ContainsKey("open_grannys_island"))
            {
                OpenGrannysIsland = (bool) slotData["open_grannys_island"];
            }
            else
            {
                Plugin.Log("No slot data for open_grannys_island found");
            }

            if (slotData.ContainsKey("locked_morios_lab"))
            {
                LockedMoriosLab = (bool) slotData["locked_morios_lab"];
            }
            else
            {
                Plugin.Log("No slot data for locked_morios_lab found");
            }

            if (slotData.ContainsKey("gym_gears_unlock_condition"))
            {
                GymGearsUnlockCondition = (LevelUnlockCondition) (long) slotData["gym_gears_unlock_condition"];
            }
            else
            {
                GymGearsUnlockCondition = LevelUnlockCondition.Exclude;
                Plugin.Log("No slot data for gym_gears_unlock_condition found");
            }

            if (slotData.ContainsKey("fecal_matters_unlock_condition"))
            {
                FecalMattersUnlockCondition = (LevelUnlockCondition)(long) slotData["fecal_matters_unlock_condition"];
            }
            else
            {
                FecalMattersUnlockCondition = LevelUnlockCondition.Exclude;
                Plugin.Log("No slot data for fecal_matters_unlock_condition found");
            }

            if (slotData.ContainsKey("flushed_away_unlock_condition"))
            {
                FlushedAwayUnlockCondition = (LevelUnlockCondition)(long) slotData["flushed_away_unlock_condition"];
            }
            else
            {
                FlushedAwayUnlockCondition = LevelUnlockCondition.Exclude;
                Plugin.Log("No slot data for flushed_away_unlock_condition found");
            }

            if (slotData.ContainsKey("lab_start"))
            {
                StartInLab = (bool) slotData["lab_start"];
            }
            else
            {
                Plugin.Log("No slot data for lab_start found");
            }

            if (slotData.ContainsKey("locked_morios_wardrobe"))
            {
                LockedMoriosWardrobe = (bool) slotData["locked_morios_wardrobe"];
            }
            else
            {
                Plugin.Log("No slot data for locked_morios_wardrobe found");
            }

            if (slotData.ContainsKey("funny_faces"))
            {
                FunnyFaces = slotData["funny_faces"].ToString();
            }
            else
            {
                Plugin.Log("No slot data for funny_faces found");
            }

            if (slotData.ContainsKey("early_sewer_island"))
            {
                EarlySewerIsland = (bool) slotData["early_sewer_island"];
            }
            else
            {
                Plugin.Log("No slot data for early_sewer_island found");
            }

            if (slotData.ContainsKey("easy_alien_mosk"))
            {
                EasyAlienMosk = (bool)slotData["easy_alien_mosk"];
            }
            else
            {
                Plugin.Log("No slot data for easy_alien_mosk found");
            }

            if (slotData.ContainsKey("morios_mind_laser_behavior"))
            {
                MindLaserBehavior = (MoriosMindLaserBehavior)(long)slotData["morios_mind_laser_behavior"];
            }
            else
            {
                Plugin.Log("No slot data for morios_mind_laser_behavior found");
            }

            if (slotData.ContainsKey("quick_pickups"))
            {
                QuickPickups = (bool)slotData["quick_pickups"];
                BonusScript.GoldenItemsResetPickupState();
            }
            else
            {
                Plugin.Log("No slot data for quick_gear_pickups found");
            }

            if (slotData.ContainsKey("collected_gears_add_time"))
            {
                CollectedGearsAddTime = (bool)slotData["collected_gears_add_time"];
            }
            else
            {
                Plugin.Log("No slot data for collected_gears_add_time found");
            }

            if (slotData.ContainsKey("shop_hints"))
            {
                ShopHints = (ShopHintType)(long) slotData["shop_hints"];
            }
            else
            {
                Plugin.Log("No slot data for shop_hints found");
            }

            if (slotData.ContainsKey("taxi_skin"))
            {
                TaxiSkin = (int)(long)slotData["taxi_skin"];
            }
            else
            {
                Plugin.Log("No slot data for taxi_skin found");
            }

            if (slotData.ContainsKey("locked_time_trials"))
            {
                // We really only need to care if time trials are open or not
                if ((long) slotData["locked_time_trials"] == 0)
                {
                    APAreaStateManager.TimeTrial1Unlocked = APAreaStateManager.TimeTrial2Unlocked =
                        APAreaStateManager.TimeTrial3Unlocked = true;
                }
            }
            else
            {
                // Bugfix, unlock all time trials. Would rather have 20 OoL checks than 20 unobtainable ones
                Plugin.Log("No slot data for locked_time_trials found");
                APAreaStateManager.TimeTrial1Unlocked = APAreaStateManager.TimeTrial2Unlocked =
                    APAreaStateManager.TimeTrial3Unlocked = true;
            }

            if (slotData.ContainsKey("early_pizza_wheels"))
            {
                EarlyPizzaWheels = (bool) slotData["early_pizza_wheels"];
            }
            else
            {
                Plugin.Log("No slot data for early_pizza_wheels found");
            }

            if (slotData.ContainsKey("morio_costume"))
            {
                MorioHolidayCostume = (MorioCostume)(long)slotData["morio_costume"];
            }
            else
            {
                MorioHolidayCostume = MorioCostume.Default;
                Plugin.Log("No slot data for morio_costume found");
            }


            if (slotData.ContainsKey("level_order"))
            {
                Plugin.Log("Loading level_order");
                var levels = new List<Data.LevelId>();
                foreach (var level in (JArray)slotData["level_order"])
                {
                    levels.Add((Data.LevelId)(int)level);
                }

                APPortalManager.RandomizedPortalLevelOrder = levels.ToArray();
            }

            Plugin.ValidSongs = Plugin.KnownSongs.ToList();
            if (slotData.ContainsKey("randomize_music"))
            {
                RandomizeMusic = (CosmeticLoadOption)(long)slotData["randomize_music"];
                // For consistent music, craft a dictionary based on the music order
                if (RandomizeMusic == CosmeticLoadOption.Consistent)
                {
                    var i = 0;
                    Plugin.Log("Loading Music Dict:");
                    APMusicAndSkyManager.ConsistentMusicMap = new Dictionary<string, string>();
                    foreach (var song in (JArray)slotData["music_order"])
                    {
                        var key = Plugin.KnownSongs[i];
                        var value = Plugin.KnownSongs[(int)song];
                        Plugin.Log($"[{i}] {key} -> {value}");
                        i++;
                        APMusicAndSkyManager.ConsistentMusicMap.Add(key, value);
                    }
                }
                else if (RandomizeMusic is CosmeticLoadOption.RandomEveryLoad or CosmeticLoadOption.Special)
                {
                    if (!(bool)slotData["include_title_and_credits_music"])
                    {
                        Plugin.ValidSongs.Remove("SoundtrackMainMenu");
                        Plugin.ValidSongs.Remove("SoundtrackCredits");
                    }

                    if ((bool)slotData["separate_boss_music"])
                    {
                        Plugin.ValidBossSongs = [];
                        foreach (var song in Plugin.BossSongs)
                        {
                            Plugin.ValidSongs.Remove(song);
                            Plugin.ValidBossSongs.Add(song);
                        }
                    }
                    else
                    {
                        Plugin.ValidBossSongs = Plugin.ValidSongs;
                    }
                    
                    Plugin.Log($"Random every load music has {Plugin.ValidSongs.Count} songs");
                }
            }
            else
            {
                Plugin.Log("No slot data for randomize_music found");
            }

            Plugin.ValidBGs = Plugin.KnownBGs.ToList();
            if (slotData.ContainsKey("randomize_skyboxes"))
            {
                RandomizeSkyboxes = (CosmeticLoadOption)(long)slotData["randomize_skyboxes"];
                // For consistent skyboxes, craft a dictionary based on the music order
                if (RandomizeSkyboxes == CosmeticLoadOption.Consistent)
                {
                    var i = 0;
                    Plugin.Log("Loading Skybox Dict:");
                    APMusicAndSkyManager.ConsistentSkyboxMap = new Dictionary<string, string>();
                    foreach (var skybox in (JArray)slotData["skybox_order"])
                    {
                        var key = Plugin.ValidBGs[i];
                        var value = Plugin.ValidBGs[(int)skybox];
                        Plugin.Log($"[{i}] {key} -> {value}");
                        i++;
                        APMusicAndSkyManager.ConsistentSkyboxMap.Add(key, value);
                    }
                    // Duplicate skyboxes
                    APMusicAndSkyManager.ConsistentSkyboxMap.Add("Background Soffitto Castello", APMusicAndSkyManager.ConsistentSkyboxMap["Background Black"]);
                    APMusicAndSkyManager.ConsistentSkyboxMap.Add("Background Soffitto ToslaHQ", APMusicAndSkyManager.ConsistentSkyboxMap["Background Soffitto Laboratorio"]);
                }
                else if (RandomizeSkyboxes == CosmeticLoadOption.RandomEveryLoad)
                {
                    if ((bool)slotData["exclude_boring_skyboxes"])
                    {
                        Plugin.ValidBGs.Remove("Background Soffitto Laboratorio");
                        Plugin.ValidBGs.Remove("Background Black");
                        Plugin.ValidBGs.Remove("");
                    }
                }
            }
            else
            {
                Plugin.Log("No slot data for randomize_skyboxes found");
            }

            if (slotData.ContainsKey("glitched_taxi_skin_color"))
            {
                switch (slotData["glitched_taxi_skin_color"].ToString())
                {
                    case "vanilla_orange":
                        GlitchedTaxiSkin = GlitchedTaxiSkinType.Vanilla;
                        break;
                    case "time_attack_green":
                        GlitchedTaxiSkin = GlitchedTaxiSkinType.GhostGreen;
                        break;
                    case "time_attack_gold":
                        GlitchedTaxiSkin = GlitchedTaxiSkinType.GhostGold;
                        break;
                    case "random_every_load":
                    case "random_per_load":
                        GlitchedTaxiSkin = GlitchedTaxiSkinType.RandomPerLoad;
                        break;
                    case "random_every_flip":
                    case "random_per_flip":
                        GlitchedTaxiSkin = GlitchedTaxiSkinType.RandomPerFlip;
                        break;
                    default:
                        GlitchedTaxiSkin = GlitchedTaxiSkinType.Custom;
                        ColorUtility.TryParseHtmlString(slotData["glitched_taxi_skin_color"].ToString(),
                            out var glitchedTaxiColor);
                        GlitchedTaxiCustomColor = glitchedTaxiColor;
                        break;
                }
            }
            else
            {
                GlitchedTaxiSkin = GlitchedTaxiSkinType.Vanilla;
                Plugin.Log("No slot data for glitched_taxi_skin_color found");
            }

            if (slotData.ContainsKey("gear_type"))
            {
                GearSkin = (GearSkinType)(long)slotData["gear_type"];
            }
            else
            {
                Plugin.Log("No slot data for gear_type found");
            }

            if (slotData.ContainsKey("standard_gear_color"))
            {
                switch (slotData["standard_gear_color"].ToString())
                {
                    case "default":
                        SolidGearColor = SolidGearColorType.Vanilla;
                        break;
                    case "vanilla_green":
                        SolidGearColor = SolidGearColorType.Green;
                        break;
                    case "vanilla_colorblind_blue":
                        SolidGearColor = SolidGearColorType.Blue;
                        break;
                    case "random_per_gear":
                        SolidGearColor = SolidGearColorType.RandomPerGear;
                        break;
                    default:
                        SolidGearColor = SolidGearColorType.Custom;
                        ColorUtility.TryParseHtmlString(slotData["standard_gear_color"].ToString(),
                            out SolidGearCustomColor);
                        AssetLoadinator.ColorGearMaterial.color = SolidGearCustomColor;
                        break;
                }
            }
            else
            {
                SolidGearColor = SolidGearColorType.Vanilla;
                Plugin.Log("No slot data for standard_gear_color found");
            }

            if (slotData.ContainsKey("time_attack_gear_color"))
            {
                switch (slotData["time_attack_gear_color"].ToString())
                {
                    case "vanilla_green":
                        GhostGearColor = GhostGearColorType.Green;
                        break;
                    case "gold":
                        GhostGearColor = GhostGearColorType.Gold;
                        break;
                    case "random_per_gear":
                        GhostGearColor = GhostGearColorType.RandomPerGear;
                        break;
                    default:
                        GhostGearColor = GhostGearColorType.Custom;
                        ColorUtility.TryParseHtmlString(slotData["time_attack_gear_color"].ToString(),
                            out GhostGearCustomColor);
                        AssetLoadinator.ColorGearTimeTrialMaterial.color = GhostGearCustomColor;
                        break;
                }
            }
            else
            {
                GhostGearColor = GhostGearColorType.Green;
                Plugin.Log("No slot data for time_attack_gear_color found");
            }

            if (slotData.ContainsKey("hat_world_membership"))
            {
                APHatManager.HatWorldNeedsMembership = (bool)slotData["hat_world_membership"];
            }
            else
            {
                APHatManager.HatWorldNeedsMembership = false;
                Plugin.Log("No slot data for hat_world_membership found");
            }

            if (slotData.ContainsKey("hat_prices"))
            {
                Plugin.Log("hat_prices is " + slotData["hat_prices"].GetType());
                APHatManager.RandomizedHatPrices = JObject.FromObject((JObject)slotData["hat_prices"])
                    .ToObject<Dictionary<long, int>>();
            }
            else
            {
                Plugin.Log("No slot data for hat_prices found");
            }


            if (!LocationsByMapArea.LocationsByMapAreaDictionary["LEVEL_PSYCHO_TAXI"]
                    .Intersect(Plugin.ArchipelagoClient.AllLocations).Any())
            {
                Plugin.Log("No Psycho Taxi locations, setting variables accordingly");
                Data.psychoTaxiMode1_ExplanationDialogueShown[Data.gameDataIndex] = false;
                APPlayerManager.PerLevelBoostItems[Data.LevelId.L20_PsychoTaxi] = 2;
                APPlayerManager.PerLevelJumpItems[Data.LevelId.L20_PsychoTaxi] = 2;
            }
            else
            {
                Plugin.Log("Psycho Taxi locations, setting variables accordingly");
                Data.psychoTaxiMode1_ExplanationDialogueShown[Data.gameDataIndex] = true;
            }

            Plugin.Log("Load successful");

            Loaded = true;
        }
    }
}
