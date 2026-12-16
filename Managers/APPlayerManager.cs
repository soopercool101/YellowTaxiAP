using System.Collections.Generic;
using UnityEngine;
using YellowTaxiAP.Archipelago;
using YellowTaxiAP.Behaviours;
using YellowTaxiAP.Helpers;

namespace YellowTaxiAP.Managers
{
    public class APPlayerManager
    {
        public static int BoostLevel => Plugin.CheatsEnabled ? GlobalBoostItems : Plugin.SlotData.ShuffleFlipOWill switch
        {
            YTGVSlotData.MoveRandoType.Disabled => 2,
            YTGVSlotData.MoveRandoType.PerLevel => Plugin.IsInDebugScene ? 2 : PerLevelBoostItems[GameplayMaster.instance?.levelId ?? Data.LevelId.Hub],
            _ => Plugin.IsInDebugScene ? 2 : GlobalBoostItems
        };
        public static int GlobalBoostItems = 0;

        public static Dictionary<Data.LevelId, int> PerLevelBoostItems = new()
        {
            { Data.LevelId.Hub, 0 },
            { Data.LevelId.L1_Bombeach, 0 },
            { Data.LevelId.L2_PizzaTime, 0 },
            { Data.LevelId.L3_MoriosHome, 0 },
            { Data.LevelId.L4_ArcadePanik, 0 },
            { Data.LevelId.L5_ToslaOffices, 0 },
            { Data.LevelId.L6_Gym, 0 },
            { Data.LevelId.L7_PoopWorld, 0 },
            { Data.LevelId.L8_Sewers, 0 },
            { Data.LevelId.L9_City, 0 },
            { Data.LevelId.L10_CrashTestIndustries, 0 },
            { Data.LevelId.L12_MoriosMind, 0 },
            { Data.LevelId.L13_StarmanCastle, 0 },
            { Data.LevelId.L14_ToslaHQ, 0 },
            { Data.LevelId.L15_Moon, 0 },
            { Data.LevelId.L16_Rocket, 0 },
            { Data.LevelId.L17_TimeAttack01, 0 },
            { Data.LevelId.L18_TimeAttack02, 0 },
            { Data.LevelId.L19_TimeAttack03, 0 },
            { Data.LevelId.L20_PsychoTaxi, 0 },
        };
        public static bool CanPacManBoost => BoostLevel >= 1;
        public static bool PacManBoostItem = false;
        public static int JumpLevel => Plugin.CheatsEnabled ? GlobalJumpItems : Plugin.SlotData.ShuffleFlipOWill switch
        {
            YTGVSlotData.MoveRandoType.Disabled => 2,
            YTGVSlotData.MoveRandoType.PerLevel => Plugin.IsInDebugScene ? 2 : PerLevelJumpItems[GameplayMaster.instance?.levelId ?? Data.LevelId.Hub],
            _ => Plugin.IsInDebugScene ? 2 : GlobalJumpItems
        };
        public static int GlobalJumpItems = 0;
        public static Dictionary<Data.LevelId, int> PerLevelJumpItems = new()
        {
            { Data.LevelId.Hub, 0 },
            { Data.LevelId.L1_Bombeach, 0 },
            { Data.LevelId.L2_PizzaTime, 0 },
            { Data.LevelId.L3_MoriosHome, 0 },
            { Data.LevelId.L4_ArcadePanik, 0 },
            { Data.LevelId.L5_ToslaOffices, 0 },
            { Data.LevelId.L6_Gym, 0 },
            { Data.LevelId.L7_PoopWorld, 0 },
            { Data.LevelId.L8_Sewers, 0 },
            { Data.LevelId.L9_City, 0 },
            { Data.LevelId.L10_CrashTestIndustries, 0 },
            { Data.LevelId.L12_MoriosMind, 0 },
            { Data.LevelId.L13_StarmanCastle, 0 },
            { Data.LevelId.L14_ToslaHQ, 0 },
            { Data.LevelId.L15_Moon, 0 },
            { Data.LevelId.L16_Rocket, 0 },
            { Data.LevelId.L17_TimeAttack01, 0 },
            { Data.LevelId.L18_TimeAttack02, 0 },
            { Data.LevelId.L19_TimeAttack03, 0 },
            { Data.LevelId.L20_PsychoTaxi, 0 },
        };
        public static bool CanPacManJump => Plugin.SlotData.CanPacManJump && JumpLevel >= 1;
        public static bool SpinAttackEnabled => !Plugin.SlotData.ShuffleSpinAttack || SpinAttackLevel > 0;
        public static int SpinAttackLevel = 0;
        public static bool GlideEnabled => !Plugin.SlotData.ShuffleGlide || GlideEnabledItem;
        public static bool GlideEnabledItem = false;
        public static bool PizzaWheelsItem = false;
        public static bool PizzaWheelsInitialized = false;

        public static bool PizzaWheelProtection
        {
            get
            {
                if (!Master.cheat_PizzaWheels)
                    return false;

                switch (Plugin.SlotData.PizzaWheels)
                {
                    case YTGVSlotData.PizzaWheelsMode.Useful:
                        return APCollectableManager.GoldenSpringReceived;
                    case YTGVSlotData.PizzaWheelsMode.Progression:
                        return true;
                    case YTGVSlotData.PizzaWheelsMode.Disabled:
                    case YTGVSlotData.PizzaWheelsMode.Filler:
                    default:
                        return false;
                }
            }
        }
        public APPlayerManager()
        {
            // PlayerScript hooks
            On.PlayerScript.Update += PlayerScript_Update_AP;
            On.PlayerScript.FlipOWill_Do += FlipOWill_AP;
            On.PlayerScript.IsFlipOWilling += IsFlipOWillingAP;
            On.PlayerScript.IsFlipOWillingExtraLong += FlipOWillExtraLong_AP;
            On.PlayerScript.FlipOWillAbort += FlipOWillAbort_AP;
            On.PlayerScript.BackFlip += FlipOWillBackFlip_AP;
            On.PlayerScript.PizzaWheelsInit += PlayerScript_PizzaWheelsInit;
            On.PlayerScript.TaxiTextureGlassGet += PlayerScript_TaxiTextureGlassGet;
            On.PlayerScript.TaxiTextureInvincibleGet += PlayerScript_TaxiTextureInvincibleGet;
            On.PlayerScript.PlayerHatsRenderingUpdate += PlayerScript_PlayerHatsRenderingUpdate;
            On.PlayerScript.CurrentTaxiWheelsGet += PlayerScript_CurrentTaxiWheelsGet;
            On.PlayerScript.InstantCameraSet += PlayerScript_InstantCameraSet;

            On.PlayerDamager.CollideWithPlayer += PlayerDamager_CollideWithPlayer;

            //On.GameplayMaster.QuickDeathIsEnabled += GameplayMaster_QuickDeathIsEnabled;
            On.GameplayMaster.Die += GameplayMaster_Die;

            On.FlipAreaOfEffect.OnTriggerEnter += FlipAreaOfEffect_OnTriggerEnter;

            On.QuestionBlockScript.OnTriggerEnter += QuestionBlockScript_OnTriggerEnter;

            // Don't reset pizza wheels!
            On.Master.CheatsOthers_Reset += _ => { };
        }

        // Start camera behind player in debug level
        private void PlayerScript_InstantCameraSet(On.PlayerScript.orig_InstantCameraSet orig, PlayerScript self, float angleOffset)
        {
            orig(self, Plugin.IsInDebugScene ? 0 : angleOffset);
        }

        private bool GameplayMaster_QuickDeathIsEnabled(On.GameplayMaster.orig_QuickDeathIsEnabled orig)
        {
            return Plugin.IsInDebugScene || orig();
        }

        private void FlipAreaOfEffect_OnTriggerEnter(On.FlipAreaOfEffect.orig_OnTriggerEnter orig, FlipAreaOfEffect self, Collider other)
        {
            if (other.gameObject.layer != 12)
                return;
            if (SpinAttackLevel >= 2 && other.CompareTag("Car") && other.gameObject != PlayerScript.instance.gameObject &&
                other.gameObject.GetComponent<BombCarScript>() == null)
            {
                var componentCommon = other.GetComponent<CarCommonScript>();
                if (componentCommon != null && componentCommon.myRb != null)
                {
                    componentCommon.TakeDamage(1);
                }

                var componentEnemy = other.GetComponent<EnemyCarScript>();
                if (componentEnemy != null)
                {
                    componentEnemy.TakeDamage(1);
                }
            }

            orig(self, other);
            if (SpinAttackLevel < 2)
                return;
            var detail = other.gameObject.GetComponent<DetailScript>();
            if (detail && detail.myBowlingBundle)
            {
                detail.myBowlingBundle.touchedByPlayer = false;
            }
        }

        private void QuestionBlockScript_OnTriggerEnter(On.QuestionBlockScript.orig_OnTriggerEnter orig, QuestionBlockScript self, Collider other)
        {
            orig(self, other);
            if ((!self.isFlippable || GameplayMaster.instance.levelId == Data.LevelId.L4_ArcadePanik) && SpinAttackLevel >= 2)
            {
                var allowedVerticalOffset = 4.5;
                if (GameplayMaster.instance.levelId == Data.LevelId.L4_ArcadePanik && self.transform.position.x > 480)
                {
                    allowedVerticalOffset = 5.5;
                }
                if (other.CompareTag("SpinArea") && other.transform.position.y < self.transform.position.y + allowedVerticalOffset && other.transform.position.y > self.transform.position.y - 2.0)
                {
                    self.Activate();
                }
                else
                {
                    if (!(other.gameObject == PlayerScript.instance.gameObject) ||
                        !PlayerScript.instance.IsFlipOWillingExtraLong() ||
                        PlayerScript.instance.transform.position.y >= self.transform.position.y + 4.5 ||
                        PlayerScript.instance.transform.position.y <= self.transform.position.y - 1.5)
                        return;
                    self.Activate();
                    PlayerScript.instance.QuestionBlockStopAndGo();
                }
            }
        }

        public Material CheeseWheels;

        private Material PlayerScript_CurrentTaxiWheelsGet(On.PlayerScript.orig_CurrentTaxiWheelsGet orig, PlayerScript self)
        {
            if (CheeseWheels == null)
            {
                CheeseWheels = new Material(self.matTaxiWheelsBase)
                {
                    mainTexture = self.taxiWheelTurboTexture
                };
            }

            if (PizzaWheelProtection && Data.HatGetCurrentKind() != Data.Hat.Hat50_ArcadePanik)
            {
                return CheeseWheels;
            }

            return orig(self);
        }

        private void PlayerScript_PlayerHatsRenderingUpdate(On.PlayerScript.orig_PlayerHatsRenderingUpdate orig)
        {
            orig();
            PlayerScript.instance.taxiMeshRend.sharedMaterial.mainTexture = PlayerScript.instance.TaxiTextureGlassGet()[0];
        }

        private Texture[] PlayerScript_TaxiTextureInvincibleGet(On.PlayerScript.orig_TaxiTextureInvincibleGet orig, PlayerScript self)
        {
            if (CurrentTaxiSkin >= 10 && !IsCurrentHatSkin())
            {
                return (CurrentTaxiSkin / 10) switch
                {
                    0 or 9 or 100 => self.taxiInvincibleAnimationTextures,
                    1 => self.taxiInvincibleAnimationBonesTextures,
                    2 => self.taxiInvincibleAnimationGoldenTextures,
                    3 => self.taxiPrototypeSkinInvincibleAnimationTextures,
                    6  => [TaxiSkins.GrannysTexture, TaxiSkins.GrannysCorruptedTexture, TaxiSkins.StarsAndStripesTexture],
                    8 => [TaxiSkins.PoliceCarTexture, TaxiSkins.PoliceCarCorruptedTexture],
                    _ => TaxiSkins.RegularCars
                };
            }
            return orig(self);
        }

        private static bool _waitToRefreshSkin = false;
        private Texture[] PlayerScript_TaxiTextureGlassGet(On.PlayerScript.orig_TaxiTextureGlassGet orig, PlayerScript self)
        {
            if (Plugin.SlotData.TaxiSkin > 1000 ||
                Plugin.SlotData.GlitchedTaxiSkin == YTGVSlotData.GlitchedTaxiSkinType.RandomPerFlip)
            {
                if (!_waitToRefreshSkin && Sound.IsPlaying("SoundPlayerFlipOWillReady"))
                {
                    if (Plugin.SlotData.TaxiSkin > 1000)
                        TaxiSkins.LoadRandomTaxiSkin();
                    if (Plugin.SlotData.GlitchedTaxiSkin == YTGVSlotData.GlitchedTaxiSkinType.RandomPerFlip)
                    {
                        Plugin.SlotData.GlitchedTaxiCustomColor = null;
                        TaxiSkins.UpdateGlitchyTaxiMaterial(self);
                    }
                    _waitToRefreshSkin = true;
                }
                else if (_waitToRefreshSkin && !Sound.IsPlaying("SoundPlayerFlipOWillReady"))
                {
                    _waitToRefreshSkin = false;
                }
            }
            if (CurrentTaxiSkin > 0 && !IsCurrentHatSkin())
            {
                var textures = CurrentTaxiSkin switch
                {
                    10 => self.taxiGlassAnimationBonesTextures,
                    20 => self.taxiGlassAnimationGoldenTextures,
                    30 => self.taxiPrototypeSkinGlassAnimationTextures,
                    50 => [TaxiSkins.AngryTaxiTexture],
                    60 => [TaxiSkins.GrannysTexture],
                    61 => [TaxiSkins.GrannysCorruptedTexture],
                    62 => [TaxiSkins.StarsAndStripesTexture],
                    70 => [TaxiSkins.PinkFlamesTexture],
                    71 => [TaxiSkins.PinkFlamesCorruptedTexture],
                    72 => [TaxiSkins.PinkFlamesAlternateTexture],
                    80 => [TaxiSkins.PoliceCarTexture],
                    81 => [TaxiSkins.PoliceCarCorruptedTexture],
                    90 => [TaxiSkins.CityTaxiTexture],
                    100 => [TaxiSkins.DestroyedTaxiTexture],
                    1000 when TaxiSkins.CustomTaxiTexture => [TaxiSkins.CustomTaxiTexture],
                    _ => []
                };
                if (textures.Length > 0)
                {
                    return textures;
                }

                // 50+ are bonus skins that may or may not exist. Return base taxi in this case
                if (CurrentTaxiSkin >= 50)
                {
                    return self.taxiGlassAnimationBonesTextures;
                }

                textures = (CurrentTaxiSkin / 10) switch
                {
                    1 => self.taxiInvincibleAnimationBonesTextures,
                    2 => self.taxiInvincibleAnimationGoldenTextures,
                    3 => self.taxiPrototypeSkinInvincibleAnimationTextures,
                    4 => TaxiSkins.RegularCars,
                    _ => self.taxiInvincibleAnimationTextures
                };

                return [textures[CurrentTaxiSkin % 10]];
            }
            return orig(self);
        }

        private void PlayerScript_PizzaWheelsInit(On.PlayerScript.orig_PizzaWheelsInit orig, PlayerScript self)
        {
            orig(self);
            PlayerScript.PlayerHatsRenderingUpdate();
            PizzaWheelsInitialized = PizzaWheelsItem;
        }

        private void GameplayMaster_Die(On.GameplayMaster.orig_Die orig, GameplayMaster self)
        {
            // Run checks first
            if (self.gameOver || TransictionScript.instance != null ||
                (self.timeAttackLevel && !self.timeAttackRunning) || CutsceneHolderScript.instance != null)
            {
                return;
            }

            if (Plugin.SlotData.DeathLink && !Plugin.DeathLinkInProgress)
            {
                if (++DeathLinkHandler.DeathLinkCount >= Plugin.SlotData.DeathLinkAmnesty)
                {
                    APHUDManager.DeathLinkMessage = "<size=6>TIME OUT</size>\n<size=2>Sending DeathLink!</size>";
                }
                else
                {
                    APHUDManager.DeathLinkMessage = $"<size=6>TIME OUT</size>\n<size=2>Amnesty ({DeathLinkHandler.DeathLinkCount}/{Plugin.SlotData.DeathLinkAmnesty})</size>";
                }
            }

            orig(self);

            if (Plugin.SlotData.DeathLink)
            {
                if (!Plugin.DeathLinkInProgress)
                {
                    ArchipelagoClient.DeathLinkHandler?.SendDeathLink();
                }

                Plugin.DeathLinkInProgress = false;
                APTrapController.QueuedDeathLink = null;
            }
        }

        private void PlayerDamager_CollideWithPlayer(On.PlayerDamager.orig_CollideWithPlayer orig, PlayerDamager self, PlayerScript scr)
        {
            if (self.instantKill && self.canDamagePlayer && PizzaWheelProtection &&
                self.gameObject.name.Equals("Hurting Collision"))
            {
                return;
            }

            orig(self, scr);
        }

        /// <summary>
        /// Removes the rat knockback interaction when the spin attack is disabled
        /// </summary>
        private bool IsFlipOWillingAP(On.PlayerScript.orig_IsFlipOWilling orig, PlayerScript self)
        {
            var callingMethod = new System.Diagnostics.StackTrace().GetFrame(2).GetMethod().Name;
            if (callingMethod.Equals("_RatPlayerScript::StateBehaviour_FollowPlayer"))
            {
                return SpinAttackEnabled && orig(self);
            }
            return orig(self);
        }

        private void PlayerScript_Update_AP(On.PlayerScript.orig_Update orig, PlayerScript self)
        {
            if (HudMasterScript.introPausePlayer)
            {
                self.myRb.isKinematic = true;
            }
            else
            {
                self.myRb.isKinematic = StunTrap.Instance;
            }

            if (self.UsingPacmanInputs())
            {
                if (!CanPacManBoost && self.flipOWill_FlipTimer > 0 && self.flipOWill_FlipTimer - (double)Tick.Time <= 0.0)
                {
                    self.flipOWill_FlipTimer -= Tick.Time * 10; // Prevents regular boost from working
                    self.flipOWill_CooldownTimer = self.OnGround ? 0.2f : self.flipOWill_CooldownTimerRESET;
                    self.flipOWill_CooldownTimerLastResetValue = self.flipOWill_CooldownTimer;
                }
            }
            else
            {
                if (BoostLevel < 1 && self.flipOWill_FlipTimer > 0 && self.flipOWill_FlipTimer - (double)Tick.Time <= 0.0)
                {
                    self.flipOWill_FlipTimer -= Tick.Time * 10; // Prevents regular boost from working
                    self.flipOWill_CooldownTimer = self.OnGround ? 0.2f : self.flipOWill_CooldownTimerRESET;
                    self.flipOWill_CooldownTimerLastResetValue = self.flipOWill_CooldownTimer;
                }
                if (BoostLevel < 2)
                {
                    self.flipOWillExtraBoostRuined = true; // Prevent superboost from working
                }
            }
            if (!GlideEnabled)
            {
                self.glidingKeepTimer = float.MaxValue; // Prevent glide from working
            }

            orig(self);
            if (Plugin.SlotData.CanPacManJump && self.UsingPacmanInputs())
            {
                var _shouldFreezeCar = DialogueScript.instance || PersonParent.chargingClient ||
                                       (bool)(UnityEngine.Object)PersonParent.droppedPerson ||
                                       (MorioDreamMachineScript.instance &&
                                        MorioDreamMachineScript.instance.animationRunning) ||
                                       self.qBlockStopGoFreezingCar || self.ShouldHyperFreeze;
                if (self.CanPerformInputs(_shouldFreezeCar))
                {
                    if ((Controls.GameActio0Press(0) || PlayerScript.modFlipOWillJustPressed) &&
                        Data.flipOWillUnlockState[Data.gameDataIndex])
                    {
                        if (self.justJumpedTimer <= 0.0)
                        {
                            if ((Controls.GameActio0Press(0) || PlayerScript.modFlipOWillJustPressed) &&
                                self.flipOWill_FlipTimer > -0.20000000298023224 &&
                                self.flipOWill_FlipTimer < 0.5 && !self.flipOWilLDoubleInputPress)
                            {
                                self.FlipOWillAbort();
                                if (Sound.IsPlaying("SoundPlayerFlipNegated"))
                                {
                                    Sound.Stop("SoundPlayerFlipNegated");
                                }
                            }
                        }
                    }
                }
            }

            if (!SpinAttackEnabled)
            {
                DisableFlipOWillSpinAttack(self); // Disables spin effects
            }

            if (BoostLevel < 1) // Disable the homing beacons
            {
                self.targettedFlipPowerup = null;
                self.flipTargetLineRenderer.enabled = false;
            }

            if (PizzaWheelsItem != PizzaWheelsInitialized)
            {
                self.PizzaWheelsInit();
            }

            ArchipelagoClient.DeathLinkHandler?.KillPlayer();
        }

        public static int CurrentTaxiSkin = -1;

        public static bool IsCurrentHatSkin()
        {
            return Data.currentHat[Data.gameDataIndex] switch
            {
                33 or 34 or 49 or 50 => true,
                _ => false
            };
        }

        private void FlipOWillBackFlip_AP(On.PlayerScript.orig_BackFlip orig, PlayerScript self)
        {
            if(JumpLevel > 1)
            {
                orig(self);
            }
            //else if (AP_JumpLevel == 1)
            //{
            //    self.FlipOWillAbort(); // This oddly results in a lower jump than jumping normally. Doesn't really matter, but prob better to just disable
            //}
            else
            {
                FlipOWillJumplessAbort(self);
            }
        }

        private float FlipOWillAbort_AP(On.PlayerScript.orig_FlipOWillAbort orig, PlayerScript self)
        {
            var canJump = self.UsingPacmanInputs() ? CanPacManJump : JumpLevel > 0;

            if (canJump || self.propellerUsesLeft > 0)
            {
                return orig(self);
            }

            FlipOWillJumplessAbort(self);

            return 0;
        }

        public void FlipOWillJumplessAbort(PlayerScript self)
        {
            // QOL: Allow you to abort a Flip O' Will without jumping
            self.freezeBooked = false;
            self.jumpMidairTimer = -1f;
            self.flipOWill_FlipTimer = -1f;
            self.flipOWill_FlipExtraTimer = -1f;
            self.flipOWill_AbortedRecently = 0.75f;
            self.justJumpedTimer = 0.25f;
            self.flipOWill_CooldownTimer = self.OnGround ? 0.2f : self.flipOWill_CooldownTimerRESET;
            self.flipOWill_CooldownTimerLastResetValue = self.flipOWill_CooldownTimer;
        }

        public void FlipOWill_AP(On.PlayerScript.orig_FlipOWill_Do orig, PlayerScript self)
        {
            orig(self);
            if (!SpinAttackEnabled)
            {
                DisableFlipOWillSpinAttack(self);
            }
        }

        /// <summary>
        /// Disables the visual spin trail and offensive "SpinArea" object
        /// </summary>
        public void DisableFlipOWillSpinAttack(PlayerScript self)
        {
            self.flipOWillTrailTransform.gameObject.SetActive(false);
            if (FlipAreaOfEffect.instance)
            {
                FlipAreaOfEffect.instance.GetComponentInChildren<FrameAnimator>().FrameIndex = 0;
                Pool.Destroy(FlipAreaOfEffect.instance.gameObject);
                FlipAreaOfEffect.instance = null;
            }
        }

        public static void UpdateSpinAttackTrails()
        {
            if (PlayerScript.instance)
            {
                PlayerScript.instance.flipOWillTrailRenderer.startColor = SpinAttackLevel > 1 ? new Color(1, 0, 0, 1) : new Color(1, 1, 1, 1);
                PlayerScript.instance.flipOWillTrailRenderer.endColor = SpinAttackLevel > 1 ? new Color(1, 1, 0, 1) : new Color(1, 1, 1, 1);
            }
        }

        /// <summary>
        /// Blocks offensive effects of Flip-O-Will boosting unless Boost-1 and Spin Attack have been received.
        /// Blocks non-offensive effects of Flip-O-Will boosting unless Boost-1 has been received.
        /// </summary>
        private bool FlipOWillExtraLong_AP(On.PlayerScript.orig_IsFlipOWillingExtraLong orig, PlayerScript self)
        {
            var callingMethod = new System.Diagnostics.StackTrace().GetFrame(2).GetMethod().Name;
            if (callingMethod.Contains("OnTrigger"))
            {
                return SpinAttackEnabled && BoostLevel > 0 && orig(self);
            }
            return BoostLevel > 0 && orig(self);
        }
    }
}
