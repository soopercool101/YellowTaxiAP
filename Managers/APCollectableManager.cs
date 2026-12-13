using System;
using System.Linq;
using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Models;
using UnityEngine;
using YellowTaxiAP.Archipelago;
using YellowTaxiAP.Behaviours;
using YellowTaxiAP.Helpers;
using Color = UnityEngine.Color;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace YellowTaxiAP.Managers
{
    public class APCollectableManager
    {
        public static bool GoldenPropellerActive = false;
        public static bool GoldenSpringReceived = false;
        public static int PizzasReceived = 0;

        public APCollectableManager()
        {
            // BonusScript hooks
            On.BonusScript.Update += Update_AP;
            On.BonusScript.CoinPickedUpGet += BonusScript_CoinPickedUpGet;
            On.BonusScript.BunnyAlreadyPickedUpRefresh += BonusScript_BunnyAlreadyPickedUpRefresh;
            On.BonusScript.GearAlreadyPickedUpRefresh += BonusScript_GearAlreadyPickedUpRefresh;
            On.BonusScript.GearDaltonicTextureRefresh += BonusScript_GearDaltonicTextureRefresh;
            On.BonusScript.Awake += BonusScript_Awake;
            On.BonusScript.GoldenItemsResetPickupState += BonusScript_GoldenItemsResetPickupState;

            On.BenzinaioScript.DaltonicTextureRefresh += BenzinaioScript_DaltonicTextureRefresh;

            //On.BonusScript.CoinPickedUpSet += BonusScript_CoinPickedUpSet;
            //On.BonusScript.OnDestroy += BonusScript_OnDestroy;
#if DEBUG
            On.GameplayMaster.TimeAttackStart += GameplayMaster_TimeAttackStart;
            On.MapArea.MarkDiscovered += MapArea_MarkDiscovered;
#endif
            //On.Level.StartLoadedScene += Level_StartLoadedScene;

            On.PlayerScript.OnTriggerStay += PlayerScript_OnTriggerStay;

            On.GearAnimationScript.Update += GearAnimationScript_Update;
            On.GearAnimationScript.OnDestroy += GearAnimationScript_OnDestroy;

            On.GenericPickupAnimationScript.SpawnNew += GenericPickupAnimationScript_SpawnNew;

            On.BonusScriptChild_PizzaGreen.Awake += BonusScriptChild_PizzaGreen_Awake;
            On.BonusScriptChild_PizzaGreen.Update += BonusScriptChild_PizzaGreen_Update;

            On.BonusScript.SpawnCoinMoving += BonusScript_SpawnCoinMoving;
            On.BonusScript.SpawnCoinMoving10 += BonusScript_SpawnCoinMoving10;

            On.BowlingPinBundleScript.Awake += BowlingPinBundleScript_Awake;
        }

        private void BowlingPinBundleScript_Awake(On.BowlingPinBundleScript.orig_Awake orig, BowlingPinBundleScript self)
        {
            orig(self);

            // Because coin spawning is done in the middle of update, this is the cleanest way to do this
            // ...probably
            if (self.spawnMe)
            {
                var gameObject = Object.Instantiate(self.spawnMe);
                gameObject.GetComponent<BonusScript>().coinIndex = 10100 + (int)self.transform.position.z;
                gameObject.transform.position = new Vector3(-100000, -100000, -100000);
                self.spawnMe = gameObject;
            }
        }

        public static bool SuppressCoinSpawns;

        private BonusScript BonusScript_SpawnCoinMoving10(On.BonusScript.orig_SpawnCoinMoving10 orig, Vector3 position, Vector3 velocity)
        {
            return SuppressCoinSpawns ? null : orig(position, velocity);
        }

        private BonusScript BonusScript_SpawnCoinMoving(On.BonusScript.orig_SpawnCoinMoving orig, Vector3 position, Vector3 velocity)
        {
            return SuppressCoinSpawns ? null : orig(position, velocity);
        }

        private void BenzinaioScript_DaltonicTextureRefresh(On.BenzinaioScript.orig_DaltonicTextureRefresh orig, BenzinaioScript self)
        {
            if (self.gearHasPickedUpMaterial)
                return;

            if (!self.gearScr)
            {
                self.gearScr = BonusScript.gearsList.First(gear => gear.gearArrayIndex == self.gearId);
                self.gearScr.gearDaltonicMaterial = null;
            }
            SetGearColor(self.ingranaggioMeshRend, self.gearBaseMaterial, self.gearDaltonicMaterial, self.gearScr.rotateMe.GetChild(1).GetComponent<Light>());
            self.gearScr.myMeshRend.material = new Material(self.ingranaggioMeshRend.material);
        }

        private void BonusScript_GearDaltonicTextureRefresh(On.BonusScript.orig_GearDaltonicTextureRefresh orig, BonusScript self)
        {
            if (self.gearHasPickedupUpTexture)
                return;
            // This is used here to flag that the gear needs to match an oil pump and should not be rerolled
            if (self.gearDaltonicMaterial == null)
                return;
            SetGearColor(self.myMeshRend, self.gearBaseMaterial, self.gearDaltonicMaterial, self.rotateMe.GetChild(1).GetComponent<Light>());
        }

        private void SetGearColor(MeshRenderer myMeshRend, Material gearBaseMaterial, Material gearDaltonicMaterial, Light lightSource = null)
        {
            var gearSkin = Plugin.SlotData.GearSkin;
            if (gearSkin == YTGVSlotData.GearSkinType.Vanilla)
            {
                gearSkin = GameplayMaster.instance.timeAttackLevel
                    ? YTGVSlotData.GearSkinType.Ghost
                    : YTGVSlotData.GearSkinType.Solid;
            }
            else if (gearSkin == YTGVSlotData.GearSkinType.Inverse)
            {
                gearSkin = !GameplayMaster.instance.timeAttackLevel
                    ? YTGVSlotData.GearSkinType.Ghost
                    : YTGVSlotData.GearSkinType.Solid;
            }
            else if (gearSkin == YTGVSlotData.GearSkinType.RandomPerGear)
            {
                gearSkin = Random.RandomRangeInt(0, 2) == 0
                    ? YTGVSlotData.GearSkinType.Ghost
                    : YTGVSlotData.GearSkinType.Solid;
            }

            if (gearSkin == YTGVSlotData.GearSkinType.Solid)
            {
                switch (Plugin.SlotData.SolidGearColor)
                {
                    case YTGVSlotData.SolidGearColorType.Vanilla:
                        myMeshRend.sharedMaterial = Settings.colorblindModeEnabled ? gearDaltonicMaterial : gearBaseMaterial;
                        break;
                    case YTGVSlotData.SolidGearColorType.Green:
                        myMeshRend.sharedMaterial = gearBaseMaterial;
                        break;
                    case YTGVSlotData.SolidGearColorType.Blue:
                        myMeshRend.sharedMaterial = gearDaltonicMaterial;
                        break;
                    case YTGVSlotData.SolidGearColorType.Custom:
                        myMeshRend.sharedMaterial = AssetLoadinator.ColorGearMaterial;
                        lightSource?.color = myMeshRend.material.color;
                        break;
                    case YTGVSlotData.SolidGearColorType.RandomPerGear:
                        myMeshRend.sharedMaterial = AssetLoadinator.ColorGearMaterial;
                        var gearColor = new Color(Random.Range(0.0f, 1.0f), Random.Range(0.0f, 1.0f),
                            Random.Range(0.0f, 1.0f), 1.0f);
                        // Reduce odds of near-white gear by rerolling once
                        if (gearColor.r > 0.9f && gearColor.g > 0.9f && gearColor.b > 0.9f)
                        {
                            gearColor = new Color(Random.Range(0.0f, 1.0f), Random.Range(0.0f, 1.0f),
                                Random.Range(0.0f, 1.0f), 1.0f);
                        }
                        myMeshRend.material.color = gearColor;
                        lightSource?.color = myMeshRend.material.color;
                        break;
                }
            }
            else
            {
                switch (Plugin.SlotData.GhostGearColor)
                {
                    case YTGVSlotData.GhostGearColorType.Green:
                        myMeshRend.sharedMaterial = TaxiSkins.TaxiLocalGhost;
                        break;
                    case YTGVSlotData.GhostGearColorType.Gold:
                        myMeshRend.sharedMaterial = TaxiSkins.TaxiDownloadedGhost;
                        lightSource?.color = myMeshRend.material.color;
                        break;
                    case YTGVSlotData.GhostGearColorType.Custom:
                        myMeshRend.sharedMaterial = AssetLoadinator.ColorGearTimeTrialMaterial;
                        lightSource?.color = myMeshRend.material.color;
                        break;
                    case YTGVSlotData.GhostGearColorType.RandomPerGear:
                        myMeshRend.sharedMaterial = AssetLoadinator.ColorGearTimeTrialMaterial;
                        myMeshRend.material.color = new Color(Random.Range(0.0f, 1.0f), Random.Range(0.0f, 1.0f),
                            Random.Range(0.0f, 1.0f), 1.0f);
                        lightSource?.color = myMeshRend.material.color;
                        break;
                }
            }
        }

        private void BonusScriptChild_PizzaGreen_Awake(On.BonusScriptChild_PizzaGreen.orig_Awake orig, BonusScriptChild_PizzaGreen self)
        {
            orig(self);
            if (Plugin.SlotData.Pizzasanity)
            {
                var id = GetHashedLocationID(self.transform, Identifiers.PERLEVELPICKUP_ID);
                if (Plugin.ArchipelagoClient.LocationUncleared(id))
                {
                    self.myMeshRend.material = self.materialCanPickup;
                }
            }
        }
        private void BonusScriptChild_PizzaGreen_Update(On.BonusScriptChild_PizzaGreen.orig_Update orig, BonusScriptChild_PizzaGreen self)
        {
            var shouldntUpdatePickupDelay = self.pickupDelay > 1;
            orig(self);
            if (Plugin.SlotData.Pizzasanity && !shouldntUpdatePickupDelay)
            {
                self.pickupDelay = 0;
            }
        }

        // Ignore freezeplayer when quick pickups
        private GenericPickupAnimationScript GenericPickupAnimationScript_SpawnNew(On.GenericPickupAnimationScript.orig_SpawnNew orig, string prefabToPickup, float prefLocalYAngle, bool freezePlayer)
        {
            return orig(prefabToPickup, prefLocalYAngle, !Plugin.SlotData.QuickPickups && freezePlayer);
        }

        private void BonusScript_GoldenItemsResetPickupState(On.BonusScript.orig_GoldenItemsResetPickupState orig)
        {
            BonusScript.goldenSpringPickedOnce = Plugin.SlotData.QuickPickups;
            BonusScript.goldenPropellerPickedOnce = Plugin.SlotData.QuickPickups;
        }

        private void GearAnimationScript_OnDestroy(On.GearAnimationScript.orig_OnDestroy orig, GearAnimationScript self)
        {
            if (GearAnimationScript.instance == self)
                GearAnimationScript.instance = null;
            if (Plugin.IsInDebugScene)
                DebugLevelTrap.ExitDebugArea();
            else
                HudMasterScript.instance.UpdateGearsText();
        }

        private void BonusScript_GearAlreadyPickedUpRefresh(On.BonusScript.orig_GearAlreadyPickedUpRefresh orig, BonusScript self)
        {
            if (Plugin.IsInDebugScene)
            {
                self.gearHasPickedupUpTexture = false;
                self.GetComponentInChildren<MeshRenderer>(true).sharedMaterial = AssetLoadinator.DebugGearMaterial;
                self.gearOutlineTr.gameObject.SetActive(false);
                self.rotateMe.GetChild(1).GetComponent<Light>().color = self.myMeshRend.material.color;
                return;
            }
#if DEBUG
            if (DebugLocationHelper.Enabled)
            {
                if (DebugLocationHelper.KnownIDs.Any(o => o.Item2.ContainsKey(GetIDString(self))))
                {
                    self.GetComponentInChildren<MeshRenderer>().sharedMaterial = self.gearUsedMaterial;
                    self.gearHasPickedupUpTexture = true;
                    self.gearOutlineTr.gameObject.SetActive(false);
                    return;
                }
                else
                {
                    self.gearHasPickedupUpTexture = false;
                    self.GearDaltonicTextureRefresh();
                    return;
                }
            }
#endif
            var id = GetID(self);
            if (id != null && !Plugin.ArchipelagoClient.LocationUncleared(id.Value))
            {
                self.GetComponentInChildren<MeshRenderer>().sharedMaterial = self.gearUsedMaterial;
                self.gearHasPickedupUpTexture = true;
                self.gearOutlineTr.gameObject.SetActive(false);
            }
            else
            {
                self.gearHasPickedupUpTexture = false;
                self.GearDaltonicTextureRefresh();
            }
        }

        private void BonusScript_BunnyAlreadyPickedUpRefresh(On.BonusScript.orig_BunnyAlreadyPickedUpRefresh orig, BonusScript self)
        {
#if DEBUG
            if (DebugLocationHelper.Enabled)
            {
                self.myMeshRend.sharedMaterial =
                    DebugLocationHelper.KnownIDs.Any(o => o.Item2.ContainsKey(GetIDString(self)))
                        ? self.bunnyPickedUpMaterial
                        : self.bunnyDefaultMaterial;
                return;
            }
#endif
            if (Plugin.SlotData.Bunnysanity)
            {
                var id = GetID(self).GetValueOrDefault();
                //Plugin.Log($"Bunny {id} setting material Picked up: \"{self.bunnyPickedUpMaterial}\" | Not Picked up: \"{self.bunnyDefaultMaterial}\"");
                self.myMeshRend.sharedMaterial = Plugin.ArchipelagoClient.AllClearedLocations.Contains(id) || !Plugin.ArchipelagoClient.AllLocations.Contains(id) ? self.bunnyPickedUpMaterial : self.bunnyDefaultMaterial;
            }
            else
            {
                self.myMeshRend.sharedMaterial = APSaveController.BunnySave.HasBunny(GameplayMaster.instance.levelId, self.bunnyIndex) ? self.bunnyPickedUpMaterial : self.bunnyDefaultMaterial;
            }
        }

        private void BonusScript_Awake(On.BonusScript.orig_Awake orig, BonusScript self)
        {
            // A small number of coins are accidentally set as children of other coins, causing them to remove themselves when the parent is collected.
            if (self.transform.parent && self.transform.parent.gameObject.GetComponent<BonusScript>())
            {
                Plugin.Log($"Warning! {self.myIdentity} ({GetIDString(self)}) has a parent object ({self.transform.parent.gameObject.name})! Removing parent");
                self.transform.parent = null;
            }

            var bunnyNeedsRemoval = false;
            if (GameplayMaster.instance.levelId == Data.LevelId.Hub && self.myIdentity == BonusScript.Identity.bunny &&
                ((self.bunnyIndex == 1 && Plugin.SlotData.ExcludeSpikeBunny) || (self.bunnyIndex == 2 && Plugin.SlotData.ExcludeTopBunny)))
            {
                bunnyNeedsRemoval = true;
            }

            if (self.smallDdemoPositionOffset != new Vector3(0,0,0))
            {
#if DEBUG
                var id = GetIDString(self);
                var itemArea = DebugLocationHelper.GetKnownItemNameArea(id);
                var item = itemArea?.Item1 ?? "Unknown Item";
                var area = itemArea?.Item2 ?? "Unknown Area";
                //Plugin.Log($"In a demo, {item} ({id}) in {area} will be moved from {self.transform.position} to {self.transform.position + self.smallDdemoPositionOffset}");
#endif
                if (Plugin.SlotData.ExtraDemoCollectables)
                {
                    BonusScript demoBonus;
                    if (bunnyNeedsRemoval)
                    {
                        demoBonus = self;
                        self.transform.position += self.smallDdemoPositionOffset;
                        self.smallDdemoPositionOffset = new Vector3(0, 0, 0);
                        bunnyNeedsRemoval = false;
                    }
                    else
                    {
                        var demoOffset = self.smallDdemoPositionOffset;
                        self.smallDdemoPositionOffset = new Vector3(0, 0, 0);
                        var duplicated = Object.Instantiate(self.gameObject, self.transform.position + demoOffset, self.transform.rotation, self.transform.parent);
                        demoBonus = duplicated.GetComponent<BonusScript>();
                        self.smallDemoZoneMaster = -1;
                    }
                    switch (demoBonus.myIdentity)
                    {
                        case BonusScript.Identity.gear:
                            demoBonus.gearArrayIndex += 10000;
                            demoBonus.GearAlreadyPickedUpRefresh();
                            break;
                        case BonusScript.Identity.bunny:
                            demoBonus.bunnyIndex = demoBonus.bunnyIndex switch
                            {
                                1 => 4,
                                2 => 3,
                                _ => demoBonus.bunnyIndex + 10000
                            };
                            break;
                        default:
                            demoBonus.coinIndex += 10000;
                            break;
                    }
                }
            }

            if (bunnyNeedsRemoval)
            {
                ObjectHelper.DestroyImmediateRecursive(self.transform);
                return;
            }

            if (self.killCondition_GononoBombeach && Plugin.ArchipelagoClient.LocationUncleared(10100001))
            {
                self.KillMe();
            }
            orig(self);
            if (self.smallDemoZoneMaster >= 0 && self.smallDdemoPositionOffset == new Vector3(0, 0, 0))
            {
                //Plugin.Log($"Changing zone master for {self.name}");
                var withZoneMasterIndex = self.GetComponent<HideWithZoneMasterIndex>();
                withZoneMasterIndex.hideWhenZoneMasterId =
                [
                    self.smallDemoZoneMaster
                ];
            }

            if (self.myIdentity == BonusScript.Identity.invincibilitySpring)
            {
                self.gameObject.AddComponent<GoldenSpringUpdater>();
            }
            else if (self.myIdentity == BonusScript.Identity.goldenPropeller)
            {
                self.gameObject.AddComponent<GoldenPropellerUpdater>();
            }
            else if (self.myIdentity == BonusScript.Identity.morioMindPassword &&
                     ((Plugin.SlotData.ShuffleMoriosPassword && !Plugin.ArchipelagoClient.LocationUncleared(
                          (int)GameplayMaster.instance.levelId * 1_00_00000 +
                          (int)Identifiers.NotableLocations.HubMoriosPassword)) ||
                      (!Plugin.SlotData.ShuffleMoriosPassword && APSaveController.MiscSave.HasMoriosMindPassword)))
            {
                Object.Destroy(self.gameObject);
            }
        }

        /// <summary>
        /// Disable zoom to Morio on 3 gears, send location when showing the text
        /// </summary>
        private void GearAnimationScript_Update(On.GearAnimationScript.orig_Update orig, GearAnimationScript self)
        {
            if (self.done)
                return;
            self.initialGearCameraZoomOnPortal = false;
            if (self.timer <= Tick.Time * self.timeSpeed && self.newLevelSplashText1 != null)
            {
                var pickup = self.GetComponent<PickupInfo>();
                if (pickup)
                {
                    if (pickup.Scout.Flags.HasFlag(ItemFlags.Advancement))
                    {
                        self.newLevelSplashSound = "SoundNewLevelUnlockSplash";
                    }
                    else if (pickup.Scout.Flags.HasFlag(ItemFlags.NeverExclude))
                    {
                        self.newLevelSplashSound = "SoundSmallMissionClear";
                    }
                    else if (pickup.Scout.Flags.HasFlag(ItemFlags.Trap))
                    {
                        self.newLevelSplashSound = "SoundMenuError";
                    }
                    else if (pickup.Scout.Flags.HasFlag(ItemFlags.None))
                    {
                        self.newLevelSplashSound = "SoundLevelCollectiblePickup";
                    }

                    GiudgementScript.SpawnCustom(self.newLevelSplashText1, self.newLevelSplashText2, self.newLevelSplashSound, true, 1f);
                    self.newLevelSplashText1 = null;
                    Plugin.ArchipelagoClient.SendLocation(pickup.ID);
                }
            }
            orig(self);
        }


        public static long GetHashedLocationID(Transform t, int collectableId)
        {
            return (int)GameplayMaster.instance.levelId * 1_00_00000 + collectableId * 1_00000 + GetHashedLocation(t);
        }

        public static long GetHashedLocation(Transform t)
        {
            return Mathf.Abs(Mathf.RoundToInt(t.transform.position.x) + Mathf.RoundToInt(t.transform.position.z)) % 100000;
        }

        private bool BonusScript_CoinPickedUpGet(On.BonusScript.orig_CoinPickedUpGet orig, BonusScript self)
        {
#if DEBUG
            if (DebugLocationHelper.Enabled)
            {
                return self.coinIndex >= 0 && DebugLocationHelper.KnownIDs.Any(o => o.Item2.ContainsKey(GetIDString(self)));
            }
#endif
            var id = GetID(self);
            switch (self.myIdentity)
            {
                case BonusScript.Identity.coin:
                case BonusScript.Identity.bigCoin10:
                case BonusScript.Identity.bigCoin25:
                case BonusScript.Identity.bigCoin100:
                    return !id.HasValue || (Plugin.ArchipelagoClient.AllClearedLocations.Contains(id.Value) || !Plugin.ArchipelagoClient.AllLocations.Contains(id.Value));
                default:
                    return false;
            }
        }

#if DEBUG


        private void GameplayMaster_TimeAttackStart(On.GameplayMaster.orig_TimeAttackStart orig, GameplayMaster self)
        {
            DebugLocationHelper.GenerateJson(self.levelId.ToString());
            orig(self);
        }

        private string _previousSubarea = string.Empty;
        private void MapArea_MarkDiscovered(On.MapArea.orig_MarkDiscovered orig, MapArea self)
        {
            if (!_previousSubarea.Equals(self.areaNameKey))
            {
                _previousSubarea = self.areaNameKey;
                //Plugin.Log("Testing for mesh filters");
                //foreach (var obj in Object.FindObjectsOfType<MeshFilter>())
                //{
                //    Plugin.Log(obj.gameObject.name);
                //}

                var trimmedName = _previousSubarea;
                if (_previousSubarea.Contains("_NAME_"))
                {
                    trimmedName = _previousSubarea.Substring(_previousSubarea.IndexOf("_NAME_", StringComparison.Ordinal) + "_NAME_".Length);
                }
                DebugLocationHelper.GenerateJson(trimmedName);
            }
            orig(self);
        }
#endif
        private void PlayerScript_OnTriggerStay(On.PlayerScript.orig_OnTriggerStay orig, PlayerScript self, Collider other)
        {
            if (!Tick.IsGameRunning)
                return;
            if (other.gameObject.layer == 17)
            {
                var pickup = other.GetComponent<BonusScript>();
                if (pickup)
                {
                    if (pickup.pickupDelay > 0.0 || GameplayMaster.instance.gameOver || pickup.IsRestoring() || (DialogueScript.instance && pickup.myIdentity == BonusScript.Identity.gear))
                        return;
                    var id = GetID(pickup);
                    var alreadyTaken = !id.HasValue || Plugin.ArchipelagoClient.AllClearedLocations.Contains(id.Value) ||
                                       !Plugin.ArchipelagoClient.AllLocations.Contains(id.Value);
#if DEBUG
                    if (DebugLocationHelper.Enabled && alreadyTaken)
                    {
                        alreadyTaken = !id.HasValue;
                    }
#endif
                    switch (pickup.myIdentity)
                    {
                        case BonusScript.Identity.gear when Plugin.IsInDebugScene:
                            pickup.pickupDelay = 5;
                            Tick.Paused = true;
                            var animObj = Spawn.FromPool("GearPickupAnimationObject",
                                PlayerScript.instance.transform.position);
                            var animComponent = animObj.GetComponent<GearAnimationScript>();
                            animComponent.dialogueText = null;
                            animComponent.newLevelGoBackHubQuestion = false;
                            animComponent.newLevelSplashText1 = "Congratulations!";
                            animComponent.newLevelSplashText2 = $"Returning to {DebugLevelTrap.ReturnData.Item1}";
                            animComponent.newLevelSplashSound = "SoundNewLevelUnlockSplash";
                            animComponent.initialGearCameraZoomOnPortal = false;
                            animComponent.itWasANeverTakenGear = true;
                            animComponent.gearMesh.sharedMaterial = pickup.myMeshRend.sharedMaterial;
                            animComponent.gearMesh.GetComponent<Outline>().enabled = false;
                            animComponent.gearHolder.GetChild(0).gameObject.GetComponent<Light>().color =
                                animComponent.gearHolder.GetChild(1).gameObject.GetComponent<Light>().color =
                                    pickup.rotateMe.GetChild(1).GetComponent<Light>().color;
                            pickup.KillMe();
                            break;
                        case BonusScript.Identity.gear when id.HasValue:
                            pickup.pickupDelay = 5;
                            string str1 = null;
                            var str2 = "";
                            GameplayMaster.instance.UpdateLevelCollectedGearsNumber();
                            if (!alreadyTaken && !GameplayMaster.instance.timeAttackLevel)
                                MenuEventLeaderboard.GearsCollectedAdd(1);
                            if (!Data.IsLevelIdHub(GameplayMaster.instance.levelId))
                            {
                                foreach (var portal in PortalScript.list.Where(portal =>
                                             portal.targetLevel is Levels.Index.level_hub))
                                {
                                    portal.gameObject.SetActive(true);
                                    _ = (double) portal.transform.SetYAngle(
                                        CameraGame.instance.transform.GetYAngle());
                                }
                            }

                            Sound.Play_Unpausable("SoundGearPickup");
#if DEBUG
                            DebugLocationHelper.CheckLocation(pickup.ToString(), GetIDString(pickup));
#endif
                            if (alreadyTaken)
                            {
                                pickup.pickupDelay = 10;
                                if (!GameplayMaster.instance.timeAttackLevel)
                                {
                                    for (var index = 0; index < 10; ++index)
                                        BonusScript.SpawnCoinMoving(
                                            self.transform.position + new Vector3(0.0f, 0.5f, 0.0f),
                                            Utility.AngleToAxis3D(36 * index, 75f) * 24f);
                                }
                                else
                                {
                                    HudMasterScript.instance.gearShowCollectAnimation = true;
                                }

                                GenericPickupAnimationScript.SpawnNew("PickupVisualizer_AlreadyTakenGear",
                                    freezePlayer: false);
                                if (Plugin.SlotData.CollectedGearsAddTime)
                                    GameplayMaster.SetExtraTimer(5, true);
                            }
                            else if (Plugin.SlotData.QuickPickups || GameplayMaster.instance.timeAttackLevel || Plugin.CheatsEnabled)
                            {
                                var gear = GenericPickupAnimationScript.SpawnNew("PickupVisualizer_AlreadyTakenGear", freezePlayer: false);
                                gear.GetComponentInChildren<MeshRenderer>().material = pickup.myMeshRend.sharedMaterial;
                                Plugin.ArchipelagoClient.SendLocation(id.Value);
                                HudMasterScript.instance.gearShowCollectAnimation = true;
                                HudMasterScript.instance.UpdateGearsText();
                                GameplayMaster.SetExtraTimer(5, true);
                            }
                            else
                            {
                                ScoutedItemInfo info = null;
                                try
                                {
                                    info = Plugin.ArchipelagoClient.ScoutedLocations[id.Value];
                                    str1 = $"Found {info.ItemDisplayName}";
                                    str2 = info.Player.Name == ArchipelagoClient.ServerData.SlotName
                                        ? string.Empty
                                        : $"For {info.Player}";
                                }
                                catch (Exception ex)
                                {
                                    Plugin.BepinLogger.LogWarning("Scout Failure");
                                    Plugin.BepinLogger.LogError(ex);
                                    // Make sure we still send the location if the scout fails, since it will otherwise pose issue
                                    Plugin.ArchipelagoClient.SendLocation(id.Value);
                                }
                                Tick.Paused = true;
                                var obj = Spawn.FromPool("GearPickupAnimationObject",
                                    PlayerScript.instance.transform.position);
                                var pickupInfo = obj.AddComponent<PickupInfo>();
                                pickupInfo.ID = id.Value;
                                pickupInfo.Scout = info;
                                var component = obj.GetComponent<GearAnimationScript>();
                                component.dialogueText = null;
                                component.newLevelGoBackHubQuestion = false;
                                component.newLevelSplashText1 = str1;
                                component.newLevelSplashText2 = str2;
                                component.newLevelSplashSound = "SoundNewLevelUnlockSplash";
                                component.initialGearCameraZoomOnPortal = false;
                                component.itWasANeverTakenGear = true;
                                component.gearMesh.sharedMaterial = pickup.myMeshRend.sharedMaterial;
                                component.gearHolder.GetChild(0).gameObject.GetComponent<Light>().color =
                                    component.gearHolder.GetChild(1).gameObject.GetComponent<Light>().color =
                                        pickup.rotateMe.GetChild(1).GetComponent<Light>().color;
                                HudMasterScript.instance.gearShowCollectAnimation = true;
                            }

                            if (GameplayMaster.instance.timeAttackLevel)
                                HudMasterScript.instance.UpdateGearsText();
                            Controls.SetVibration(self.playerIndex, 0.5f);
                            if (ModMaster.instance.ModEnableGet())
                                ModMaster.instance.OnPlayerOnGearCollect(alreadyTaken);
                            pickup.KillMe();
                            return;
                        case BonusScript.Identity.bunny when pickup.bunnyIndex >= 0:
                            if (Plugin.SlotData.Bunnysanity)
                            {
                                if (!id.HasValue)
                                {
                                    Plugin.BepinLogger.LogError($"Could not get id for bunny {GameplayMaster.instance.levelId} {pickup.bunnyIndex}");
                                }
                                else
                                {
#if DEBUG
                                    DebugLocationHelper.CheckLocation(pickup.ToString(), GetIDString(pickup));
#endif
                                    Plugin.ArchipelagoClient.SendLocation(id.Value);
                                }
                            }
                            else
                            {
                                APSaveController.BunnySave.SetBunny(GameplayMaster.instance.levelId, pickup.bunnyIndex);
                            }
                            HudMasterScript.instance.UpdateBunniesTotalText();
                            MenuEventLeaderboard.BunniesCollectedAdd(1);
                            Sound.Play("SoundGoldenBunnyPickup");
                            if (!pickup.skipGenericPickupAnimation)
                            {
                                GenericPickupAnimationScript.SpawnNew("PickupVisualizer_GoldenBunny").GetComponentInChildren<MeshRenderer>().sharedMaterial = pickup.myMeshRend.sharedMaterial;
                            }
                            Controls.SetVibration(self.playerIndex, 0.5f);
                            pickup.KillMe();
                            return;
                        case BonusScript.Identity.coin:
                        case BonusScript.Identity.bigCoin10:
                        case BonusScript.Identity.bigCoin25:
                        case BonusScript.Identity.bigCoin100:
                            PickupCoinLocation(pickup, alreadyTaken);
                            return;
                        case BonusScript.Identity.morioMindPassword:
                            if (!pickup.skipGenericPickupAnimation)
                                GenericPickupAnimationScript.SpawnNew("PickupVisualizer_MorioMindKey");
                            Sound.Play("SoundLevelCollectiblePickup");
                            Controls.SetVibration(self.playerIndex, 0.5f);
                            if (ModMaster.instance.ModEnableGet())
                                ModMaster.instance.OnPlayerOnMorioMindKeyPickup();
#if DEBUG
                            DebugLocationHelper.CheckLocation("MindPassword", "12_11_00012");
#endif
                            if (Plugin.SlotData.ShuffleMoriosPassword)
                            {
                                Plugin.ArchipelagoClient.SendLocation((int)GameplayMaster.instance.levelId * 1_00_00000 + (int)Identifiers.NotableLocations.HubMoriosPassword);
                            }
                            else
                            {
                                APSaveController.MiscSave.HasMoriosMindPassword = true;
                            }

                            pickup.KillMe();
                            return;
                        case BonusScript.Identity.levelSpecific_PizzaGreen when id.HasValue:
#if DEBUG
                            DebugLocationHelper.CheckLocation("PizzaGreen", GetIDString(pickup));
#endif
                            if (Plugin.SlotData.Pizzasanity)
                            {
                                pickup.pickupDelay = 10f;
                                Plugin.ArchipelagoClient.SendLocation(id.Value);
                                if (!pickup.skipGenericPickupAnimation)
                                {
                                    var pizza = GenericPickupAnimationScript.SpawnNew("PickupVisualizer_GreenPizzaPiece", 0f, false);
                                    pizza.GetComponentInChildren<MeshRenderer>().material = pickup.myMeshRend.material;
                                }
                                Spawn.FromPool("Pt Star Rnbw - Rnd", pickup.transform.position + new Vector3(0f, 2f, 0f), Pool.instance.transform);
                                Sound.Play("SoundLevelCollectiblePickup");
                                Controls.SetVibration(self.playerIndex, 0.5f);
                                pickup.KillMe();
                                return;
                            }
                            break;
                    }
                }
            }
            orig(self, other);
        }

        public static void PickupCoinLocation(BonusScript coin, bool alreadyPickedUp)
        {
            coin.pickupDelay = 1;
            var amount = 1;
            switch (coin.myIdentity)
            {
                case BonusScript.Identity.coin:
                    Spawn.FromPool("Pt Star Yellow - Rnd Small", coin.transform.position + new Vector3(0.0f, 2f, 0.0f), Pool.instance.transform);
                    Controls.SetVibration(PlayerScript.instance.playerIndex, 0.25f);
                    break;
                case BonusScript.Identity.bigCoin10:
                    amount = 10;
                    Spawn.FromPool("Pt Star Yellow - Rnd Small", coin.transform.position + new Vector3(0.0f, 2f, 0.0f), Pool.instance.transform);
                    Controls.SetVibration(PlayerScript.instance.playerIndex, 0.35f);
                    break;
                case BonusScript.Identity.bigCoin25:
                    amount = 25;
                    Spawn.FromPool("Pt Star Rnbw - Rnd", coin.transform.position + new Vector3(0.0f, 0.5f, 0.0f), Pool.instance.transform);
                    Controls.SetVibration(PlayerScript.instance.playerIndex, 0.5f);
                    break;
                case BonusScript.Identity.bigCoin100:
                    amount = 100;
                    Spawn.FromPool("Pt Star Rnbw - Rnd", coin.transform.position + new Vector3(0.0f, 0.5f, 0.0f), Pool.instance.transform);
                    Controls.SetVibration(PlayerScript.instance.playerIndex, 0.5f);
                    break;
            }

            if (alreadyPickedUp)
            {
                // Coins that are not checks will give coins. Less coin grinding.
                switch (coin.myIdentity)
                {
                    case BonusScript.Identity.coin:
                        Spawn.FromPool("EffectCoinPickedup", PlayerScript.instance.transform.position,
                                Pool.instance.transform).GetComponentInChildren<MeshRenderer>().sharedMaterial =
                            coin.dobulePickupPreventionMaterial_Picked;
                        Sound.Play("SoundCoin");
                        break;
                    case BonusScript.Identity.bigCoin10:
                        amount += Data.CoinsLostGetBack(10);
                        Spawn.FromPool("EffectCoin10Pickedup", PlayerScript.instance.transform.position,
                            Pool.instance.transform).GetComponent<EffectScript>().CoinPickedEffectSetCoins(amount);
                        Sound.Play("SoundCoin10");
                        break;
                    case BonusScript.Identity.bigCoin25:
                        amount += Data.CoinsLostGetBack(25);
                        Spawn.FromPool("EffectCoin25Pickedup", PlayerScript.instance.transform.position,
                            Pool.instance.transform).GetComponent<EffectScript>().CoinPickedEffectSetCoins(amount);
                        Sound.Play("SoundCoin25");
                        break;
                    case BonusScript.Identity.bigCoin100:
                        amount += Data.CoinsLostGetBack(100);
                        Spawn.FromPool("EffectCoin100Pickedup", PlayerScript.instance.transform.position,
                            Pool.instance.transform).GetComponent<EffectScript>().CoinPickedEffectSetCoins(amount);
                        Sound.Play("SoundCoin25");
                        break;
                }
                Data.coinsCollected[Data.gameDataIndex] += amount;
                MenuEventLeaderboard.CoinsCollectedAdd(amount);
                if (ModMaster.instance.ModEnableGet())
                    ModMaster.instance.OnPlayerOnCoinCollect(amount);
            }
            else
            {
                var id = GetID(coin);
                if (id.HasValue)
                {
#if DEBUG
                    if (DebugLocationHelper.Enabled)
                    {
                        if (DebugLocationHelper.ExtraZoneInfo)
                        {
                            var zone = coin.transform.parent;
                            Plugin.Log($"Object found in zone: {zone.gameObject.name}");
                            GUIUtility.systemCopyBuffer = zone.gameObject.name;
                        }
                        DebugLocationHelper.CheckLocation(coin.myIdentity.ToString(), GetIDString(coin));
                        Data.coinsCollected[Data.gameDataIndex] += amount;
                        MenuEventLeaderboard.CoinsCollectedAdd(amount);
                        if (ModMaster.instance.ModEnableGet())
                            ModMaster.instance.OnPlayerOnCoinCollect(amount);
                    }
#endif
                    Plugin.ArchipelagoClient.SendLocation(id.Value);
                    PlayerScript.instance.CoinsSand(coin.transform);
                }
            }
            
            // Only update the coins collected bonus timer if timer is active
            // Otherwise it gets stored to be used if timer trap activates, resulting in a massive time increase immediately
            if (GameplayMaster.instance.useGameTimer)
            {
                GameplayMaster.instance.coinsCollectedTimerBonusCounter += amount;
                PlayerScript.instance.CoinsLimit25Reached();
                HudMasterScript.instance.shouldUpdateCoinsText = true;
            }

            coin.KillMe();
        }

        public static long? GetID(BonusScript item)
        {
            var baseID = (long)GameplayMaster.instance.levelId * 1_00_00000;
            return item.myIdentity switch
            {
                BonusScript.Identity.morioMindPassword => 12_00_00000,
                BonusScript.Identity.coin when item.coinIndex >= 0 => baseID + 300000 + item.coinIndex,
                BonusScript.Identity.bigCoin10 when item.coinIndex >= 0 => baseID + 300000 + item.coinIndex,
                BonusScript.Identity.bigCoin25 when item.coinIndex >= 0 => baseID + 300000 + item.coinIndex,
                BonusScript.Identity.bigCoin100 when item.coinIndex >= 0 => baseID + 300000 + item.coinIndex,
                BonusScript.Identity.gear => baseID + 100000 + item.gearArrayIndex,
                BonusScript.Identity.bunny => baseID + 200000 + item.bunnyIndex,
                BonusScript.Identity.levelSpecific_PizzaGreen => GetHashedLocationID(item.transform, Identifiers.PERLEVELPICKUP_ID),
                _ => null
            };
        }

        public static string GetIDString(BonusScript item)
        {
            string s = (int)GameplayMaster.instance.levelId + "_";
            switch (item.myIdentity)
            {
                case BonusScript.Identity.coin:
                    if (item.coinIndex < 0)
                        return null;
                    s += Identifiers.COIN_ID.ToString("D2") + "_" + item.coinIndex.ToString("D5");
                    break;
                case BonusScript.Identity.bigCoin10:
                    if (item.coinIndex < 0)
                        return null;
                    s += Identifiers.COINBAG_ID.ToString("D2") + "_" + item.coinIndex.ToString("D5");
                    break;
                case BonusScript.Identity.bigCoin25:
                    if (item.coinIndex < 0)
                        return null;
                    s += Identifiers.CHEST_ID.ToString("D2") + "_" + item.coinIndex.ToString("D5");
                    break;
                case BonusScript.Identity.bigCoin100:
                    if (item.coinIndex < 0)
                        return null;
                    s += Identifiers.SAFE_ID.ToString("D2") + "_" + item.coinIndex.ToString("D5");
                    break;
                case BonusScript.Identity.gear:
                    s += Identifiers.GEAR_ID.ToString("D2") + "_" + item.gearArrayIndex.ToString("D5");
                    break;
                case BonusScript.Identity.bunny:
                    s += Identifiers.BUNNY_ID.ToString("D2") + "_" + item.bunnyIndex.ToString("D5");
                    break;
                case BonusScript.Identity.levelSpecific_PizzaGreen:
                    s += Identifiers.PERLEVELPICKUP_ID.ToString("D2") + "_" + GetHashedLocation(item.transform).ToString("D5");
                    break;
                default:
                    return null;
            }
            return s;
        }

        private void Update_AP(On.BonusScript.orig_Update orig, BonusScript self)
        {
            if (self.myIdentity == BonusScript.Identity.goldenPropeller && !GoldenPropellerActive)
            {
                return;
            }
            orig(self);
        }
    }
}
