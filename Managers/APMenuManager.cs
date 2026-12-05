using System;
using I2.Loc;
using UnityEngine;
using UnityEngine.InputSystem;
using YellowTaxiAP.Archipelago;
using YellowTaxiAP.Behaviours;
using YellowTaxiAP.Helpers;
using Object = UnityEngine.Object;

namespace YellowTaxiAP.Managers
{
    public class APMenuManager
    {
        public APMenuManager()
        {
            // MenuV2Script hooks
            On.MenuV2Script.GotoLabConditionGet += GotoLabConditionGet_AP;
            On.MenuV2Script._PauseMenuDefineVoiceIndexes += MenuV2Script__PauseMenuDefineVoiceIndexes;
            On.MenuV2Script.MenuSelection += MenuV2Script_MenuSelection;
            On.MenuV2Script.Awake += MenuV2Script_Awake;
            On.MenuV2Script.Update += MenuV2Script_Update;
            On.MenuV2Element.Awake += MenuV2Element_Awake;
            On.MenuV2TitleScript.Start += MenuV2TitleScript_Start;
            On.MenuV2WhiteBackground.FixedUpdate += MenuV2WhiteBackground_FixedUpdate;
            On.MenuV2Script.MenuVoicesInit += MenuV2Script_MenuVoicesInit;
            On.MenuV2Script._SelectPauseMenu += MenuV2Script__SelectPauseMenu;
            On.MenuV2Script._BackToPauseMenu += MenuV2Script__BackToPauseMenu;
            On.MenuV2Script.VoicesUpdate += MenuV2Script_VoicesUpdate;
            On.MenuV2CameraController.Start += MenuV2CameraController_Start;
            On.MenuV2CameraController.FixedUpdate += MenuV2CameraController_FixedUpdate;
            On.MenuV2Script.RotateTaxiSprings += MenuV2Script_RotateTaxiSprings;
            On.MenuV2Script.PauseMenuVoicesStringsGet += MenuV2Script_PauseMenuVoicesStringsGet;

            On.MenuV2PhotoModeController.Update += MenuV2PhotoModeController_Update;

            On.LoadingScreenScript.WelcomeSetup += LoadingScreenScript_WelcomeSetup;
            On.LoadingScreenScript.WelcomeInit += LoadingScreenScript_WelcomeInit;
            On.LoadingScreenScript.WelcomeSetupGearsCollectedRecalculate += LoadingScreenScript_WelcomeSetupGearsCollectedRecalculate;
            On.LoadingScreenScript.WelcomeSetupGearsTotalRecalculate += LoadingScreenScript_WelcomeSetupGearsTotalRecalculate;
            On.LoadingScreenScript.Awake += LoadingScreenScript_Awake;
            On.LoadingScreenScript.FixedUpdate += LoadingScreenScript_FixedUpdate;

            On.MapArea.IsCurrentLevelFromIsland += MapArea_IsCurrentLevelFromIsland;
            On.Data.LevelData.GetName += LevelData_GetName;

            On.CameraGame.UpdateRenderTextureToSettingsResolution += CameraGame_UpdateRenderTextureToSettingsResolution;

            On.IntroMasterScript.Awake += IntroMasterScript_Awake;
        }

        private void MenuV2Script_Awake(On.MenuV2Script.orig_Awake orig, MenuV2Script self)
        {
            orig(self);

            if (self.isPauseMenu)
                return;

            // Taxis. There are *so many* of them, what if I made them into an AP logo?
            // There are 17 total taxis in the scene, the first four of which are already present on the unused multiplayer menu
            self.taxiSpringsToRotate[0].parent.parent.position = new Vector3(-477, 10.4f, -155f);
            var topTaxi = self.taxiSpringsToRotate[1].parent.parent.gameObject;
            topTaxi.GetComponent<MeshRenderer>().material.mainTexture = TaxiSkins.RegularCars[4];
            topTaxi.transform.position = new Vector3(-482, 10.4f, -160.0f);
            var bottomTaxi = self.taxiSpringsToRotate[2].parent.parent.gameObject;
            bottomTaxi.GetComponent<MeshRenderer>().material.mainTexture = TaxiSkins.GoldenOrangeTaxiTexture;
            bottomTaxi.transform.position = new Vector3(-488, 10.4f, -145.0f);
            var lowerRightTaxi = self.taxiSpringsToRotate[3].parent.parent.gameObject;
            lowerRightTaxi.transform.position = new Vector3(-492, 10.4f, -150.0f);
            lowerRightTaxi.GetComponent<MeshRenderer>().material.mainTexture = TaxiSkins.PinkSkeletonTaxiTexture;
            var upperRightTaxi = self.taxiSpringsToRotate[6].parent.parent.gameObject;
            upperRightTaxi.GetComponent<BounceScript>().baseScale = new Vector3(2, 2, 2); // Other taxis are small compared to the multiplayer menu ones
            upperRightTaxi.transform.parent = bottomTaxi.transform.parent;
            upperRightTaxi.transform.position = new Vector3(-490, 10.6f, -156.0f);
            upperRightTaxi.GetComponent<MeshRenderer>().material.mainTexture = TaxiSkins.PoliceCarCorruptedTexture;
            var lowerLeftTaxi = self.taxiSpringsToRotate[10].parent.parent.gameObject;
            lowerLeftTaxi.GetComponent<BounceScript>().baseScale = new Vector3(2, 2, 2); // Other taxis are small compared to the multiplayer menu ones
            lowerLeftTaxi.transform.parent = bottomTaxi.transform.parent;
            lowerLeftTaxi.transform.position = new Vector3(-480, 10.6f, -149.0f);
            lowerLeftTaxi.transform.Rotate(0, 0, 20);
            lowerLeftTaxi.GetComponent<MeshRenderer>().material.mainTexture = TaxiSkins.BluePrototypeTaxiTexture;

            // More decorations, the multiplayer menu feels unfinished otherwise
            var moaiHead = GameObject.Find("Mohai Morio");
            moaiHead.transform.parent = bottomTaxi.transform.parent;
            moaiHead.transform.position = new Vector3(-595.2f, -4.3f, -160.3f);
            moaiHead.transform.localScale = new Vector3(3, 4, 3);
            moaiHead.transform.Rotate(40, -90, 0);

            var morio = GameObject.Find("ModelScienziato");
            morio.transform.parent = bottomTaxi.transform.parent;
            morio.transform.position = new Vector3(-449.6f, 5f, -185.5f);
            morio.transform.rotation = Quaternion.identity;
            morio.transform.Rotate(0, -140, 0);
            morio.GetComponent<BounceScript>().baseScale = new Vector3(2, 2, 2);

            var gear = GameObject.Find("Gear");
            gear.transform.parent = bottomTaxi.transform.parent;
            gear.transform.position = new Vector3(-544.22f, 7.9f, -178.5f);
            gear.transform.localScale = new Vector3(1.3f, 1.1f, 1.3f);
            gear.transform.Rotate(0, -90, 0);
        }

        private void MenuV2Script_RotateTaxiSprings(On.MenuV2Script.orig_RotateTaxiSprings orig, MenuV2Script self)
        {
            // Rotate automatically
            self.taxiSpringRotation -= Time.deltaTime * 3;
            if (self.taxiSpringRotation <= 0f)
            {
                self.taxiSpringRotation = 0.25f;
                for (int index = 0; index < self.taxiSpringsToRotate.Length; ++index)
                {
                    self.taxiSpringsToRotate[index].Rotate(new Vector3(1, 0, 0), -15f, Space.Self);
                }
            }
        }

        private void MenuV2CameraController_FixedUpdate(On.MenuV2CameraController.orig_FixedUpdate orig, MenuV2CameraController self)
        {
            // Do nothing. Keep the one camera location
        }

        private void MenuV2CameraController_Start(On.MenuV2CameraController.orig_Start orig, MenuV2CameraController self)
        {
            if (MenuV2Script.instance.isPauseMenu)
            {
                Object.Destroy(self.gameObject);
                return;
            }

            // Utilize the unused multiplayer menu as the menu position. Water doesn't exist in the menu by default, so add it in.
            var water = Object.Instantiate(AssetLoadinator.Water);
            water.SetActive(true);

            var camPoint = self.cameraPoints[21];
            // TODO: Make slight tweaks to the camera position to better fit?
            var pos = camPoint.position;
            CameraGame.instance.SetTarget((Transform)null, pos, (float)((double)camPoint.eulerAngles.y - 90.0 - 180.0), camPoint.eulerAngles.x, 0.0f, 0.0f, 0.0f, 100f);
            CameraGame.instance.transform.position = pos;
            CameraGame.instance.transform.eulerAngles = new Vector3(camPoint.eulerAngles.x, (float)((double)camPoint.eulerAngles.y - 90.0 - 180.0), camPoint.eulerAngles.z);
            CameraGame.instance.SetChagesSpeedMagnitude(100, 100, 100, 100, 100);
        }

        private void LoadingScreenScript_Awake(On.LoadingScreenScript.orig_Awake orig, LoadingScreenScript self)
        {
            self.alpha = 1;
            orig(self);
        }

        private void LoadingScreenScript_FixedUpdate(On.LoadingScreenScript.orig_FixedUpdate orig, LoadingScreenScript self)
        {
            self.textTimer -= Tick.TimeFixed;
            if ((double)self.textTimer <= 0.0)
            {
                self.textTimer = 0.075f;
                if (self.tto < "LOADING...".Length)
                {
                    ++self.tto;
                    self.text.text = "LOADING...".Substring(0, self.tto);
                }
            }
            self.rectAppoggio = self.titleImage.uvRect;
            self.rectAppoggio.x += (float)((double)Tick.TimeFixed * (1280.0 / (double)self.titleImage.rectTransform.rect.width) * 0.75);
            self.titleImage.uvRect = self.rectAppoggio;
            self.scacchiTop.color = self.colorAppoggio;
            self.scacchiBot.color = self.colorAppoggio;
            self.colorAppoggio.a = self.alpha * 0.1f;
            self.titleImage.color = self.colorAppoggio;
        }

        private void MenuV2TitleScript_Start(On.MenuV2TitleScript.orig_Start orig, MenuV2TitleScript self)
        {
            orig(self);
            // Add title theme to asset master. Faster to do it here than AssetLoadinator
            try
            {
                AssetMaster.AddMusic(AssetMaster.GetMusic("SoundtrackMainMenu"));
            }
            catch
            {
                // Do nothing
            }
        }

        private void MenuV2Script_GotoStoryScene(On.MenuV2Script.orig_GotoStoryScene orig, MenuV2Script self, string soundToPlay)
        {
            self.done = true;
            Levels.Index targetSceneIndex = Levels.Index.debug_level;
            if (Master.IsQuickEventModeEnabled())
                targetSceneIndex = Levels.Index.level_MoriosHome;
            TransictionScript.SpawnOut(TransictionScript.Kind.horizontalFadeFromRight, (TransictionScript.OnFadeOut)null, (int)targetSceneIndex);
            Sound.Play_Unpausable(soundToPlay);
        }

        private void IntroMasterScript_Awake(On.IntroMasterScript.orig_Awake orig, IntroMasterScript self)
        {
            orig(self);
        }

        private void MenuV2Script_VoicesUpdate(On.MenuV2Script.orig_VoicesUpdate orig, MenuV2Script self)
        {
            self.menuSubTitles[15] = IsRestarting ? "Restart Level?" : ReturnToHubHeader;
            orig(self);
        }

        private void MenuV2Script__BackToPauseMenu(On.MenuV2Script.orig__BackToPauseMenu orig, MenuV2Script self, int oldMenuIndex, out bool playBackSound)
        {
            if (IsRestarting)
            {
                self._PauseMenuDefineVoiceIndexes(self.PauseMenuKindGet(), out _, out _, out var indexRestart, out _,
                    out _, out _, out _, out _);
                IsRestarting = false;
                self.menuIndex = 13;
                self.voiceIndex = indexRestart;
                playBackSound = true;
            }
            else
            {
                orig(self, oldMenuIndex, out playBackSound);
            }
        }

        public static bool IsRestarting { get; set; }

        private void MenuV2Script__SelectPauseMenu(On.MenuV2Script.orig__SelectPauseMenu orig, MenuV2Script self)
        {
            self._PauseMenuDefineVoiceIndexes(self.PauseMenuKindGet(), out _, out _, out var indexRestart, out _, out _, out _, out _, out _);
            if (self.voiceIndex == indexRestart)
            {
                IsRestarting = true;
                self.menuIndex = 15;
                self.voiceIndex = 0;
                Sound.Play_Unpausable("SoundMenuSelect");
                return;
            }

            orig(self);
        }

        private void MenuV2Script__PauseMenuDefineVoiceIndexes(On.MenuV2Script.orig__PauseMenuDefineVoiceIndexes orig, MenuV2Script self, MenuV2Script.PauseMenuKind pKind, out int indexWishlist, out int indexResume, out int indexRestart, out int indexMinimap, out int indexSettings, out int indexPhotoMode, out int indexBackToHub, out int indexBackToMenu)
        {
            if (Plugin.IsInDebugScene)
            {
                indexWishlist = -1;
                indexResume = -1;
                indexMinimap = 0;
                indexBackToHub = -1;
                indexRestart = 1;
                indexPhotoMode = 2;
                indexSettings = 3;
                indexBackToMenu = -1;
                return;
            }
            else if (pKind is MenuV2Script.PauseMenuKind.level_PsychoTaxi or MenuV2Script.PauseMenuKind.level_TimeAttack or MenuV2Script.PauseMenuKind.level_Normal)
            {
                indexWishlist = -1;
                indexResume = -1;
                indexMinimap = 0;
                indexBackToHub = 1;
                indexRestart = 2;
                indexPhotoMode = 3;
                indexSettings = 4;
                indexBackToMenu = 5;
                return;
            }

            orig(self, pKind, out indexWishlist, out indexResume, out indexRestart, out indexMinimap, out indexSettings,
                out indexPhotoMode, out indexBackToHub, out indexBackToMenu);
        }

        private void CameraGame_UpdateRenderTextureToSettingsResolution(On.CameraGame.orig_UpdateRenderTextureToSettingsResolution orig)
        {
            orig();
            if (PixelateTrap.Instance)
            {
                PixelateTrap.Instance.SetPixelated();
            }
        }

        public static bool MinimapNeedsUpdate { get; private set; }

        public static void FlagMinimapNeedsUpdate()
        {
            if (MenuV2Script.instance && MenuV2Script.instance.isPauseMenu)
            {
                MinimapNeedsUpdate = true;
            }
        }

        private string LevelData_GetName(On.Data.LevelData.orig_GetName orig, Data.LevelData self, bool welcomeSetupRequest)
        {
            // Rocket is normally hardcoded to return Granny's. Fix
            if (Data.IsLevelIdHub((Data.LevelId)self.levelId) && welcomeSetupRequest &&
                GameplayMaster.instance?.levelId == Data.LevelId.L16_Rocket)
            {
                return !CurrentAreaFromIsland
                    ? LocalizationManager.GetTermTranslation("LEVEL_NAME_GRANNY_ISLAND_LAB")
                    : LocalizationManager.GetTermTranslation(self.levelName);
            }
            return orig(self, welcomeSetupRequest);
        }

        public static bool CurrentAreaFromIsland;
        private bool MapArea_IsCurrentLevelFromIsland(On.MapArea.orig_IsCurrentLevelFromIsland orig)
        {
            return Data.IsLevelIdHub(GameplayMaster.instance.levelId) ? orig() : CurrentAreaFromIsland;
        }

        private float _tickDelay = 0.0f;
        /// <summary>
        /// Reimplementation ignoring physics raycast and max distance from player
        /// </summary>
        private void MenuV2PhotoModeController_Update(On.MenuV2PhotoModeController.orig_Update orig, MenuV2PhotoModeController self)
        {
            if (Controls.MenuBackPress(0))
            {
                MenuV2Script.instance.gameObject.SetActive(true);
                Sound.Play_Unpausable("SoundMenuBack");
                Object.Destroy(self.gameObject);
            }
            else
            {
                var zero = Vector2.zero;
                var axisX = Controls.players[0].GetAxis("MenuAxisX");
                var axisY = Controls.players[0].GetAxis("MenuAxisY");
                var keyboardSpeed = Controls.IsKeyHold(Key.LeftShift) || Controls.IsKeyHold(Key.RightShift) ? 2 : 1;
                if (Math.Abs(axisX) > 0.05)
                {
                    zero.x += axisX * 2;
                }
                else
                {
                    if (Controls.MenuLeftHold(0))
                        zero.x -= keyboardSpeed;
                    if (Controls.MenuRightHold(0))
                        zero.x += keyboardSpeed;
                }
                if (Math.Abs(axisY) > 0.05)
                {
                    zero.y += axisY * 2;
                }
                else
                {
                    if (Controls.MenuUpHold(0))
                        zero.y += keyboardSpeed;
                    if (Controls.MenuDownHold(0))
                        zero.y -= keyboardSpeed;
                }
                var num1 = 0.0f;
                if (Controls.MenuCameraUp(0))
                    ++num1;
                if (Controls.MenuCameraDown(0))
                    --num1;
                var vector2 = Controls.GameCameraAxis(0);
                if (zero != Vector2.zero || vector2 != Vector2.zero || num1 != 0.0)
                {
                    self.cameraDesiredPosition += (CameraGame.instance.transform.right * zero.x + CameraGame.instance.transform.forward * zero.y + CameraGame.instance.transform.up * num1) * self.cameraMovementSpeed * Tick.Time;
                    self.cameraDesiredEulers += new Vector3(-vector2.y, vector2.x, 0.0f) * self.cameraRotationSpeed * Tick.Time;
                    self.cameraDesiredEulers.x = Mathf.Clamp(self.cameraDesiredEulers.x, -89f, 89f);
                    if (self.cameraDesiredEulers.y < -180.0)
                        self.cameraDesiredEulers.y += 360f;
                    if (self.cameraDesiredEulers.y > 180.0)
                        self.cameraDesiredEulers.y -= 360f;
                }
                CameraGame.instance.SetTarget(null, self.cameraDesiredPosition, self.cameraDesiredEulers.y, self.cameraDesiredEulers.x, 0.0f, 0.0f, 0.0f, 75f);
                CameraGame.instance.SetChagesSpeedMagnitude(0.75f, 0.75f, 0.75f, 1f, 0.1f);
                if (zero != Vector2.zero && !Sound.IsPlaying("SoundMenuPanTick") && _tickDelay <= 0.0f)
                {
                    Sound.Play_Unpausable("SoundMenuPanTick");
                    _tickDelay = 0.3f;
                }
                _tickDelay -= Tick.Time * Math.Max(Math.Max(Math.Abs(zero.x), Math.Abs(zero.y)), zero.magnitude);
                self.textAlpha -= Tick.Time;
                self.textAlpha = Mathf.Max(self.textAlpha, 0.0f);
                if (zero != Vector2.zero)
                    self.textAlpha = 2f;
                self.textTitle.alpha = self.textAlpha;
            }
        }

        private string[] MenuV2Script_PauseMenuVoicesStringsGet(On.MenuV2Script.orig_PauseMenuVoicesStringsGet orig, MenuV2Script self)
        {
            var kind = self.PauseMenuKindGet();
            var returnToHub = "";
            if (Plugin.IsInDebugScene)
            {
                return
                [
                    "<sprite name=\"Locked\"> Find the Gear to Escape!",
                    LocalizationManager.GetTermTranslation("PAUSE_MENU_RESTART"),
                    LocalizationManager.GetTermTranslation("PAUSE_MENU_PHOTO_MODE"),
                    LocalizationManager.GetTermTranslation("PAUSE_MENU_SETTINGS"),
                    //LocalizationManager.GetTermTranslation("PAUSE_MENU_BACK_TO_MAIN_MENU")
                ];
            }
            if (kind is MenuV2Script.PauseMenuKind.level_TimeAttack or MenuV2Script.PauseMenuKind.level_PsychoTaxi
                     or MenuV2Script.PauseMenuKind.level_Normal)
            {
                return
                [
                    LocalizationManager.GetTermTranslation("MENU_VOICE_WORLD_MAP") + (APMinimapManager.MinimapUnlocked
                        ? string.Empty
                        : "<sprite name=\"Locked\">"),
                    self.GotoLabConditionGet()
                        ? LocalizationManager.GetTermTranslation("PAUSE_MENU_BACK_TO_LAB")
                        : LocalizationManager.GetTermTranslation("PAUSE_MENU_BACK_TO_GRANNYS_ISLAND"),
                    LocalizationManager.GetTermTranslation("PAUSE_MENU_RESTART"),
                    LocalizationManager.GetTermTranslation("PAUSE_MENU_PHOTO_MODE"),
                    LocalizationManager.GetTermTranslation("PAUSE_MENU_SETTINGS"),
                    LocalizationManager.GetTermTranslation("PAUSE_MENU_BACK_TO_MAIN_MENU")
                ];
            }
            if (kind is MenuV2Script.PauseMenuKind.islandHub_Normal or MenuV2Script.PauseMenuKind.labHub_Normal)
            {
                return
                [
                    LocalizationManager.GetTermTranslation("MENU_VOICE_WORLD_MAP") + (APMinimapManager.MinimapUnlocked
                        ? string.Empty
                        : "<sprite name=\"Locked\">"),
                    Plugin.SlotData.StartInLab
                        ? LocalizationManager.GetTermTranslation("PAUSE_MENU_BACK_TO_LAB")
                        : LocalizationManager.GetTermTranslation("PAUSE_MENU_BACK_TO_GRANNYS_ISLAND"),
                    LocalizationManager.GetTermTranslation("PAUSE_MENU_PHOTO_MODE"),
                    LocalizationManager.GetTermTranslation("PAUSE_MENU_SETTINGS"),
                    LocalizationManager.GetTermTranslation("PAUSE_MENU_BACK_TO_MAIN_MENU")
                ];
            }

            return orig(self);
        }

        public static string ReturnToHubHeader { get; set; }
        private void MenuV2Script_MenuVoicesInit(On.MenuV2Script.orig_MenuVoicesInit orig, MenuV2Script self)
        {
            orig(self);
            if (self.isPauseMenu)
            {
                if ((GameplayMaster.instance && Data.IsLevelIdHub(GameplayMaster.instance.levelId)))
                {
                    self.menuSubTitles[15] = LocalizationManager.GetTermTranslation(Plugin.SlotData.StartInLab ? "MENU_SUB_TITLE_HEAD_TO_LAB" : "MENU_SUB_TITLE_HEAD_TO_GRANNYS_ISLAND");
                }

                if (Plugin.IsInDebugScene)
                {
                    self.menuSubTitles[13] = "DEBUG";
                }
            }

            ReturnToHubHeader = self.menuSubTitles[15];
        }

        public static Data.LevelId WelcomeScreenLevel;
        private void LoadingScreenScript_WelcomeSetup(On.LoadingScreenScript.orig_WelcomeSetup orig, Data.LevelId targetLevelId, string levelName, int gearsCollected, int maxGearsInsideLevel, bool enableCameraLevelIntro)
        {
            WelcomeScreenLevel = targetLevelId;
            orig(targetLevelId, levelName, gearsCollected, maxGearsInsideLevel, enableCameraLevelIntro);
        }

        /// <summary>
        /// Loading screen shows number of gears in level. This functionality is massively broken in rando, so disable.
        /// </summary>
        private void LoadingScreenScript_WelcomeInit(On.LoadingScreenScript.orig_WelcomeInit orig, LoadingScreenScript self)
        {
            orig(self);
            self.welcomeGearImage.enabled = false;
            if (Plugin.SlotData.ShuffleFlipOWill == YTGVSlotData.MoveRandoType.PerLevel)
            {
                Plugin.Log($"Setting boost/jump text based on {WelcomeScreenLevel}");
                self.welcomeGearsTextAnimator.gameObject.transform.position += new Vector3(-10, -5, 0);
                var text = $"Boosts: {APPlayerManager.PerLevelBoostItems[WelcomeScreenLevel]}";
                if (WelcomeScreenLevel != Data.LevelId.L10_CrashTestIndustries || Plugin.SlotData.CanPacManJump)
                {
                    text += $"\nJumps: {APPlayerManager.PerLevelJumpItems[WelcomeScreenLevel]}";
                }
                self.welcomeGearsTextAnimator.SetText(text, false);
            }
            else
            {
                self.welcomeGearsTextAnimator.SetText(string.Empty, true);
            }
            self.colorAppoggio.a = self.alpha;
            self.text.color = self.colorAppoggio;
            self.carFrameAnimator.myImageRenderer.color = new Color(self.carFrameAnimator.myImageRenderer.color.r, self.carFrameAnimator.myImageRenderer.color.g, self.carFrameAnimator.myImageRenderer.color.b, self.alpha);
            self.welcomeNameTextAnimator.tmproText.alpha = self.alpha;
            self.welcomeGearsTextAnimator.tmproText.alpha = self.alpha;
            self.welcomeGearImage.color = self.colorAppoggio;
            Level.endDelayAppoggio = 0;
        }

        private int LoadingScreenScript_WelcomeSetupGearsCollectedRecalculate(On.LoadingScreenScript.orig_WelcomeSetupGearsCollectedRecalculate orig, Data.LevelId targetLevelId, int gearsCollected)
        {
            return 0;
        }

        private int LoadingScreenScript_WelcomeSetupGearsTotalRecalculate(On.LoadingScreenScript.orig_WelcomeSetupGearsTotalRecalculate orig, Data.LevelId targetLevelId, int gearsTotal)
        {
            return 0;
        }

        private MenuV2Element startText;
        private void MenuV2Element_Awake(On.MenuV2Element.orig_Awake orig, MenuV2Element self)
        {
            orig(self);
            if (self.name == "StartText")
            {
                startText = self;
            }
        }

        private void MenuV2Script_Update(On.MenuV2Script.orig_Update orig, MenuV2Script self)
        {
            orig(self);
            if (!self.isPauseMenu)
            {
                UpdateMainMenuText();
            }
            else if (MinimapNeedsUpdate)
            {
                var minimaps = Object.FindObjectsByType<MinimapUiNodeScript>(FindObjectsInactive.Include,
                    FindObjectsSortMode.None);
                foreach (var minimap in minimaps)
                {
                    minimap.OnEnable();
                }
                MinimapNeedsUpdate = false;
            }
        }

        private void UpdateMainMenuText()
        {
            if (MenuV2Script.instance.isPauseMenu || !startText) return;
            if (Plugin.SlotData.FailedValidation)
                startText.textAnimator.SetText($"Unsupported APWorld v{Plugin.SlotData.APWorldVersionString}", false);
            else if (Plugin.ArchipelagoClient.AttemptingConnection)
                startText.textAnimator.SetText("Connecting...", false);
            else if (!ArchipelagoClient.Authenticated)
                startText.textAnimator.SetText(
                    ArchipelagoRenderer.AttemptedConnectionOnce ? "Check connection details" : "Connect to Archipelago",
                    false);
            else
                startText.textAnimator.SetText("Start", false);
        }

        /// <summary>
        /// Reimplementation. Show white screen and low pass filter the music when AP Client isn't authenticated.
        /// Update "Start" text as needed.
        /// </summary>
        private void MenuV2WhiteBackground_FixedUpdate(On.MenuV2WhiteBackground.orig_FixedUpdate orig, MenuV2WhiteBackground self)
        {
            self.passedTime += Tick.TimeFixed;
            if (Sound.IsPlaying("SoundDeleteFileSiren"))
                Sound.Stop("SoundDeleteFileSiren");
            if (!MenuV2Script.IsSelectionDelayedStill())
                self.targetAlpha = ArchipelagoClient.Authenticated ? 0.0f : 1f;
            self.myImage.color = new Color(1f, 1f, 1f, self.myImage.color.a + (float)((self.targetAlpha - (double)self.myImage.color.a) * 0.10000000149011612));
            if (Level.currentScene == 2)
            {
                var a = self.targetAlpha >= 1.0 ? 0.05f : 1f;
                if (!MenuV2Script.instance.isPauseMenu)
                {
                    if (Music.lowPassFilterLevel > (double) a)
                    {
                        Music.SetLowpassFilter(Mathf.Max(a, Music.lowPassFilterLevel - Tick.TimeFixed * 2f));
                    }

                    if (Music.lowPassFilterLevel < (double) a)
                    {
                        Music.SetLowpassFilter(Mathf.Min(a, Music.lowPassFilterLevel + Tick.TimeFixed * 2f));
                    }
                }
            }
            Music.SetVolumeFade(1f, 2f);
        }

        private void MenuV2Script_MenuSelection(On.MenuV2Script.orig_MenuSelection orig, MenuV2Script self)
        {
            if (!self.isPauseMenu)
            {
                if (!ArchipelagoClient.Authenticated || Plugin.SlotData.FailedValidation)
                {
                    Sound.Play_Unpausable("SoundMenuError");
                    if (!ArchipelagoRenderer.AutomaticGamepadInput && !Plugin.SlotData.FailedValidation)
                    {
                        if (!Plugin.EnableSteamKeyboard && ArchipelagoRenderer.AttemptedConnectionOnce)
                        {
                            return;
                        }
                        ArchipelagoRenderer.GamepadInputStep = Plugin.EnableSteamKeyboard ? -1 : 3;
                        ArchipelagoRenderer.AutomaticGamepadInput = true;
                    }
                    return;
                }

                if (self.menuIndex == 0) // Start game immediately
                {
                    // Override behavior to return to starting position in all cases
                    Data.lastHubPortalVisited[Data.gameDataIndex] = -1;
                    if (Plugin.SlotData.StartInLab)
                    {
                        APPortalManager.QueuedSubwarp = WarpInfo.LabStart;
                    }
                    self.GotoStoryScene();
                }
                else
                {
                    return;
                }
            }
            else if (self.menuIndex == 15 && self.voiceIndex == 0)
            {
                if (IsRestarting)
                {
                    IsRestarting = false;
                    CheckpointScript.CheckpointDataReset();
                    GameplayMaster.SelfRespawnClear();
                    APPortalManager.QueuedSubwarp = APPortalManager.PreviousQueuedSubwarp;
                    BossBombCarScript.alreadyDefeatedInThisLevel = PersonPizzaKing.hasRewardedPlayer = false;
                    TransictionScript.SpawnOut(TransictionScript.Kind.horizontalFadeFromRight, null, Level.currentScene);
                    Sound.Play_Unpausable("SoundMenuSelect");
                    self.done = true;
                }
                else if (Data.IsLevelIdHub(GameplayMaster.instance.levelId))
                {
                    self.done = true;
                    ReturnToHubSpawn();
                    return;
                }
            }

            orig(self);
        }

        public static void ReturnToHubSpawn()
        {
            // Override behavior to return to starting position in all cases
            Data.lastHubPortalVisited[Data.gameDataIndex] = -1;

            TransictionScript.SpawnOut(TransictionScript.Kind.horizontalFadeFromRight, null, (int)Levels.GetHubIndex());
            var hubLevelId = Data.GetHubLevelId();
            LoadingScreenScript.WelcomeSetup(hubLevelId, Plugin.SlotData.StartInLab ? LocalizationManager.GetTermTranslation("LEVEL_NAME_GRANNY_ISLAND_LAB") : LocalizationManager.GetTermTranslation("Hub")
                , 0, 0, false);
            CheckpointScript.CheckpointDataReset();
            GameplayMaster.SelfRespawnClear();
            if (Plugin.SlotData.StartInLab)
            {
                APPortalManager.QueuedSubwarp = WarpInfo.LabStart;
            }
        }

        /// <summary>
        /// Enable Go To Lab option when in the Lab
        /// </summary>
        private bool GotoLabConditionGet_AP(On.MenuV2Script.orig_GotoLabConditionGet orig, MenuV2Script self)
        {
            // For some reason rocket normally hardcodes granny's island
            if (GameplayMaster.instance && GameplayMaster.instance.levelId == Data.LevelId.L16_Rocket)
            {
                return !MapArea.IsCurrentLevelFromIsland();
            }
            return MapArea.IsPlayerInsideLab() || orig(self);
        }
    }
}
