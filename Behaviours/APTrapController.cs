using System;
using System.Collections.Generic;
using System.Linq;
using I2.Loc;
using UnityEngine;
using UnityEngine.SceneManagement;
using YellowTaxiAP.Managers;
using static Data;
using Random = UnityEngine.Random;

namespace YellowTaxiAP.Behaviours
{

    public class APTrapController : MonoBehaviour
    {
        public static Queue<Trap> TrapsToActivate = new();
        public static ulong Count = 0;
        public static float DefaultTrapDuration = 10f;

        public static bool Armed;

        public static void ActivateTrap(string trapName, string trapLinkSource = null)
        {
            if (!Armed)
                return;

            var originalTrapName = trapName;
            if (trapName.EndsWith(" Trap", StringComparison.OrdinalIgnoreCase))
            {
                trapName = trapName.Substring(0, trapName.Length - 5);
            }

            Trap newTrap = null;
            switch (trapName.ToLowerInvariant())
            {
                case "explode":
                case "explosion":
                case "bomb":
                case "tnt":
                case "tnt barrel":
                case "blastoad":
                    newTrap = new ExplosionTrap();
                    break;
                case "bald":
                case "no hat":
                case "boxers":
                case "goddamnit, donut!":
                    newTrap = new NoHatTrap();
                    break;
                case "burger hat":
                    newTrap = new BurgerHatTrap();
                    break;
                case "teleport":
                    newTrap = new TeleportTrap();
                    break;
                case "undo":
                    newTrap = new UndoTrap();
                    break;
                case "fake transition":
                    newTrap = new FakeTransitionTrap();
                    break;
                case "cutscene":
                    newTrap = new CutsceneTrap();
                    break;
                case "dad":
                    newTrap = new GameStartCutsceneTrap();
                    break;
                case "wishlist":
                case "pikmin":
                    newTrap = new WishlistCutsceneTrap();
                    break;
                case "framerate":
                case "frame rate":
                case "frame slime":
                case "powerpoint":
                case "stutter":
                    newTrap = new FrameRateTrap();
                    break;
                case "bullet time":
                    newTrap = new BulletTimeTrap();
                    break;
                case "slow":
                case "slow time":
                case "speed down":
                    newTrap = new SlowTimeTrap();
                    break;
                case "fast":
                case "fast time":
                case "speed up":
                case "hispeed":
                case "hi speed":
                case "high speed":
                case "enchantment":
                    newTrap = new FastTimeTrap();
                    break;
                case "pixelate":
                case "pixellation": // sic, how it's typed on the sheet
                case "pixelation":
                case "144p":
                case "psp":
                    newTrap = new PixelateTrap();
                    break;
                case "git gud":
                case "taunt":
                    newTrap = new GitGudTrap();
                    break;
                case "well done":
                case "psychotic":
                    newTrap = new PsychoticTrap();
                    break;
                case "bonus skybox":
                case "weather sunny":
                case "animal bonus":
                    newTrap = new BonusSkyboxTrap();
                    break;
                case "cloudy skybox":
                case "weather cloudy":
                case "depression":
                case "gloom":
                    newTrap = new CloudySkyboxTrap();
                    break;
                case "space":
                    newTrap = new SpaceSkyboxTrap();
                    break;
                case "furry convention":
                case "rat infestation":
                    newTrap = new RatInfestationTrap();
                    break;
                case "flip":
                case "screen flip":
                    newTrap = Random.Range(0, 2) == 0 ? new FlipHorizontalTrap() : new FlipVerticalTrap();
                    break;
                case "flip horizontal":
                case "screen flip horizontal":
                case "mirror":
                    newTrap = new FlipHorizontalTrap();
                    break;
                case "flip vertical":
                case "screen flip vertical":
                    newTrap = new FlipVerticalTrap();
                    break;
                case "fear":
                case "bathroom":
                case "guest bathroom":
                    newTrap = new FearTrap();
                    break;
                case "stun":
                case "bubble":
                case "paralysis":
                case "paralyze":
                case "ice":
                case "freeze":
                case "frozen":
                case "chaos control":
                case "paratoad":
                case "wailnard":
                case "blango artillery":
                case "instant crystal":
                    newTrap = new StunTrap();
                    break;
                case "slip":
                case "pincercrab":
                case "pie":
                    newTrap = new SlipTrap();
                    break;
                case "banana peel":
                case "banana":
                    newTrap = new BananaTrap();
                    break;
                case "flood":
                case "underwater":
                case "sinking":
                    newTrap = new UnderwaterTrap();
                    break;
                case "invisible":
                case "invisibility":
                case "invisiball":
                    newTrap = new InvisibleTrap();
                    break;
                case "whirlpool":
                    newTrap = new WhirlpoolTrap();
                    break;
                case "push":
                case "boost":
                    newTrap = new BoostTrap();
                    break;
                case "home":
                case "ranch":
                    newTrap = new HomeTrap();
                    break;
                case "level reset":
                case "farcaster":
                    newTrap = new LevelResetTrap();
                    break;
                case "literature":
                    newTrap = new LiteratureTrap();
                    break;
                case "spam":
                    newTrap = new SpamTrap();
                    break;
                case "phone":
                case "exposition":
                case "e. gadd ramblings":
                case "yap":
                    newTrap = new PhoneTrap();
                    break;
                case "tutorial":
                case "help":
                case "omo":
                case "omotrap":
                    newTrap = new TutorialTrap();
                    break;
                case "dialogue":
                case "text":
                    var dialogTraps = new List<Trap>
                    {
                        new LiteratureTrap(),
                        new SpamTrap(),
                        new PhoneTrap()
                    };
                    if (Plugin.SlotData.TrapLinkUsesWhitelist)
                    {
                        dialogTraps = dialogTraps.Where(trap => Plugin.SlotData.TrapLinkWhiteList.Contains(trap.Name)).ToList();
                        if (dialogTraps.Count == 0)
                            break;
                    }
                    newTrap = dialogTraps[Random.RandomRangeInt(0, dialogTraps.Count)];
                    break;
                case "timer":
                case "time":
                case "time limit":
                case "time warp":
                    newTrap = new TimerTrap();
                    break;
                case "zoom":
                    newTrap = Random.Range(0, 2) == 0 ? new ZoomInTrap() : new ZoomOutTrap();
                    break;
                case "zoom in":
                    newTrap = new ZoomInTrap();
                    break;
                case "zoom out":
                    newTrap = new ZoomOutTrap();
                    break;
                case "camera":
                    newTrap = Random.RandomRangeInt(0, 4) switch
                    {
                        0 => new ZoomInTrap(),
                        1 => new ZoomOutTrap(),
                        2 => new FlipHorizontalTrap(),
                        _ => new FlipVerticalTrap()
                    };
                    break;
                case "angry car":
                case "tarr":
                case "thwimp":
                case "army":
                case "ghost":
                    newTrap = new AngryCarTrap();
                    break;
                case "bomb car":
                case "chaser":
                    newTrap = new BombCarTrap();
                    break;
                case "bee":
                case "buyon":
                case "police":
                case "summon":
                    newTrap = new AngryCarSwarmTrap();
                    break;
                case "crt":
                case "crt filter":
                case "vintage":
                    newTrap = new CRTFilterTrap();
                    break;
                case "debug level":
                    newTrap = new DebugLevelTrap();
                    break;
                case "energy drain":
                case "depletion":
                case "dry":
                case "mana drain":
                    newTrap = new EnergyDrainTrap();
                    break;
                case "art":
                    newTrap = new ArtTrap();
                    break;
            }

            // I have no earthly idea why a null check didn't work here, but this does so whatever
            if (!string.IsNullOrEmpty(newTrap?.Name))
            {
                if (!string.IsNullOrEmpty(trapLinkSource))
                {
                    var printTrapName =
                        $"\"{originalTrapName}\"{(originalTrapName.Equals(newTrap.Name) ? string.Empty : $" as \"{newTrap.Name}\"")}";
                    if (Plugin.SlotData.TrapLinkUsesWhitelist && !Plugin.SlotData.TrapLinkWhiteList.Contains(newTrap.Name))
                    {
                        Plugin.Log($"Ignoring linked {printTrapName}");
                        return;
                    }
                    Plugin.Log($"Received linked {printTrapName} from {trapLinkSource}", true);
                    newTrap.FromTrapLink = true;
                }
                TrapsToActivate.Enqueue(newTrap);
            }
#if DEBUG
            else if (!string.IsNullOrEmpty(trapLinkSource))
            {
                Plugin.Log($"Unknown Trap Linked: \"{originalTrapName}\" from {trapLinkSource}", true);
            }
#endif
        }

        public static bool ShouldNotUpdateTraps => !PlayerScript.instance || PlayerScript.instance.dead || CameraLevelIntroController.instance ||
                                                LoadingScreenScript.instance || Tick.Paused || DialogueScript.instance;

        public void Update()
        {
            if (ShouldNotUpdateTraps)
                return;

            Armed = true;

            if (!string.IsNullOrEmpty(QueuedDeathLink))
            {
                Plugin.Log("DeathLink activated");
                Plugin.DeathLinkInProgress = true;
                APHUDManager.DeathLinkMessage = QueuedDeathLink;
                GameplayMaster.instance.Die();
                return;
            }

            if (TrapsToActivate.Count <= 0)
                return;

            var trap = TrapsToActivate.Dequeue();
            Plugin.Log($"{trap.Name} dequeued");
            var newObject = new GameObject($"ArchipelagoTrap{Count++}");
            if (Count == ulong.MaxValue)
            {
                Count = 0;
            }
            newObject.AddComponent(trap.GetType());
            newObject.transform.SetParent(ModMaster.instance.transform);

            if (!trap.FromTrapLink)
            {
                Plugin.Log($"Sending linked {trap.Name}");
                Plugin.ArchipelagoClient.SendTrapLink(trap.Name);
            }
        }

        public static string QueuedDeathLink = null;
    }

    public abstract class Trap : MonoBehaviour
    {
        public virtual string Name { get; }
        public virtual bool FreezeFlipOWillCooldown => false;
        public float OriginalFlipOWillCooldown;
        public bool FromTrapLink;
        public float DurationSeconds;
        public virtual bool ExtraActivationRequirements => true;

        private bool _activated = false;
        public void Awake()
        {
            //Plugin.Log($"Activating {Name}");
            InitialActivation();
        }

        private void InitialActivation()
        {
            if (ExtraActivationRequirements && !APTrapController.ShouldNotUpdateTraps)
            {
                TrapActivate();
                _activated = true;
                if (FreezeFlipOWillCooldown)
                {
                    OriginalFlipOWillCooldown = PlayerScript.instance?.flipOWill_CooldownTimer ?? -1;
                }
            }
        }

        public virtual void TrapActivate()
        {
            // Override by actual trap
        }

        public void Update()
        {
            if (_activated)
                TrapForcedUpdate();
            if (APTrapController.ShouldNotUpdateTraps)
                return; // Don't do anything while in menus
            if (!_activated)
            {
                InitialActivation();
                return;
            }
            // Freeze Flip-O-Will cooldown as necessary, to prevent traps from potentially giving positive resets
            if (FreezeFlipOWillCooldown && OriginalFlipOWillCooldown > 0)
                PlayerScript.instance?.flipOWill_CooldownTimer = OriginalFlipOWillCooldown;
            TrapUpdate();
            if (CameraLevelIntroController.instance || DialogueScript.instance)
                return; // Don't tick timer during camera overview or dialogue
            DurationSeconds -= Time.deltaTime;
            if (DurationSeconds <= 0.0f)
            {
                //Plugin.Log($"Deactivating {Name}");
                TrapDeactivate();
                Destroy(gameObject);
            }
        }

        public virtual void TrapForcedUpdate()
        {
            // Override by actual trap
        }

        public virtual void TrapUpdate()
        {
            // Override by actual trap
        }

        public virtual void TrapDeactivate()
        {
            // Override by actual trap
        }
    }

    public class BurgerHatTrap : Trap
    {
        public override string Name => "Burger Hat Trap";

        public override void TrapActivate()
        {
            var component = Instantiate(AssetMaster.GetPrefab("Hat Wishlists Burger")).GetComponent<HatScript>();
            component.transform.parent = PlayerScript.instance.modelHolderTransform.GetChild(0).GetChild(0);
            component.transform.localPosition = component.myPositionOnHead;
            component.transform.localEulerAngles = Vector3.zero;
            if (PlayerScript.instance.myHat)
                Destroy(PlayerScript.instance.myHat.gameObject);
            PlayerScript.instance.myHat = component;
        }
    }

    public class NoHatTrap : Trap
    {
        public override string Name => "No Hat Trap";

        public override void TrapActivate()
        {
            HatScript.RemoveHat(true);
        }
    }

    public class ExplosionTrap : Trap
    {
        public override string Name => "Explosion Trap";

        public override void TrapActivate()
        {
            var offset = new Vector3(PlayerScript.instance.myRb.velocity.x / 8, PlayerScript.instance.onGround ? 8 : 4, PlayerScript.instance.myRb.velocity.z / 8);
            ExplosionScript.SpawnNew(PlayerScript.instance.transform.position + offset);
        }
    }

    public class TeleportTrap : Trap
    {
        public override string Name => "Teleport Trap";

        public override void TrapActivate()
        {
            if (GameplayMaster.selfRespawnRecordingDataList.Count > 0)
            {
                var record = GameplayMaster.selfRespawnRecordingDataList.Last();
                var tp = PortalTransitionScript.Spawn(record.playerPosition, Random.RandomRangeInt(0, 360));
                tp.desiredWaterState = record.waterState;
                tp.desiredLightState = record.lightState;
                tp.desiredZoneId = record.currentZoneId;
                tp.backgroundChange = record.currentBackground;
                tp.songChange = record.currentMusic;
            }
        }
    }

    public class UndoTrap : Trap
    {
        public override string Name => "Undo Trap";

        public override void TrapActivate()
        {
            if (GameplayMaster.selfRespawnRecordingDataList.Count > 0)
            {
                var record = GameplayMaster.selfRespawnRecordingDataList.Last();
                var tp = PortalTransitionScript.Spawn(record.playerPosition, record.playerYAngle);
                tp.desiredWaterState = record.waterState;
                tp.desiredLightState = record.lightState;
                tp.desiredZoneId = record.currentZoneId;
                tp.backgroundChange = record.currentBackground;
                tp.songChange = record.currentMusic;
            }
        }
    }

    public class FakeTransitionTrap : Trap
    {
        public override string Name => "Fake Transition Trap";

        public override void TrapActivate()
        {
            if (GameplayMaster.selfRespawnRecordingDataList.Count > 0)
            {
                PortalTransitionScript.Spawn(new Vector3(0,0,0), 0, true);
            }
        }
    }

    public class CutsceneTrap : Trap
    {
        public override string Name => "Cutscene Trap";
        public static ulong CurrentId;
        public static ulong LatestId;
        public ulong Id;

        public bool Activated;

        public static int LastCutsceneId = -1;
        public virtual int ForcedCutsceneId => -1;
        public static GameObject Instance;


        public override void TrapActivate()
        {
            Activated = false;
            DurationSeconds = 5;
            Id = LatestId++;
            if (LatestId == ulong.MaxValue)
            {
                LatestId = 0;
            }
        }

        public override void TrapUpdate()
        {
            if (!Activated)
            {
                DurationSeconds = 5;
                if (Id != CurrentId)
                    return;
                if (!Instance)
                {
                    PlayerScript.instance.myRb.velocity = new Vector3(0, 0, 0);

                    int cutsceneId;

                    if (ForcedCutsceneId != -1)
                    {
                        cutsceneId = ForcedCutsceneId;
                    }
                    else
                    {
                        do
                        {
                            cutsceneId = Random.RandomRangeInt(0, 4);
                        } while (cutsceneId == LastCutsceneId);
                    }

                    LastCutsceneId = cutsceneId;
                    Instance = cutsceneId switch
                    {
                        0 => Spawn.Instance("CutsceneHolder_DemoBombossBeated", new Vector3(10000, 480, 10000)),
                        1 => Spawn.Instance("CutsceneHolder_ToslaHQUnlocked", new Vector3(10000, 480, 10000)),
                        2 => Spawn.Instance("CutsceneHolder_StartGame", new Vector3(10000, 480, 10000)),
                        3 => Spawn.Instance("CutsceneHolder_Game100PercentComplete", new Vector3(10000, 480, 10000)),
                        _ => Instance
                    };
                    DurationSeconds = 0;
                    Activated = true;
                    CurrentId++;
                    if (CurrentId == ulong.MaxValue)
                    {
                        CurrentId = 0;
                    }
                }
            }
        }
    }

    public class GameStartCutsceneTrap : CutsceneTrap
    {
        public override string Name => "Game Start Cutscene Trap";
        public override int ForcedCutsceneId => 2;
    }

    public class WishlistCutsceneTrap : CutsceneTrap
    {
        public override string Name => "Wishlist Cutscene Trap";
        public override int ForcedCutsceneId => 0;
    }

    public class FrameRateTrap : Trap
    {
        public override string Name => "Frame Rate Trap";
        public static FrameRateTrap Instance { get; set; }

        public override void TrapActivate()
        {
            if (Instance != null)
            {
                DurationSeconds = Instance.DurationSeconds = APTrapController.DefaultTrapDuration;
                Destroy(gameObject);
            }
            else
            {
                DurationSeconds = APTrapController.DefaultTrapDuration;
                Application.targetFrameRate = 15;
                Instance = this;
            }
        }

        public override void TrapDeactivate()
        {
            Application.targetFrameRate = -1;
            Instance = null;
        }
    }

    public class BulletTimeTrap : FrameRateTrap
    {
        public override string Name => "Bullet Time Trap";

        public override void TrapActivate()
        {
            if (Instance is not BulletTimeTrap)
            {
                Instance?.DurationSeconds = APTrapController.DefaultTrapDuration / 3;
                DurationSeconds = APTrapController.DefaultTrapDuration / 3;
                Time.timeScale = 0.33f;
                Application.targetFrameRate = 15;
                Instance = this;
            }
            else
            {
                Instance.DurationSeconds += APTrapController.DefaultTrapDuration / 2;
                Destroy(gameObject);
            }

            if (SlowTimeTrap.Instance != null)
            {
                Plugin.Log("Increasing time of slow time trap to prevent overlap");
                SlowTimeTrap.Instance.DurationSeconds = Instance.DurationSeconds = Math.Max(SlowTimeTrap.Instance.DurationSeconds, Instance.DurationSeconds);
            }
        }

        public override void TrapDeactivate()
        {
            Time.timeScale = 1f;
            Application.targetFrameRate = -1;
            Instance = null;
        }
    }

    public class SlowTimeTrap : Trap
    {
        public override string Name => "Slow Time Trap";
        public static SlowTimeTrap Instance { get; set; }

        public override void TrapActivate()
        {
            // Counteract a fast time trap
            if (FastTimeTrap.Instance != null)
            {
                FastTimeTrap.Instance.DurationSeconds = 0;
                Destroy(gameObject);
                return;
            }

            if (Instance == null)
            {
                DurationSeconds = APTrapController.DefaultTrapDuration / 2;
                Time.timeScale = 0.5f;
                Instance = this;
            }
            else
            {
                Instance.DurationSeconds += APTrapController.DefaultTrapDuration / 2;
                Destroy(gameObject);
            }

            if (FrameRateTrap.Instance is BulletTimeTrap)
            {
                Plugin.Log("Increasing time of bullet time trap to prevent overlap");
                FrameRateTrap.Instance.DurationSeconds = Instance.DurationSeconds = Math.Max(FrameRateTrap.Instance.DurationSeconds, Instance.DurationSeconds);
            }
        }

        public override void TrapDeactivate()
        {
            Time.timeScale = 1f;
            Instance = null;
        }
    }
    public class FastTimeTrap : Trap
    {
        public override string Name => "Fast Time Trap";
        public static FastTimeTrap Instance { get; set; }

        public override void TrapActivate()
        {
            // Counteract a slow time trap
            if (SlowTimeTrap.Instance != null)
            {
                SlowTimeTrap.Instance.DurationSeconds = 0;
                Destroy(gameObject);
                return;
            }

            if (Instance == null)
            {
                DurationSeconds = APTrapController.DefaultTrapDuration * 2;
                Time.timeScale = 2f;
                Instance = this;
            }
            else
            {
                Instance.DurationSeconds += APTrapController.DefaultTrapDuration * 2;
                Destroy(gameObject);
            }
        }

        public override void TrapDeactivate()
        {
            Time.timeScale = 1f;
            Instance = null;
        }
    }

    public class PixelateTrap : Trap
    {
        public override string Name => "Pixelate Trap";
        public static PixelateTrap Instance { get; set; }

        public override void TrapActivate()
        {
            if (Instance == null)
            {
                DurationSeconds = APTrapController.DefaultTrapDuration;
                SetPixelated();
                Instance = this;
            }
            else
            {
                Instance.DurationSeconds += APTrapController.DefaultTrapDuration;
                Destroy(gameObject);
            }
        }

        public void SetPixelated()
        {
            var renderTexture = new RenderTexture(256, 144, 24)
            {
                antiAliasing = Master.instance.PlatformManager == null || !Master.instance.PlatformManager.UseAntialiasing ? 1 : 4,
                filterMode = FilterMode.Point
            };
            if (renderTexture != null)
            {
                CameraGame.instance.myCamera.targetTexture.Release();
                CameraGame.instance.myCamera.targetTexture = renderTexture;
                CameraPostProcess.instance.myCamera.targetTexture = renderTexture;
                Master.instance.gameRenderingRawImage.texture = renderTexture;
            }
        }

        public override void TrapDeactivate()
        {
            Instance = null;
            CameraGame.UpdateRenderTextureToSettingsResolution();
        }
    }

    public class GitGudTrap : Trap
    {
        public override string Name => "Git Gud Trap";

        public override void TrapActivate()
        {
            GiudgementScript.Spawn(GiudgementScript.Kind.gitGud);
        }
    }

    public class PsychoticTrap : Trap
    {
        public override string Name => "Psychotic Trap";

        public override void TrapActivate()
        {
            GiudgementScript.Spawn(GiudgementScript.Kind.psychotic);
        }
    }

    public abstract class SkyboxTrap : Trap
    {
        public override string Name => "Skybox Trap";

        public abstract string Skybox { get; }

        public override void TrapActivate()
        {
            APMusicAndSkyManager.SuppressBGRando = true;
            BackgroundMaster.Change(Skybox);
            APMusicAndSkyManager.SuppressBGRando = false;
        }
    }

    public class BonusSkyboxTrap : SkyboxTrap
    {
        public override string Name => "Bonus Skybox Trap";

        public override string Skybox => "Background Bonus Level";
    }

    public class CloudySkyboxTrap : SkyboxTrap
    {
        public override string Name => "Cloudy Skybox Trap";

        public override string Skybox => "Background Dark Sky Tosla Offices";
    }

    public class SpaceSkyboxTrap : SkyboxTrap
    {
        public override string Name => "Space Skybox Trap";

        public override string Skybox => "Background Space";
    }

    public class RatInfestationTrap : Trap
    {
        public override string Name => "Rat Infestation Trap";

        public override void TrapActivate()
        {
            for (var i = 0; i < 5; i++)
            {
                var component = Spawn.Instance("RatPlayer", RatPlayerScript.RespawnNearPlayerPositionGet()).GetComponent<RatPlayerScript>();
                component.myBounceScript.SetBounce(0.1f, true);
            }
        }
    }

    public class FlipHorizontalTrap : Trap
    {
        public override string Name => "Flip Horizontal Trap";
        public static FlipHorizontalTrap Instance { get; set; }

        public override void TrapActivate()
        {
            if (Instance == null)
            {
                Instance = this;
                DurationSeconds = APTrapController.DefaultTrapDuration;
            }
            else
            {
                Instance.DurationSeconds += APTrapController.DefaultTrapDuration;
                Destroy(gameObject);
            }
        }

        public override void TrapForcedUpdate()
        {
            if (CameraGame.instance.myCamera.projectionMatrix.m00 > 0)
            {
                CameraGame.instance.myCamera.projectionMatrix *= Matrix4x4.Scale(new Vector3(-1, 1, 1));
                GL.invertCulling = !FlipVerticalTrap.Instance;
            }
        }

        public override void TrapDeactivate()
        {
            Instance = null;
            if (CameraGame.instance.myCamera.projectionMatrix.m00 < 0)
            {
                CameraGame.instance.myCamera.projectionMatrix *= Matrix4x4.Scale(new Vector3(-1, 1, 1));
            }
            GL.invertCulling = FlipVerticalTrap.Instance;
        }
    }

    public class FlipVerticalTrap : Trap
    {
        public override string Name => "Flip Vertical Trap";
        public static FlipVerticalTrap Instance { get; set; }

        public override void TrapActivate()
        {
            if (Instance == null)
            {
                Instance = this;
                DurationSeconds = APTrapController.DefaultTrapDuration;
            }
            else
            {
                Instance.DurationSeconds += APTrapController.DefaultTrapDuration;
                Destroy(gameObject);
            }
        }

        public override void TrapForcedUpdate()
        {
            if (CameraGame.instance.myCamera.projectionMatrix.m11 > 0)
            {
                CameraGame.instance.myCamera.projectionMatrix *= Matrix4x4.Scale(new Vector3(1, -1, 1));
                GL.invertCulling = !FlipHorizontalTrap.Instance;
            }
        }

        public override void TrapDeactivate()
        {
            Instance = null;
            if (CameraGame.instance.myCamera.projectionMatrix.m11 < 0)
            {
                CameraGame.instance.myCamera.projectionMatrix *= Matrix4x4.Scale(new Vector3(1, -1, 1));
            }
            GL.invertCulling = FlipHorizontalTrap.Instance;
        }
    }

    public class FearTrap : Trap
    {
        public override string Name => "Fear Trap";
        public static FearTrap Instance { get; set; }

        public override void TrapActivate()
        {
            if (Instance == null)
            {
                Instance = this;
                DurationSeconds = APTrapController.DefaultTrapDuration;
            }
            else
            {
                Instance.DurationSeconds += APTrapController.DefaultTrapDuration;
                Destroy(gameObject);
            }
        }

        public override void TrapUpdate()
        {
            if (!GameplayMaster.instance.gameOver && (!GameplayMaster.instance.useGameTimer || GameplayMaster.instance.gameTimer > 10))
            {
                if (Random.value < Tick.TimeFixed * (double)(1 + APTrapController.DefaultTrapDuration -
                                                             Math.Min(DurationSeconds,
                                                                 APTrapController.DefaultTrapDuration)))
                {
                    EffectSpawn.WaterDrop(PlayerScript.instance.transform.position + new Vector3(0.0f, 2f, 0.0f),
                        PlayerScript.instance.myRb.velocity * 0.75f + Utility.AngleToAxis3D(
                            (float)(PlayerScript.instance.transform.GetYAngle() +
                                    (double)Utility.Choose(90, -90, 90, -90)),
                            (float)(30.0 + Random.value * 30.0)) * 24f, Pool.instance.transform);
                }
                var pitch = 1f;
                if (DurationSeconds <= APTrapController.DefaultTrapDuration / 3 * 2)
                    pitch = 1.25f;
                if (DurationSeconds <= APTrapController.DefaultTrapDuration / 3)
                    pitch = 1.5f;
                if (!Sound.IsPlaying("SoundPlayerPanic"))
                    Sound.Play("SoundPlayerPanic", 0.25f, pitch);
            }
        }

        public override void TrapDeactivate()
        {
            Instance = null;
        }
    }

    public class StunTrap : Trap
    {
        public override string Name => "Stun Trap";
        public override bool FreezeFlipOWillCooldown => true;
        public static StunTrap Instance { get; set; }

        public override void TrapActivate()
        {
            if (Instance == null)
            {
                Sound.Play("SoundPlayerFlipNegated");
                DurationSeconds = APTrapController.DefaultTrapDuration / 3;
                Data.flipOWillUnlockState[Data.gameDataIndex] = false;
                Instance = this;
                PlayerScript.instance.CannotAmbulateReasonSet("Stun Trap");
            }
            else
            {
                Instance.DurationSeconds += APTrapController.DefaultTrapDuration / 3;
                Destroy(gameObject);
            }
        }

        public override void TrapUpdate()
        {
            if (PlayerScript.instance && PlayerScript.instance.CanAmbulate)
            {
                PlayerScript.instance.CannotAmbulateReasonSet("Stun Trap");
            }
        }

        public override void TrapDeactivate()
        {
            Data.flipOWillUnlockState[Data.gameDataIndex] = true;
            Instance = null;
            PlayerScript.instance.CannotAmbulateReasonRemove("Stun Trap");
        }
    }

    public class SlipTrap : Trap
    {
        public override string Name => "Slip Trap";
        public virtual bool IsBanana => false;

        public override void TrapActivate()
        {
            PlayerScript.instance.SlipperySet();
            Sound.Play("SoundPlayerDamageDefault");
            if (IsBanana)
            {
                Spawn.FromPool("EffectGarbage1",
                        PlayerScript.instance.transform.position +
                        new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f)))
                    .GetComponent<EffectScript>().SetVelocity(PlayerScript.instance.myRb.velocity.normalized * 32f + new Vector3(0.0f, 32f, 0.0f));
            }
        }
    }

    public class BananaTrap : SlipTrap
    {
        public override string Name => "Banana Trap";
        public override bool IsBanana => true;
    }

    public class UnderwaterTrap : Trap
    {
        public override string Name => "Underwater Trap";

        public override void TrapActivate()
        {
            if (WaterScript.instance)
            {
                WaterScript.instance.WaterEnable = true;
                for (int index = 0; index < WaterScript.instance.waterGameobjects.Length; ++index)
                {
                    if (WaterScript.instance.waterGameobjects[index] != null)
                        WaterScript.instance.waterGameobjects[index].transform.position += new Vector3(0, 50, 0);
                }
            }
            else
            {
                PlayerScript.instance.underwaterDesiredState = true;
                CameraGame.instance.underwater = true;
            }
        }
    }

    public class InvisibleTrap : Trap
    {
        public override string Name => "Invisible Trap";
        public static InvisibleTrap Instance = null;
        public static bool Active => Instance != null;

        public override void TrapActivate()
        {
            if (Instance == null)
            {
                Instance = this;
                DurationSeconds = APTrapController.DefaultTrapDuration;
            }
            else
            {
                Instance.DurationSeconds += APTrapController.DefaultTrapDuration;
                Destroy(gameObject);
            }
        }

        public override void TrapUpdate()
        {
            // Set the player visibility every frame, to prevent scene changes from disabling the trap
            PlayerScript.instance.taxiMeshRend.enabled = false;
            PlayerScript.instance.springRenderer.enabled = false;
            PlayerScript.instance.taxiWheelRendLeftTop.enabled = false;
            PlayerScript.instance.taxiWheelRendLeftBot.enabled = false;
            PlayerScript.instance.taxiWheelRendRightTop.enabled = false;
            PlayerScript.instance.taxiWheelRendRightBot.enabled = false;
            foreach (var pizzaWheel in PlayerScript.instance.pizzaWheels)
                pizzaWheel.SetActive(false);
        }

        public override void TrapDeactivate()
        {
            Instance = null;
            PlayerScript.instance.taxiMeshRend.enabled = true;
            PlayerScript.instance.springRenderer.enabled = true;
            PlayerScript.instance.taxiWheelRendLeftTop.enabled = true;
            PlayerScript.instance.taxiWheelRendLeftBot.enabled = true;
            PlayerScript.instance.taxiWheelRendRightTop.enabled = true;
            PlayerScript.instance.taxiWheelRendRightBot.enabled = true;
            PlayerScript.instance.PizzaWheelsInit();
        }
    }

    public class WhirlpoolTrap : Trap
    {
        public override string Name => "Whirlpool Trap";
        public override bool FreezeFlipOWillCooldown => true;

        public GameObject Whirlpool;
        public override void TrapActivate()
        {
            DurationSeconds = APTrapController.DefaultTrapDuration / 2;
            // Kill player momentum to ensure you stay on the hydrant
            PlayerScript.instance.myRb.velocity = new Vector3(0, 0, 0);
            // Spawn hydrant
            var yOffset = PlayerScript.instance.onGround ? 8.2f : 11f;
            Whirlpool = Spawn.FromPool("Dettaglio Idrante Rotto",
                PlayerScript.instance.transform.position - new Vector3(0, yOffset, 0), Pool.instance.transform);
        }

        public override void TrapUpdate()
        {
            if (!PlayerScript.instance.slipped)
                PlayerScript.instance.SlipperySet();
            if (!Whirlpool) // Exiting course among other things can cause it to despawn. Player is typically not immediately in correct position to spawn again
                PlayerScript.instance.WaterEffectsAndSound();
        }

        public override void TrapDeactivate()
        {
            if (Whirlpool)
                Pool.Destroy(Whirlpool);
        }
    }

    public class BoostTrap : Trap
    {
        public override string Name => "Boost Trap";

        public override void TrapActivate()
        {
            PlayerScript.instance.maxSpeedOverride = 256f;
            if (!Sound.IsPlaying("SoundPlayerTurbo"))
                Sound.Play("SoundPlayerTurbo");
        }
    }

    public class HomeTrap : Trap
    {
        public override string Name => "Home Trap";

        public override void TrapActivate()
        {
            Data.lastHubPortalVisited[Data.gameDataIndex] = -1;

            TransictionScript.SpawnOut(TransictionScript.Kind.horizontalFadeFromRight, null, (int)Levels.GetHubIndex());
            Data.LevelId hubLevelId = Data.GetHubLevelId();
            LoadingScreenScript.WelcomeSetup(hubLevelId, Plugin.SlotData.StartInLab ? LocalizationManager.GetTermTranslation("LEVEL_NAME_GRANNY_ISLAND_LAB") : LocalizationManager.GetTermTranslation("Hub")
                , 0, 0, false);
            CheckpointScript.CheckpointDataReset();
            GameplayMaster.SelfRespawnClear();
            if (Plugin.SlotData.StartInLab)
            {
                APPortalManager.QueuedSubwarp = WarpInfo.LabStart;
            }
        }
    }

    public class LevelResetTrap : Trap
    {
        public override string Name => "Level Reset Trap";

        public override void TrapActivate()
        {
            if (GameplayMaster.instance.levelId == Data.LevelId.Hub)
            {
                Data.lastHubPortalVisited[Data.gameDataIndex] = -1;
                if (Plugin.SlotData.StartInLab)
                {
                    APPortalManager.QueuedSubwarp = WarpInfo.LabStart;
                }
            }
            else
            {
                APPortalManager.QueuedSubwarp = APPortalManager.PreviousQueuedSubwarp;
            }

            TransictionScript.SpawnOut(TransictionScript.Kind.horizontalFadeFromRight, null, (int)LevelConverter.GetLevelIndex(GameplayMaster.instance.levelId));
            LoadingScreenScript.WelcomeSetup(GameplayMaster.instance.levelId,
                Data.levelDataList[(int)GameplayMaster.instance.levelId].GetName(true), 0, 0,
                !Data.IsLevelIdHub(GameplayMaster.instance.levelId));
            CheckpointScript.CheckpointDataReset();
            GameplayMaster.SelfRespawnClear();
        }
    }

    public abstract class DialogueTrap : Trap
    {
        public virtual APDialogueManager.DialogueTrapType DialogueTrapType { get; }
        public static ulong CurrentId;
        public static ulong LatestId;
        public ulong Id;

        public bool Activated;

        public override void TrapActivate()
        {
            Activated = false;
            DurationSeconds = 5;
            Id = LatestId++;
            if (LatestId == ulong.MaxValue)
            {
                LatestId = 0;
            }
        }

        public override void TrapUpdate()
        {
            if (!Activated)
            {
                DurationSeconds = 5;
                if (Id != CurrentId)
                    return;
                if (!DialogueScript.instance && !HudMasterScript.instance.buyingHat && APDialogueManager.ActiveDialogueTrapType == APDialogueManager.DialogueTrapType.None)
                {
                    APDialogueManager.ActiveDialogueTrapType = DialogueTrapType;
                    Spawn.Instance("Dialogue Rat Pickup Answer Yes", Vector3.zero);
                    DurationSeconds = 0;
                    Activated = true;
                    CurrentId++;
                    if (CurrentId == ulong.MaxValue)
                    {
                        CurrentId = 0;
                    }
                }
            }
        }
    }

    public class LiteratureTrap : DialogueTrap
    {
        public override string Name => "Literature Trap";

        public override APDialogueManager.DialogueTrapType DialogueTrapType =>
            APDialogueManager.DialogueTrapType.Literature;
    }

    public class SpamTrap : DialogueTrap
    {
        public override string Name => "Spam Trap";

        public override APDialogueManager.DialogueTrapType DialogueTrapType =>
            APDialogueManager.DialogueTrapType.Spam;
    }

    public class PhoneTrap : DialogueTrap
    {
        public override string Name => "Phone Trap";

        public override APDialogueManager.DialogueTrapType DialogueTrapType =>
            APDialogueManager.DialogueTrapType.Phone;
    }

    public class TutorialTrap : DialogueTrap
    {
        public override string Name => "Tutorial Trap";

        public override APDialogueManager.DialogueTrapType DialogueTrapType =>
            APDialogueManager.DialogueTrapType.Tutorial;
    }

    public class TimerTrap : Trap
    {
        public override string Name => "Timer Trap";
        // Time attack levels can't have a timer active
        public override bool ExtraActivationRequirements => !GameplayMaster.instance.timeAttackLevel && !(GameplayMaster.instance.useGameTimer && GameplayMaster.instance.gameTimer <= 10);

        public override void TrapActivate()
        {
            if (!GameplayMaster.instance.useGameTimer)
            {
                GameplayMaster.instance.useGameTimer = true;
                GameplayMaster.instance.gameTimer = 30;
                HudMasterScript.instance.PizzaTimerHudEnableSet(true);
            }
            else
            {
                GameplayMaster.instance.gameTimer = Math.Min(GameplayMaster.instance.gameTimer, 10);
            }
        }
    }

    public class ZoomInTrap : Trap
    {
        public override string Name => "Zoom In Trap";
        public static int NumberActive = 0;

        public override void TrapActivate()
        {
            NumberActive++;
            DurationSeconds = APTrapController.DefaultTrapDuration;
        }

        public override void TrapDeactivate()
        {
            NumberActive--;
        }
    }

    public class ZoomOutTrap : Trap
    {
        public override string Name => "Zoom Out Trap";
        public static int NumberActive = 0;

        public override void TrapActivate()
        {
            NumberActive++;
            DurationSeconds = APTrapController.DefaultTrapDuration;
        }

        public override void TrapDeactivate()
        {
            NumberActive--;
        }
    }

    public class AngryCarTrap : Trap
    {
        public override string Name => "Angry Car Trap";

        public virtual string PrefabName => "Car Angry";

        public virtual int CarsToSpawn => 1;

        public override void TrapActivate()
        {
            var cars = CarsToSpawn;
            for (var i = 0; i < cars; i++)
            {
                Spawn.Instance(PrefabName, PlayerScript.instance.transform.position + new Vector3(Random.Range(-1, 1), 5, Random.Range(-1, 1)));
            }
        }
    }

    public class AngryCarSwarmTrap : AngryCarTrap
    {
        public override string Name => "Angry Car Swarm Trap";

        public override int CarsToSpawn => Random.RandomRangeInt(3, 6);
    }

    public class BombCarTrap : AngryCarTrap
    {
        public override string Name => "Bomb Car Trap";

        public override string PrefabName => "Car Bomb";
    }

    public class CRTFilterTrap : Trap
    {
        public override string Name => "CRT Filter Trap";

        public override void TrapActivate()
        {
            Settings.retroStyleCurrent = Settings.RetroStyle.crtAdvanced;
            CameraPostProcess.instance.RetroStylesEnable();
        }
    }

    public class DebugLevelTrap : Trap
    {
        public override string Name => "Debug Level Trap";
        public override bool ExtraActivationRequirements => !Plugin.IsInDebugScene && !CutsceneTrap.Instance;

        public static Tuple<string, LevelId, WarpInfo> ReturnData;
        public static WarpInfo PreviousQueuedSubwarp;
        public static Vector3 GearPosition;

        public static void SetGearPosition()
        {
            List<Vector3> possibleLocations =
            [
                new(-114.6f, 0, 95),    // Between the trees
                new(80, 0, 0),          // Alcove under ramp
                new(25, 0, 95),         // Enemy Maze #1
                new(5, 0, 115),         // Enemy Maze #2
                new(95, 0, -80),        // Behind corner blocks
                new(75, 50, 45),        // Wall hole (higher)
                new(85, 40, 45),        // Wall hole (lower)
                new(-65, 10, 85),       // Short wall gap
                new(-95, 20, -25),      // Lumpy island
                new(15, 0, -55),        // Near small corner ramp
                new(95, 20, -70),       // On corner pillar
                new(-110, 20, 50),      // On wall near trees
            ];

            // Higher expert levels have harder gears, why not
            if (Plugin.SlotData.ExpertLevel >= 1)
            {
                possibleLocations.AddRange([
                    new Vector3(85, 90, 35),    // In front of high wall, high on it
                ]);
            }
            if (Plugin.SlotData.ExpertLevel >= 2)
            {
                possibleLocations.AddRange([
                    new Vector3(85, 110, 45),   // On top of high wall #1
                    new Vector3(125, 110, 5),   // On top of high wall #2
                    new Vector3(85, -10, 45),   // Below high wall #1
                    new Vector3(125, -10, 5),   // Below high wall #2
                    new Vector3(-105, 10, -25), // Behind lumpy island
                ]);
            }
            if (Plugin.SlotData.ExpertLevel >= 3)
            {
                possibleLocations.AddRange([
                    new Vector3(315, 20, 205),  // Out in the middle of the ocean ayy lmao
                ]);
            }

            GearPosition = possibleLocations[Random.RandomRangeInt(0, possibleLocations.Count)];
        }

        public override void TrapActivate()
        {
            SetGearPosition();
            if (!Plugin.IsInDebugScene)
            {
                try
                {
                    ReturnData = new Tuple<string, LevelId, WarpInfo>(
                        LocalizationManager.GetTranslation(HudMasterScript.instance?.currentMapAreaScriptableObject?
                            .areaName ?? levelDataList[(int)GameplayMaster.instance.levelId].levelName), GameplayMaster.instance.levelId, WarpInfo.FromPlayerPosition);
                }
                catch (Exception e)
                {
                    // This can happen when multiple debug traps are queued, this is fine, it will reuse the existing one or fallback to hub spawn
                    Plugin.BepinLogger.LogWarning(e);
                }
            }

            PreviousQueuedSubwarp = APPortalManager.PreviousQueuedSubwarp;
            // Debug level sometimes will spawn you in the middle of the ocean, quick fix
            APPortalManager.QueuedSubwarp = new WarpInfo(new Vector3(0f, 0f, 0f), 0, 0, true, true,
                "SoundtrackBombeach", "Background Sea and Sky");
            SceneManager.LoadScene((int)Levels.Index.debug_level);
        }

        public static void ExitDebugArea()
        {
            if (ReturnData == null)
            {
                APMenuManager.ReturnToHubSpawn();
                return;
            }
            TransictionScript.SpawnOut(TransictionScript.Kind.horizontalFadeFromRight, null, (int)LevelConverter.GetLevelIndex(ReturnData.Item2));
            LoadingScreenScript.WelcomeSetup(ReturnData.Item2, ReturnData.Item1, 0, 0, false);
            CheckpointScript.CheckpointDataReset();
            GameplayMaster.SelfRespawnClear();
            APPortalManager.QueuedSubwarp = ReturnData.Item3;
            APPortalManager.PreviousQueuedSubwarp = PreviousQueuedSubwarp;
        }
    }

    public class EnergyDrainTrap : Trap
    {
        public override string Name => "Energy Drain Trap";

        public override void TrapActivate()
        {
            PlayerScript.instance.flipOWill_CooldownTimer = PlayerScript.instance.flipOWill_CooldownTimerLastResetValue = PlayerScript.instance.flipOWill_CooldownTimerRESET * 5;
        }
    }

    public class ArtTrap : Trap
    {
        public override string Name => "Art Trap";

        public override bool ExtraActivationRequirements =>
            CameraGame.instance && !CameraGame.instance.genericIllustrationImage.enabled;

        public Sprite CurrentSprite;

        public override void TrapActivate()
        {
            var validSprites = new List<Sprite>();
            var inputSprites = new List<Sprite>();
            foreach (var assetMaster in FindObjectsByType<AssetMaster>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (assetMaster.name.Equals("Asset Master ALL LEVELS"))
                {
                    // If I don't separate these out, input textures are legit the majority
                    foreach (var sprite in assetMaster.sprites)
                    {
                        if (sprite.name.StartsWith("SpriteInput_") || sprite.name.StartsWith("Gamepad") ||
                            sprite.name.StartsWith("Switch_"))
                        {
                            inputSprites.Add(sprite);
                        }
                        else
                        {
                            validSprites.Add(sprite);
                        }
                    }
                }
                else
                {
                    validSprites.AddRange(assetMaster.sprites);
                }
            }

            if (Colors.instance)
            {
                validSprites.AddRange(Colors.instance.portalTextures.Where(s => !s.texture.name.Equals("11TexturePortal_HUBDEMO")));
                validSprites.Add(Colors.instance.grannyIslandPortalTextureAlt);
            }

            CameraGame.instance.genericIllustrationImage.preserveAspect = true;
            var spriteIndex = Random.RandomRangeInt(0, validSprites.Count + 1);
            CurrentSprite = CameraGame.instance.genericIllustrationImage.sprite = spriteIndex < validSprites.Count
                ? validSprites[spriteIndex]
                : inputSprites[Random.RandomRangeInt(0, inputSprites.Count)];
            CameraGame.instance.genericIllustrationImage.enabled = true;
            DurationSeconds = APTrapController.DefaultTrapDuration;
        }

        public override void TrapForcedUpdate()
        {
            if (CameraGame.instance && !CameraGame.instance.genericIllustrationImage.enabled)
            {
                CameraGame.instance.genericIllustrationImage.preserveAspect = true;
                CameraGame.instance.genericIllustrationImage.sprite = CurrentSprite;
                CameraGame.instance.genericIllustrationImage.enabled = true;
            }
        }

        public override void TrapDeactivate()
        {
            CameraGame.ResetGenericIllustration();
        }
    }
}
