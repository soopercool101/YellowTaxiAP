using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace YellowTaxiAP.Helpers
{
    /// <summary>
    /// Normally, the game will not load most assets that are not part of the current level.
    ///
    /// This script loads every level and adds anything relevant to the randomizer to the global asset master at startup.
    /// Total hack job but *IT WORKS*
    /// </summary>
    public static class AssetLoadinator
    {
        public static bool Loaded { get; private set; }
        public static bool FullyLoaded { get; private set; }

        public static Dictionary<string, GameObject> SpecialBackgrounds { get; private set; } = new();
        public static GameObject Gear { get; private set; }
        public static Material ColorGearMaterial { get; set; }
        public static Material ColorGearTimeTrialMaterial { get; set; }
        public static Material DebugGearMaterial { get; set; }
        public static GameObject NoEntrySign { get; private set; }
        public static GameObject Water { get; private set; }

        public static int level = 3;
        public static void LoadAssets()
        {
            if (FullyLoaded)
                return;
            var name = SceneManager.GetActiveScene().name;
            //Plugin.Log($"Scene: {name}");
            LoadGenericImportantAssets(out var assetMasters);
            LoadSpecificImportantAssets(assetMasters);

            var nextLevel = ++level;
            // Skip Time trials past the first, don't need anything from them
            if (nextLevel == (int)Levels.Index.level_time_attack_02)
            {
                level = nextLevel = (int)Levels.Index.level_psycho_taxi;
            }
            // For some reason Fecal Matters has everything from gym loaded, so that's skippable
            else if (nextLevel == (int)Levels.Index.level_Gym)
            {
                nextLevel = ++level;
            }
            // Loop back after psycho taxi, we're done loading things
            else if (nextLevel > (int)Levels.Index.level_psycho_taxi)
            {
                nextLevel = 1;
                FullyLoaded = true;
                Sound.Play_Unpausable("SoundMenuPlayModeSelect");
            }
            Loaded = true;
            SceneManager.LoadScene(nextLevel);
        }

        public static void LoadSpecificImportantAssets(Dictionary<string, AssetMaster> assetMasters)
        {
            switch (level)
            {
                // Hub has a few things that previously had to be loaded repeatedly. Do it on startup instead
                case (int)Levels.Index.level_hub:
                    // No entry sign
                    var originalSign = Object.FindObjectsOfType<MeshFilter>()
                        .Last(o => o.gameObject.name.Equals("ModelObjectSign") && o.transform.parent.name.Equals("Sign Right"));
                    var noSign = Object.FindObjectsOfType<DisableAreaScript_EventMode>()[0].enableThisAreaWhenActive[0].transform.GetChild(0);
                    originalSign.GetComponentInChildren<MeshRenderer>().material = noSign.gameObject.GetComponent<MeshRenderer>().material;
                    var signObject = originalSign.transform.parent.gameObject;
                    signObject.transform.parent = null;
                    signObject.transform.position = new Vector3(0, -10000, 0);
                    signObject.GetComponent<DetailScript>().enabled = false;
                    signObject.GetComponent<Collider>().enabled = false;
                    signObject.SetActive(false);
                    Object.DontDestroyOnLoad(signObject);
                    NoEntrySign = signObject;

                    // Granny's Car Textures
                    var grannysCar = Object.FindFirstObjectByType<GrandmaCarScript>(FindObjectsInactive.Include);
                    var granny = grannysCar.grandmaCar.GetComponent<MeshRenderer>();
                    TaxiSkins.GrannysTexture = granny.materials[0].mainTexture;
                    TaxiSkins.PinkFlamesAlternateTexture = granny.materials[2].mainTexture;
                    var corrupted = grannysCar.corruptedCar.GetComponent<MeshRenderer>();
                    TaxiSkins.GrannysCorruptedTexture = corrupted.materials[0].mainTexture;
                    TaxiSkins.PinkFlamesCorruptedTexture = corrupted.materials[2].mainTexture;
                    TaxiSkins.AngryTaxiTexture = GetCarTexture(assetMasters["Asset Master ALL LEVELS"].prefabs.First(o => o.name.Equals("Car Angry")));

                    // Water
                    Water = Object.FindFirstObjectByType<WaterScript>().gameObject;
                    Water.SetActive(false);
                    Object.DontDestroyOnLoad(Water);

                    // Taxi skins for use in the title menu
                    var player = Object.FindFirstObjectByType<PlayerScript>(FindObjectsInactive.Include);
                    TaxiSkins.BluePrototypeTaxiTexture = player.taxiPrototypeSkinInvincibleAnimationTextures[3];
                    TaxiSkins.GoldenOrangeTaxiTexture = player.taxiInvincibleAnimationGoldenTextures[4];
                    TaxiSkins.PinkSkeletonTaxiTexture = player.taxiInvincibleAnimationBonesTextures[4];
                    break;
                // Traffic in Maurizio's City is a superset of Pizza Time, so can take all the taxi skins needed from here
                case (int)Levels.Index.level_City:
                    // All car spawners are identical here for our purposes, so can just load whichever one is found first
                    var spawner = GameObject.FindFirstObjectByType<CarSpawnerScript>(FindObjectsInactive.Include);
                    var regularCars = new List<Texture>();
                    foreach (var car in spawner.carsToSpawn)
                    {
                        // Regular cars
                        if (car.name.StartsWith("Car1"))
                        {
                            regularCars.Add(GetCarTexture(car));
                        }
                        // Monster Truck (American Flag)
                        else if (car.name.Equals("Car Monster Truck"))
                        {
                            TaxiSkins.StarsAndStripesTexture = GetCarTexture(car);
                        }
                        // Police Car
                        else if (car.name.Equals("Car Police"))
                        {
                            TaxiSkins.PoliceCarTexture = GetCarTexture(car);
                        }
                        // City Taxi
                        else if (car.name.Equals("Car Taxi Alternative"))
                        {
                            TaxiSkins.CityTaxiTexture = GetCarTexture(car);
                        }
                        // Pink Flames
                        else if (car.name.Equals("Car Tuned"))
                        {
                            TaxiSkins.PinkFlamesTexture = GetCarTexture(car);
                        }
                    }

                    TaxiSkins.RegularCars = regularCars.ToArray();

                    // All angry cars in this level are corrupted police
                    TaxiSkins.PoliceCarCorruptedTexture =
                        GetCarTexture(Object.FindFirstObjectByType<AngryCarScript>(FindObjectsInactive.Include).gameObject);

                    break;
                case (int)Levels.Index.level_time_attack_01:
                    // Get a gear from time attack since there's less objects there so this is slightly faster
                    var gear = GameObject.FindGameObjectWithTag("Gear");
                    gear.SetActive(false);
                    gear.transform.SetParent(null);
                    Object.DontDestroyOnLoad(gear);
                    var gearComponent = gear.GetComponent<BonusScript>();
                    gearComponent.gearArrayIndex = 99;
                    gear.transform.position = Vector3.zero;
                    gear.gameObject.name = "ModdedGear";
                    Gear = gear;
                    ColorGearMaterial = new Material(gearComponent.gearUsedMaterial);
                    Plugin.Log($"Loaded {Gear.name} as Gear");
                    // Also get the ghost taxi materials
                    foreach (var asset in assetMasters["Specific Asset Master"].prefabs)
                    {
                        switch (asset.name)
                        {
                            case "Player's Ghost":
                                TaxiSkins.TaxiLocalGhost = GetGhostMaterial(asset);
                                ColorGearTimeTrialMaterial = new Material(TaxiSkins.TaxiLocalGhost);
                                break;
                            case "Player's Ghost Downloaded":
                                TaxiSkins.TaxiDownloadedGhost = GetGhostMaterial(asset);
                                DebugGearMaterial = new Material(TaxiSkins.TaxiDownloadedGhost);
                                ColorUtility.TryParseHtmlString("#FF00DC", out var color);
                                DebugGearMaterial.color = color;
                                DebugGearMaterial.SetFloat("_VertexGlitchMagnitude", 0.005f);
                                break;
                        }
                    }
                    break;
            }
        }

        public static Material GetGhostMaterial(GameObject ghost)
        {
            return ghost.transform
                .GetChild(0) // ModelHolder
                .GetChild(0) // DebugModelHolder
                .GetChild(0) // BaseVibration
                .GetChild(1) // ModelPlayerTaxi
                .gameObject.GetComponent<MeshRenderer>().sharedMaterial;
        }

        // Most cars have the same basic tree, so can reuse this code to get the texture
        public static Texture GetCarTexture(GameObject car)
        {
            return car.transform
                .GetChild(0) // ModelHolder
                .GetChild(0) // BaseVibration
                .GetChild(1) // ModelCar
                .gameObject.GetComponent<MeshRenderer>().sharedMaterial.mainTexture;
        }

        public static void LoadGenericImportantAssets(out Dictionary<string, AssetMaster> assetMasters)
        {
            assetMasters = new Dictionary<string, AssetMaster>();
            var loadedAssets = 0;

            foreach (var assetMaster in Object.FindObjectsByType<AssetMaster>(FindObjectsInactive.Include,
                         FindObjectsSortMode.None))
            {
                var key = assetMaster.name;
                var attempt = 0;
                while (assetMasters.ContainsKey(key))
                {
                    key = $"{assetMaster.name} ({++attempt})";
                }
                assetMasters.Add(key, assetMaster);
                //Plugin.BepinLogger.LogMessage("=== Asset Master: " + assetMaster.name + " ===");
                if (assetMaster.name.Contains("Specific"))
                {
                    //Plugin.BepinLogger.LogMessage("Songs:");
                    foreach (var song in assetMaster.musics)
                    {
                        //Plugin.Log(" - " + song.name);
                        // Bonus level is already in the all levels asset master, don't need it
                        if (song.name.Equals("SoundtrackBonusLevel"))
                            continue;
                        try
                        {
                            AssetMaster.AddMusic(song);
                            loadedAssets++;
                        }
                        catch (Exception e)
                        {
                            Plugin.BepinLogger.LogWarning(e);
                        }
                    }
                    //Plugin.BepinLogger.LogMessage("Prefabs:");
                    foreach (var prefab in assetMaster.prefabs)
                    {
                        //Plugin.BepinLogger.LogMessage(" - " + prefab.name);
                        // Background Soffitto Castello is a duplicate of Background Black
                        if (prefab.name.Equals("HudExtra_RadioactivePizza") || (prefab.name.Contains("Background") && !prefab.name.Equals("Background Soffitto Castello") && !prefab.name.Equals("Background Soffitto ToslaHQ")))
                        {
                            try
                            {
                                AssetMaster.AddPrefab(prefab);
                                loadedAssets++;
                            }
                            catch (Exception e)
                            {
                                Plugin.BepinLogger.LogWarning(e);
                            }
                        }

                        if (TaxiSkins.DestroyedTaxiTexture == null && prefab.name.Equals("Car1 Rullo"))
                        {
                            TaxiSkins.DestroyedTaxiTexture = GetCarTexture(prefab);
                        }
                    }

                    // Poopworld and time trials don't have prefabs as bgs
                    if (level is (int)Levels.Index.level_PoopWorld or (int)Levels.Index.level_time_attack_01)
                    {
                        //Plugin.BepinLogger.LogMessage("Backgrounds (special):");
                        var bgs = Object.FindObjectsByType<BackgroundMaster>(FindObjectsInactive.Include, FindObjectsSortMode.None);

                        foreach (var bg in bgs)
                        {
                            if (bg && !SpecialBackgrounds.ContainsKey(bg.name))
                            {
                                //Plugin.Log($"{bg.name} is not a prefab. Dealing with it!");
                                bg.gameObject.SetActive(false);
                                Object.DontDestroyOnLoad(bg);
                                SpecialBackgrounds.Add(bg.name, bg.gameObject);

                                loadedAssets++;
                            }
                        }
                    }
                }
            }
        }
    }
}
