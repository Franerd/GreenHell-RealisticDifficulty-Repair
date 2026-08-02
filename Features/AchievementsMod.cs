// Propósito: Motor de logros con persistencia global en JSON y UI AAA.
// Créditos: Leuan - Sistema de logros extensible para Green Hell
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using UnityEngine;

public enum AchievementDifficulty
{
    Easy,       // Verde
    Medium,     // Naranja
    Hard,       // Rojo
    Impossible  // Blanco
}

public enum RewardType
{
    None,
    Enlightment,
    HuntingAbility,
    Item
}

public class AchievementsMod
{
    public static AchievementsMod Instance;
    public static string AchievementsPath;

    // Sincronización con Steam
    private static bool steamInitialized = false;

    // Evento para que otros mods puedan registrar logros
    public static event Action<AchievementsMod> OnAchievementsReady;

    [Serializable]
    public class AchievementReward
    {
        public RewardType Type = RewardType.None;
        public Item ItemID;      // ID del item si Type == Item
        public int ItemCount = 1;       // Cantidad del item

        [NonSerialized] public Texture2D Icon;
    }



    [Serializable]
    public class AchievementData
    {
        public string ID;
        public string Name;
        public string Desc;
        public bool Unlocked;
        public AchievementDifficulty Difficulty = AchievementDifficulty.Easy;
        public bool IsSteamAchievement = false;
        public AchievementReward Reward = new AchievementReward();
        public string ModSource = "RealisticMod"; // Mod que registró el logro
        [NonSerialized] public Texture2D Icon; // Icono del logro (Steam o personalizado)
        public string IconPath = null; // Ruta opcional a imagen PNG personalizada (relativa a Achievements/Images/)
    }

    [Serializable]
    public class AchievementSaveContainer { public List<string> UnlockedIDs = new List<string>(); }

    public List<AchievementData> AllAchievements = new List<AchievementData>
    {

        // --- STARTING ACHIEVEMENTS --- //
        #region Starting Achievements
        new AchievementData {
            ID = "STARTTHEGAME",
            Name = "Snap back to reality, Ope!, there goes gravity",
            Desc = "Start a game in Realistic Difficulty.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Easy,
            IconPath = "StartAGame.png"
        },

        new AchievementData {
            ID = "TIEUPLOOSEENDS",
            Name = "No Loose Ends",
            Desc = "Find the prosecutors who were following you before you fell through the waterfall.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Easy,
            IconPath = "KillYourProsecutors.png"
        },
        #endregion
        // --- STARTING ACHIEVEMENTS --- //



        // --- WARAHA ACHIEVEMENTS --- //
        #region Waraha Villages
        new AchievementData {
            ID = "WARAHANORTHVILLAGE",
            Name = "Waraha North Village",
            Desc = "Find the Waraha North Village.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Medium,
            IconPath = "WarahaNorthVillage.png"
        },
        new AchievementData {
            ID = "WARAHASOUTHVILLAGE",
            Name = "Waraha South Village",
            Desc = "Find the Waraha South Village.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Medium,
            IconPath = "WarahaSouthVillage.png"
        },
        new AchievementData {
            ID = "WARAHAEASTVILLAGE",
            Name = "Waraha East Village",
            Desc = "Find the Waraha East Village.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Medium,
            IconPath = "WarahaEastVillage.png"
        },
        new AchievementData {
            ID = "WARAHAWESTVILLAGE",
            Name = "Waraha West Village",
            Desc = "Find the Waraha West Village.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Hard,
            IconPath = "WarahaWestVillage.png"
        },
        new AchievementData {
            ID = "WARAHADESTRUCTOR",
            Name = "Waraha's Nightmare",
            Desc = "Find and cleanse the 4 main Waraha Villages.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Impossible,
            IconPath = "WarahaDestructor.png"
        },
        #endregion

        #region Waraha Camps

        #endregion
        // --- WARAHA ACHIEVEMENTS --- //



        // --- SPECIAL ACHIEVEMENTS --- //
        #region Special and Explorable Achievements
        new AchievementData {
            ID = "AlbinoCaiman",
            Name = "Find the Albino Caimans",
            Desc = "Find both of the Albino Caimans in the Amazonas.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Hard,
            IconPath = "AlbinoCaimans.png"
        },

        new AchievementData {
            ID = "DrugFactory",
            Name = "Drug Dwellers",
            Desc = "Find the Drug Facility and all those dwelling there.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Medium,
            IconPath = "DrugFacility.png"
        },

        // Tres Tristes Tigres, Black Panther, etc
        #endregion
        // --- SPECIAL ACHIEVEMENTS --- //



        // --- HUNTING ACHIEVEMENTS --- //
        #region Logros de Caza

        #region Logros de Kills (20-1000)
        new AchievementData {
            ID = "HUNTER_MASTER",
            Name = "First Impression",
            Desc = "Show the jungle that humans are something to be afraid of, Kill 20 animals to let them know that you are dangerous.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Easy,
            IconPath = "BeginnerHunter.png"
        },

        new AchievementData {
            ID = "MID_HUNTER",
            Name = "I understand it now",
            Desc = "You've made your way into the top of the chain food by killing at least 50 animals.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Easy,
            IconPath = "MidHunter.png"
        },

        new AchievementData {
            ID = "GREAT_HUNTER",
            Name = "Apex Predator",
            Desc = "Animals fear you, you've kill at least 100 animals. They've seen you control fire and water, they see you no longer as another animal, but as an alien.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Easy,
            IconPath = "GreatHunter.png"
        },

        new AchievementData {
            ID = "APEX_PREDATOR",
            Name = "The One made in the Image and Likeness",
            Desc = "You've become an Apex Predator and beyond. You've slaughter at least 1000 animals in this zone of the Amazonas, so breed them and fix your excessive killing!...",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Impossible,
            IconPath = "apexpredator.png"
        },
        #endregion

        #region Logros de Instinto de Caza
        new AchievementData {
            ID = "HUNTING_INSTINCT",
            Name = "The Awakening of The Primitive Man",
            Desc = "Reach level 1 in hunting skill and unlock the 'Tracking Corpse' ability.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Easy,
            IconPath = "HuntingAb.png"
        },


        new AchievementData {
            ID = "HUNTING_INSTINCT_2",
            Name = "The Hunter's Path",
            Desc = "Reach level 2 in hunting skill and get better at Tracking Corpses and unlock the 'Hunting' ability.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Medium,
            IconPath = "HuntingAb2.png",
            Reward = new AchievementReward { Type = RewardType.HuntingAbility }

        },

        new AchievementData {
            ID = "HUNTING_INSTINCT_3",
            Name = "One with the Jungle",
            Desc = "Reach level 3 in hunting skill and become a true master of tracking corpses.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Medium,
            IconPath = "HuntingAb3.png"
        },
        #endregion

        #endregion
        // --- HUNTING ACHIEVEMENTS --- //


        // --- EXPLORING ACHIEVEMENTS --- //
        #region Logros de Exploración
        new AchievementData {
            ID = "TheNewWorld",
            Name = "The New World",
            Desc = "Cross the border into the territory of the Amazonian Spirits, The New World.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Medium,
            IconPath = "TheNewWorld.png"
        },

        new AchievementData {
            ID = "TheUnderWorld",
            Name = "The Under World",
            Desc = "Adventure yourself into the depths where the light of the sun doesn't reach.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Easy,
            IconPath = "TheUnderWorld.png"
        },

        new AchievementData {
            ID = "NowhereLeftToRun",
            Name = "Nowhere Left to Run",
            Desc = "You traveled to the farthest cave on the map just to be their final visitor.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Hard,
            IconPath = "NowhereLeftToRun.png"
        },

        new AchievementData {
            ID = "FaithJump",
            Name = "Faith Jump",
            Desc = "Take a leap where only the brave or the desperate dare to fall.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Medium,
            IconPath = "FaithJump.png"
        },

        new AchievementData {
            ID = "ThreeLittleThugs",
            Name = "Three Little Thugs",
            Desc = "Face the trio that guards the secret pass.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Hard,
            IconPath = "ThreeLittleThugs.png"
        },

        new AchievementData {
            ID = "TresTristesTigres",
            Name = "Tres Tristes Tigres",
            Desc = "Survive the ambush of the three jungle guardians in the bushes.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Hard,
            IconPath = "TresTristesTigres.png"
        },

        new AchievementData {
            ID = "BambooBridge",
            Name = "Bamboo Bridge",
            Desc = "Cross the bridge before the shadows catch up to you.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Easy,
            IconPath = "BambooBridge.png"
        },

        new AchievementData {
            ID = "BlackPanther",
            Name = "Black Panther",
            Desc = "Find the Black Panther (Only Spawns at Night)",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Impossible,
            IconPath = "BlackPanther.png"
        },

        new AchievementData {
            ID = "Matthew45",
            Name = "Matthew 4:5",
            Desc = "Be tempted by the Devil.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Easy,
            IconPath = "Matthew45.png"
        },

        new AchievementData {
            ID = "ThumbnailFinder",
            Name = "GeoGuessr",
            Desc = "Find the exact location where the thumbnail of this mod was taken",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Medium,
            IconPath = "Thumbnail.png"
        },
        #endregion
        // --- EXPLORING ACHIEVEMENTS --- //

        new AchievementData {
            ID = "STARVE",
            Name = "Unbreakeable Will",
            Desc = "Go without food for 40 days and survive.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Impossible,
            Reward = new AchievementReward { Type = RewardType.Enlightment },
            IconPath = "40Days.png"
        },

        new AchievementData {
            ID = "JUNGLE_EXPLORER",
            Name = "This is my territory",
            Desc = "Explore the entire jungle.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Impossible,
            Reward = new AchievementReward { Type = RewardType.Enlightment },
            IconPath = "JungleExplorer.png"
        },
        new AchievementData {
            ID = "PEESTARTER",
            Name = "Pee Starter",
            Desc = "Urinate for the first time in the jungle.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Easy,
            IconPath = "PeeStarter.png"
        },
        new AchievementData {
            ID = "KINGOFPOOP",
            Name = "King of Poop",
            Desc = "Defecate 101 times in one session. You truly belong here.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Impossible,
            IconPath = "KingOfPoop.png"
        },
        new AchievementData {
            ID = "POOPPHANTOM",
            Name = "Poop Phantom",
            Desc = "Get ambushed by a jaguar while defecating. Nature has no mercy.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Medium,
            IconPath = "PoopPhantom.png"
        },

        // --- PROGRESSION ACHIEVEMENTS --- //
        #region Ambushes Achievements
        new AchievementData {
            ID = "AMBUSH_1",
            Name = "First Blood",
            Desc = "Survive your first tribal ambush.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Easy,
            IconPath = "ambush.png"
        },
        new AchievementData {
            ID = "AMBUSH_5",
            Name = "Jungle Defender",
            Desc = "Survive 5 ambushes.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Easy,
            IconPath = "ambush5.png"
        },
        new AchievementData {
            ID = "AMBUSH_10",
            Name = "Tribal Nightmare",
            Desc = "Survive 10 ambushes.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Medium,
            IconPath = "ambush10.png"
        },
        new AchievementData {
            ID = "AMBUSH_20",
            Name = "War Chief",
            Desc = "Survive 20 ambushes.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Medium,
            IconPath = "ambush20.png"
        },
        new AchievementData {
            ID = "AMBUSH_50",
            Name = "The Untouchable",
            Desc = "Survive 50 ambushes.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Hard,
            IconPath = "ambush50.png"
        },
        new AchievementData {
            ID = "AMBUSH_100",
            Name = "Apocalypse Now",
            Desc = "Survive the Massive 100th Ambush.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Impossible,
            IconPath = "ambush100.png"
        },
        new AchievementData {
            ID = "AMBUSH_101",
            Name = "The Turning Tide",
            Desc = "Survive 101 ambushes and witness the tribe's decline.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Medium,
            IconPath = "ambush101.png"
        },
        new AchievementData {
            ID = "AMBUSH_200",
            Name = "Extinction Event",
            Desc = "Survive 200 ambushes. You have killed almost all natives!... They are avoiding you and not attacking so often, so they can procreate and dont go extinct... They will surely come back",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Hard,
            IconPath = "ambush200.png"
        },
        #endregion
        // --- PROGRESSION ACHIEVEMENTS --- //


        // --- TACTICAL ACHIEVEMENTS --- //
        #region Tactical Ambushes Achievements (Final Region)
        new AchievementData {
            ID = "AMBUSH_DISTRACTION",
            Name = "Tactical Flanking",
            Desc = "Survive a Distraction maneuver (North/South attack).",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Medium,
            IconPath = "distraction.png"
        },
        new AchievementData {
            ID = "AMBUSH_SILENT",
            Name = "Ghost in the Jungle",
            Desc = "Survive a Silent ambush from behind.",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Hard,
            IconPath = "silent.png"
        },
        new AchievementData {
            ID = "AMBUSH_LEGENDARY",
            Name = "Living Legend",
            Desc = "Experience the Legendary Ambush (0.5% chance).",
            Unlocked = false,
            Difficulty = AchievementDifficulty.Impossible,
            IconPath = "legendary.png"
        }

        #endregion
        // --- TACTICAL ACHIEVEMENTS --- //

    };

    public void Initialize(GameObject modObject)
    {
        Instance = this;

        // Steamworks is intentionally disabled in this compatibility build.
        // Referencing it directly prevents source compilation on ModLoader
        // installations where the Steamworks assembly is not exposed.
        steamInitialized = false;

        // Ruta base para assets de logros
        AchievementsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RealisticMod", "Achievements");
        if (!Directory.Exists(AchievementsPath)) Directory.CreateDirectory(AchievementsPath);

        Localization.Initialize();
        modObject.AddComponent<AchievementsUI>();
        LoadGlobalAchievements();
        LoadAllAchievementIcons();
        Debug.Log("RealisticMod: Sistema de logros AAA inicializado.");

        // Notificar a otros mods que el sistema está listo
        OnAchievementsReady?.Invoke(this);
    }

    /// <summary>
    /// Permite a otros mods registrar nuevos logros.
    /// Llamar después de que OnAchievementsReady sea invocado.
    /// </summary>
    public void RegisterAchievement(AchievementData achievement)
    {
        if (AllAchievements.Any(a => a.ID == achievement.ID))
        {
            Debug.LogWarning($"AchievementsMod: Logro con ID '{achievement.ID}' ya existe. Ignorando.");
            return;
        }
        AllAchievements.Add(achievement);
        LoadAchievementIcon(achievement);
        Debug.Log($"AchievementsMod: Logro '{achievement.Name}' registrado desde {achievement.ModSource}.");

        // Verificar si ya estaba desbloqueado
        LoadGlobalAchievements();
    }

    /// <summary>
    /// Permite registrar múltiples logros a la vez.
    /// </summary>
    public void RegisterAchievements(IEnumerable<AchievementData> achievements)
    {
        foreach (var ach in achievements)
            RegisterAchievement(ach);
    }

    public void Unlock(string id)
    {
        var ach = AllAchievements.FirstOrDefault(a => a.ID == id);
        if (ach != null && !ach.Unlocked)
        {
            ach.Unlocked = true;

            // Reproducir sonido de desbloqueo
            PlayUnlockSound();

            // Aplicar recompensa
            ApplyReward(ach);

            AchievementsUI ui = RealisticDifficulty.Instance?.GetComponent<AchievementsUI>();
            if (ui != null) ui.TriggerNotify(ach);
            SaveGlobalAchievements();
            Debug.Log($"AchievementsMod: [{ach.Name}] desbloqueado.");
        }
    }

    private void PlayUnlockSound()
    {
        // System.Media is Windows-specific and is not guaranteed to be
        // referenced by GreenHellModLoader's source compiler. Keep unlocks
        // silent until a native Green Hell sound can be selected safely.
    }

    private void ApplyReward(AchievementData ach)
    {
        if (ach.Reward == null || ach.Reward.Type == RewardType.None) return;

        try
        {
            switch (ach.Reward.Type)
            {
                case RewardType.Enlightment:
                    if (Player.Get() != null)
                    {
                        Player.Get().GetComponent<PlayerConditionModule>()?.GetMaxHP();
                        Debug.Log("AchievementsMod: Recompensa aplicada - Vida restaurada al máximo.");
                    }
                    break;

            }
        }
        catch (Exception e)
        {
            Debug.LogError("AchievementsMod: Error al aplicar recompensa: " + e.Message);
        }
    }

    private void SaveGlobalAchievements()
    {
        try
        {
            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RealisticMod", "achievements_global.json");
            AchievementSaveContainer container = new AchievementSaveContainer();
            container.UnlockedIDs = AllAchievements.Where(a => a.Unlocked).Select(a => a.ID).ToList();
            File.WriteAllText(path, JsonUtility.ToJson(container));
        }
        catch (Exception e) { Debug.LogError("RealisticMod: Error al guardar logros: " + e.Message); }
    }

    private void LoadAchievementIcon(AchievementData achievement)
    {
        if (string.IsNullOrEmpty(achievement.IconPath) || achievement.Icon != null) return;

        try
        {
            string imagesPath = Path.Combine(AchievementsPath, "Images");
            if (!Directory.Exists(imagesPath)) Directory.CreateDirectory(imagesPath);

            string fullPath = achievement.IconPath;
            if (!Path.IsPathRooted(fullPath))
                fullPath = Path.Combine(imagesPath, fullPath);

            if (File.Exists(fullPath))
            {
                byte[] imageData = File.ReadAllBytes(fullPath);
                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                tex.LoadImage(imageData);
                tex.filterMode = FilterMode.Bilinear;
                achievement.Icon = tex;
                Debug.Log($"AchievementsMod: Icono cargado para '{achievement.ID}'");
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning($"AchievementsMod: Error al cargar icono para '{achievement.ID}': {e.Message}");
        }
    }

    private void LoadAllAchievementIcons()
    {
        foreach (var ach in AllAchievements)
            LoadAchievementIcon(ach);
    }

    private void LoadGlobalAchievements()
    {
        try
        {
            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RealisticMod", "achievements_global.json");
            if (!File.Exists(path)) return;
            AchievementSaveContainer container = JsonUtility.FromJson<AchievementSaveContainer>(File.ReadAllText(path));
            if (container == null || container.UnlockedIDs == null) return;
            foreach (var ach in AllAchievements)
                if (container.UnlockedIDs.Contains(ach.ID)) ach.Unlocked = true;
        }
        catch (Exception e) { Debug.LogError("RealisticMod: Error al cargar logros: " + e.Message); }
    }

    // Sincroniza los Logros de Steam del jugador con el mod
    private void SyncSteamAchievements()
    {
        // Disabled in the compatibility build; see Initialize().
    }

    // Carga los logros de Steam
    private void LoadAllSteamAchievements()
    {
        // Disabled in the compatibility build; see Initialize().
    }

    /// <summary>
    /// Obtiene el color correspondiente a la dificultad del logro.
    /// </summary>
    public static Color GetDifficultyColor(AchievementDifficulty difficulty)
    {
        switch (difficulty)
        {
            case AchievementDifficulty.Easy: return new Color(0.4f, 0.85f, 0.4f, 1f);   // Verde
            case AchievementDifficulty.Medium: return new Color(1f, 0.65f, 0.2f, 1f);     // Naranja
            case AchievementDifficulty.Hard: return new Color(0.95f, 0.3f, 0.3f, 1f);   // Rojo
            case AchievementDifficulty.Impossible: return new Color(1f, 1f, 1f, 1f);          // Blanco
            default: return Color.white;
        }
    }

    public static string GetDifficultyName(AchievementDifficulty difficulty)
    {
        switch (difficulty)
        {
            case AchievementDifficulty.Easy: return Localization.Get("DIFF_EASY");
            case AchievementDifficulty.Medium: return Localization.Get("DIFF_MEDIUM");
            case AchievementDifficulty.Hard: return Localization.Get("DIFF_HARD");
            case AchievementDifficulty.Impossible: return Localization.Get("DIFF_IMPOSSIBLE");
            default: return "Unknown";
        }
    }
}

// ============================================================
// EJEMPLO PARA OTROS MODDERS - Cómo registrar logros externos
// ============================================================
/*
public class MyCustomMod
{
    public void Initialize()
    {
        // Suscribirse al evento para cuando el sistema de logros esté listo
        AchievementsMod.OnAchievementsReady += RegisterMyAchievements;
    }

    private void RegisterMyAchievements(AchievementsMod achievementsMod)
    {
        // Crear y registrar logros personalizados
        achievementsMod.RegisterAchievement(new AchievementsMod.AchievementData
        {
            ID = "MY_CUSTOM_ACH_1",
            Name = "Mi Logro Personalizado",
            Desc = "Descripción de mi logro.",
            Difficulty = AchievementDifficulty.Medium,
            ModSource = "MyCustomMod",
            Reward = new AchievementsMod.AchievementReward
            {
                Type = RewardType.Item,
                ItemID = "Coconut",
                ItemCount = 5
            }
        });

        // Para desbloquear desde tu mod:
        // AchievementsMod.Instance.Unlock("MY_CUSTOM_ACH_1");
    }
}
*/

public enum FilterType
{
    All,
    Unlocked,
    Locked,
    Steam,
    WithReward,
    Easy,
    Medium,
    Hard,
    Impossible
}

[Serializable]
public class LanguageData
{
    public string TITLE;
    public string SUBTITLE;
    public string CREDITS;
    public string PROGRESS;
    public string SEARCH;
    public string CLOSE;
    public string UNLOCKED;
    public string DIFFICULTY;
    public string FILTER_ALL;
    public string FILTER_UNLOCKED;
    public string FILTER_LOCKED;
    public string FILTER_STEAM;
    public string FILTER_REWARD;
    public string DIFF_EASY;
    public string DIFF_MEDIUM;
    public string DIFF_HARD;
    public string DIFF_IMPOSSIBLE;
    public string REWARD_HEALTH;
    public string REWARD_HUNTING_ABILITY;
    public string NO_RESULTS;
}

public static class Localization
{
    public static string CurrentLanguage = "ES";
    private static string langPath;
    private static Dictionary<string, string> currentTexts = new Dictionary<string, string>();
    private static Dictionary<string, string> fallbackTexts = new Dictionary<string, string>
    {
        ["TITLE"] = "ACHIEVEMENT LOG",
        ["SUBTITLE"] = "Advanced Achievement System for Green Hell",
        ["CREDITS"] = "Developed by Leuan",
        ["PROGRESS"] = "Progress",
        ["SEARCH"] = "Search achievements...",
        ["CLOSE"] = "CLOSE  [L]",
        ["UNLOCKED"] = "ACHIEVEMENT UNLOCKED",
        ["DIFFICULTY"] = "Difficulty",
        ["FILTER_ALL"] = "All",
        ["FILTER_UNLOCKED"] = "Unlocked",
        ["FILTER_LOCKED"] = "Locked",
        ["FILTER_STEAM"] = "Steam",
        ["FILTER_REWARD"] = "With Reward",
        ["DIFF_EASY"] = "Easy",
        ["DIFF_MEDIUM"] = "Medium",
        ["DIFF_HARD"] = "Hard",
        ["DIFF_IMPOSSIBLE"] = "Impossible",
        ["REWARD_HEALTH"] = "Enlightment",
        ["REWARD_HUNTING_ABILITY"] = "Hunting Ability",
        ["NO_RESULTS"] = "No achievements found with this filter."
    };

    public static void Initialize()
    {
        langPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RealisticMod", "Languages");
        if (!Directory.Exists(langPath)) Directory.CreateDirectory(langPath);

        // Crear archivos de idioma por defecto si no existen
        CreateDefaultLanguageFiles();

        // Cargar el idioma actual
        LoadLanguage(CurrentLanguage);
    }

    private static void CreateDefaultLanguageFiles()
    {
        string esPath = Path.Combine(langPath, "ES.json");
        string enPath = Path.Combine(langPath, "EN.json");

        if (!File.Exists(esPath))
        {
            LanguageData es = new LanguageData
            {
                TITLE = "REGISTRO DE LOGROS",
                SUBTITLE = "Sistema de Logros Avanzado para Green Hell",
                CREDITS = "Desarrollado por Leuan",
                PROGRESS = "Progreso",
                SEARCH = "Buscar logros...",
                CLOSE = "CERRAR  [L]",
                UNLOCKED = "LOGRO DESBLOQUEADO",
                DIFFICULTY = "Dificultad",
                FILTER_ALL = "Todos",
                FILTER_UNLOCKED = "Obtenidos",
                FILTER_LOCKED = "No Obtenidos",
                FILTER_STEAM = "Steam",
                FILTER_REWARD = "Con Recompensa",
                DIFF_EASY = "Fácil",
                DIFF_MEDIUM = "Medio",
                DIFF_HARD = "Difícil",
                DIFF_IMPOSSIBLE = "Imposible",
                REWARD_HEALTH = "Iluminacion",
                NO_RESULTS = "No se encontraron logros con este filtro."
            };
            File.WriteAllText(esPath, JsonUtility.ToJson(es, true));
        }

        if (!File.Exists(enPath))
        {
            LanguageData en = new LanguageData
            {
                TITLE = "ACHIEVEMENT LOG",
                SUBTITLE = "Advanced Achievement System for Green Hell",
                CREDITS = "Developed by Leuan",
                PROGRESS = "Progress",
                SEARCH = "Search achievements...",
                CLOSE = "CLOSE  [L]",
                UNLOCKED = "ACHIEVEMENT UNLOCKED",
                DIFFICULTY = "Difficulty",
                FILTER_ALL = "All",
                FILTER_UNLOCKED = "Unlocked",
                FILTER_LOCKED = "Locked",
                FILTER_STEAM = "Steam",
                FILTER_REWARD = "With Reward",
                DIFF_EASY = "Easy",
                DIFF_MEDIUM = "Medium",
                DIFF_HARD = "Hard",
                DIFF_IMPOSSIBLE = "Impossible",
                REWARD_HEALTH = "Enlightment",
                REWARD_HUNTING_ABILITY = "Hunting Ability",
                NO_RESULTS = "No achievements found with this filter."
            };
            File.WriteAllText(enPath, JsonUtility.ToJson(en, true));
        }
    }

    private static void LoadLanguage(string lang)
    {
        currentTexts.Clear();
        string filePath = Path.Combine(langPath, $"{lang}.json");

        if (File.Exists(filePath))
        {
            try
            {
                LanguageData data = JsonUtility.FromJson<LanguageData>(File.ReadAllText(filePath));
                currentTexts["TITLE"] = data.TITLE;
                currentTexts["SUBTITLE"] = data.SUBTITLE;
                currentTexts["CREDITS"] = data.CREDITS;
                currentTexts["PROGRESS"] = data.PROGRESS;
                currentTexts["SEARCH"] = data.SEARCH;
                currentTexts["CLOSE"] = data.CLOSE;
                currentTexts["UNLOCKED"] = data.UNLOCKED;
                currentTexts["DIFFICULTY"] = data.DIFFICULTY;
                currentTexts["FILTER_ALL"] = data.FILTER_ALL;
                currentTexts["FILTER_UNLOCKED"] = data.FILTER_UNLOCKED;
                currentTexts["FILTER_LOCKED"] = data.FILTER_LOCKED;
                currentTexts["FILTER_STEAM"] = data.FILTER_STEAM;
                currentTexts["FILTER_REWARD"] = data.FILTER_REWARD;
                currentTexts["DIFF_EASY"] = data.DIFF_EASY;
                currentTexts["DIFF_MEDIUM"] = data.DIFF_MEDIUM;
                currentTexts["DIFF_HARD"] = data.DIFF_HARD;
                currentTexts["DIFF_IMPOSSIBLE"] = data.DIFF_IMPOSSIBLE;
                currentTexts["REWARD_HEALTH"] = data.REWARD_HEALTH;
                currentTexts["REWARD_HUNTING_ABILITY"] = data.REWARD_HUNTING_ABILITY;

                currentTexts["NO_RESULTS"] = data.NO_RESULTS;
                CurrentLanguage = lang;
                Debug.Log($"Localization: Idioma '{lang}' cargado.");
            }
            catch (Exception e)
            {
                Debug.LogError($"Localization: Error al cargar {lang}.json: " + e.Message);
            }
        }
        else
        {
            Debug.LogWarning($"Localization: Archivo {lang}.json no encontrado. Usando fallback.");
        }
    }

    public static string Get(string key)
    {
        if (currentTexts.ContainsKey(key) && !string.IsNullOrEmpty(currentTexts[key]))
            return currentTexts[key];
        if (fallbackTexts.ContainsKey(key))
            return fallbackTexts[key];
        return key;
    }

    public static void SetLanguage(string lang)
    {
        LoadLanguage(lang);
    }

    public static string[] GetAvailableLanguages()
    {
        if (!Directory.Exists(langPath)) return new string[] { "EN" };
        return Directory.GetFiles(langPath, "*.json")
            .Select(f => Path.GetFileNameWithoutExtension(f))
            .ToArray();
    }
}

public class AchievementsUI : MonoBehaviour 
{
    // === CONFIGURACIÓN VISUAL ===
    private static readonly Color COLOR_BG_DARK = new Color(0.06f, 0.07f, 0.06f, 0.98f);
    private static readonly Color COLOR_BG_PANEL = new Color(0.10f, 0.12f, 0.10f, 0.97f);
    private static readonly Color COLOR_BG_ITEM = new Color(0.13f, 0.15f, 0.13f, 0.95f);
    private static readonly Color COLOR_BG_ITEM_HOVER = new Color(0.16f, 0.19f, 0.16f, 0.97f);
    private static readonly Color COLOR_BG_HEADER = new Color(0.08f, 0.09f, 0.08f, 0.99f);
    private static readonly Color COLOR_ACCENT = new Color(0.4f, 0.75f, 0.35f, 1f);
    private static readonly Color COLOR_ACCENT_GLOW = new Color(0.5f, 0.85f, 0.45f, 1f);
    private static readonly Color COLOR_LOCKED = new Color(0.4f, 0.4f, 0.4f, 1f);
    private static readonly Color COLOR_TEXT = new Color(0.98f, 0.98f, 0.96f, 1f);              // MÁS CLARO
    private static readonly Color COLOR_TEXT_DIM = new Color(0.75f, 0.75f, 0.73f, 1f);          // MÁS CLARO
    private static readonly Color COLOR_GOLD = new Color(0.6f, 0.88f, 0.55f, 1f);               // VERDE CLARO en lugar de amarillo
    private static readonly Color COLOR_BORDER = new Color(0.25f, 0.3f, 0.25f, 0.9f);
    private static readonly Color COLOR_SEARCH_BG = new Color(0.15f, 0.17f, 0.15f, 0.95f);
    private static readonly Color COLOR_FILTER_ACTIVE = new Color(0.3f, 0.55f, 0.3f, 1f);
    private static readonly Color COLOR_FILTER_INACTIVE = new Color(0.2f, 0.22f, 0.2f, 0.9f);

    // === ESTADO ===
    public static bool IsOpen = false;
    private bool visible = false;
    private Rect windowRect;
    private Vector2 scrollPos;
    private int hoveredIndex = -1;

    // === BÚSQUEDA Y FILTROS ===
    private string searchQuery = "";
    private FilterType currentFilter = FilterType.All;

    // === NOTIFICACIÓN (SISTEMA DE PILA) ===
    private class ActiveNotification
    {
        public AchievementsMod.AchievementData Achievement;
        public float Timer;
        public float Slide;
    }
    private List<ActiveNotification> activeNotifications = new List<ActiveNotification>();
    private Texture2D notificationBG;

    // === TEXTURAS GENERADAS ===
    private Texture2D texSolid;
    private Texture2D texGradient;
    private Texture2D texBorder;

    private Texture2D texLockClosed;
    private Texture2D texLockOpen;
    private GUIStyle styleTitle, styleDesc, styleButton, styleNotifyTitle, styleNotifyName;
    private GUIStyle styleSearchField, styleFilterButton, styleCredits, styleHeader;

    // === DIMENSIONES ===
    private float WINDOW_WIDTH = 700f;
    private float WINDOW_HEIGHT = 750f;
    private const float MIN_WIDTH = 500f;
    private const float MAX_WIDTH = 1200f;
    private const float MIN_HEIGHT = 500f;
    private const float MAX_HEIGHT = 1000f;
    private const float HEADER_HEIGHT = 120f;
    private const float SEARCH_HEIGHT = 45f;
    private const float FILTER_HEIGHT = 50f;
    private const float FOOTER_HEIGHT = 100f;
    private const float ITEM_HEIGHT = 100f;
    private bool isResizing = false;
    private Vector2 resizeStartPos;
    private Vector2 resizeStartSize;


    void Start()
    {
        windowRect = new Rect(Screen.width / 2 - WINDOW_WIDTH / 2, Screen.height / 2 - WINDOW_HEIGHT / 2, WINDOW_WIDTH, WINDOW_HEIGHT);
        GenerateTextures();
        LoadNotificationBG();
    }

    private void GenerateTextures()
    {
        texSolid = new Texture2D(1, 1);
        texSolid.SetPixel(0, 0, Color.white);
        texSolid.Apply();

        texGradient = new Texture2D(1, 64);
        for (int y = 0; y < 64; y++)
        {
            float t = y / 63f;
            Color c = Color.Lerp(new Color(0.12f, 0.14f, 0.12f, 0.98f), new Color(0.06f, 0.07f, 0.06f, 0.99f), t);
            texGradient.SetPixel(0, y, c);
        }
        texGradient.Apply();

        texBorder = new Texture2D(1, 1);
        texBorder.SetPixel(0, 0, COLOR_BORDER);
        texBorder.Apply();

        // Candado cerrado
        texLockClosed = new Texture2D(32, 32);
        Color[] closedPixels = new Color[32 * 32];
        for (int i = 0; i < closedPixels.Length; i++) closedPixels[i] = Color.clear;
        // Cuerpo del candado
        for (int px = 8; px < 24; px++)
            for (int py = 2; py < 16; py++)
                closedPixels[py * 32 + px] = Color.white;
        // Arco del candado
        for (int px = 10; px < 22; px++)
            for (int py = 14; py < 28; py++)
                if (px < 13 || px > 18 || py > 20)
                    closedPixels[py * 32 + px] = Color.white;
        texLockClosed.SetPixels(closedPixels);
        texLockClosed.Apply();

        // Candado abierto
        texLockOpen = new Texture2D(32, 32);
        Color[] openPixels = new Color[32 * 32];
        for (int i = 0; i < openPixels.Length; i++) openPixels[i] = Color.clear;
        // Cuerpo del candado
        for (int px = 8; px < 24; px++)
            for (int py = 2; py < 16; py++)
                openPixels[py * 32 + px] = Color.white;
        // Arco abierto (desplazado hacia arriba y a la derecha)
        for (int px = 14; px < 26; px++)
            for (int py = 18; py < 30; py++)
                if (px < 17 || px > 22 || py > 24)
                    openPixels[py * 32 + px] = Color.white;
        texLockOpen.SetPixels(openPixels);
        texLockOpen.Apply();
    }

    private void LoadNotificationBG()
    {
        string path = Path.Combine(AchievementsMod.AchievementsPath, "notification.png");
        if (File.Exists(path))
        {
            byte[] data = File.ReadAllBytes(path);
            notificationBG = new Texture2D(400, 100, TextureFormat.RGBA32, false);
            notificationBG.LoadImage(data);
            notificationBG.filterMode = FilterMode.Bilinear;
        }
    }

    private void InitStyles()
    {
        if (styleTitle != null) return;

        styleTitle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 16,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleLeft,
            wordWrap = true,
            richText = true,
            clipping = TextClipping.Clip // Evita que el texto se salga del contenedor
        };

        styleDesc = new GUIStyle(GUI.skin.label)
        {
            fontSize = 12,
            fontStyle = FontStyle.Normal,
            alignment = TextAnchor.UpperLeft,
            wordWrap = true
        };

        styleButton = new GUIStyle(GUI.skin.button)
        {
            fontSize = 14,
            fontStyle = FontStyle.Bold,
            fixedHeight = 40,
            alignment = TextAnchor.MiddleCenter
        };

        styleNotifyTitle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 12,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };

        styleNotifyName = new GUIStyle(GUI.skin.label)
        {
            fontSize = 18,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter,
            richText = true
        };

        styleSearchField = new GUIStyle(GUI.skin.textField)
        {
            fontSize = 14,
            alignment = TextAnchor.MiddleLeft,
            fixedHeight = 32
        };
        styleSearchField.normal.textColor = COLOR_TEXT;
        styleSearchField.focused.textColor = COLOR_TEXT;

        styleFilterButton = new GUIStyle(GUI.skin.button)
        {
            fontSize = 11,
            fontStyle = FontStyle.Normal,
            fixedHeight = 28,
            alignment = TextAnchor.MiddleCenter,
            padding = new RectOffset(8, 8, 4, 4)
        };

        styleCredits = new GUIStyle(GUI.skin.label)
        {
            fontSize = 11,
            fontStyle = FontStyle.Italic,
            alignment = TextAnchor.MiddleCenter
        };

        styleHeader = new GUIStyle(GUI.skin.label)
        {
            fontSize = 28,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter,
            richText = true
        };
    }

    public void TriggerNotify(AchievementsMod.AchievementData ach)
    {
        activeNotifications.Add(new ActiveNotification
        {
            Achievement = ach,
            Timer = 5f,
            Slide = 0f
        });
    }

    void Update()
    {
        if (UnityEngine.Input.GetKeyDown(KeyCode.L))
        {
            visible = !visible;
            IsOpen = visible;
            if (CursorManager.Get() != null) CursorManager.Get().ShowCursor(visible);
        }

        // I solo cambia el idioma cuando la interfaz de logros está abierta.
        // Fuera de ella, la misma tecla queda disponible para destruir drenajes.
        if (visible && UnityEngine.Input.GetKeyDown(KeyCode.I))
        {
            Localization.SetLanguage(Localization.CurrentLanguage == "ES" ? "EN" : "ES");
        }

        if (isResizing)
        {
            if (UnityEngine.Input.GetMouseButton(0))
            {
                Vector2 mousePos = UnityEngine.Input.mousePosition;
                mousePos.y = Screen.height - mousePos.y;
                float newWidth = mousePos.x - windowRect.x + 10;
                float newHeight = mousePos.y - windowRect.y + 10;
                WINDOW_WIDTH = Mathf.Clamp(newWidth, MIN_WIDTH, MAX_WIDTH);
                WINDOW_HEIGHT = Mathf.Clamp(newHeight, MIN_HEIGHT, MAX_HEIGHT);
                windowRect.width = WINDOW_WIDTH;
                windowRect.height = WINDOW_HEIGHT;
            }
            else
            {
                isResizing = false;
            }
        }

        // Procesar lógica de todas las notificaciones activas
        for (int i = activeNotifications.Count - 1; i >= 0; i--)
        {
            var n = activeNotifications[i];
            n.Timer -= Time.deltaTime;
            float targetSlide = (n.Timer > 0.5f) ? 1f : 0f;
            n.Slide = Mathf.Lerp(n.Slide, targetSlide, Time.deltaTime * 6f);
            if (n.Timer <= 0 && n.Slide < 0.05f) activeNotifications.RemoveAt(i);
        }
    }

    void OnDisable()
    {
        IsOpen = false;
    }

    void OnGUI()
    {
        InitStyles();

        if (visible) DrawMainPanel();

        float width = 400;
        float height = 100;
        float spacing = 10;

        for (int i = 0; i < activeNotifications.Count; i++)
        {
            var n = activeNotifications[i];
            float verticalOffset = i * (height + spacing);
            float slideOffset = (1f - n.Slide) * (height + 20);

            Rect nRect = new Rect(
                Screen.width - width - 25,
                Screen.height - height - 25 - verticalOffset + slideOffset,
                width,
                height
            );

            Color diffColor = AchievementsMod.GetDifficultyColor(n.Achievement.Difficulty);

            GUI.Window(302 + i, nRect, (id) => {
                if (notificationBG != null)
                {
                    GUI.DrawTexture(new Rect(0, 0, width, height), notificationBG);
                }
                else
                {
                    GUI.DrawTexture(new Rect(0, 0, width, height), texSolid, ScaleMode.StretchToFill, true, 0, new Color(0.08f, 0.1f, 0.08f, 0.98f), 0, 0);
                    GUI.DrawTexture(new Rect(0, 0, width, 3), texSolid, ScaleMode.StretchToFill, true, 0, diffColor, 0, 0);
                    GUI.DrawTexture(new Rect(0, height - 3, width, 3), texSolid, ScaleMode.StretchToFill, true, 0, diffColor, 0, 0);
                }

                // PopUp Con Iconos
                if (n.Achievement.Icon != null)
                {
                    GUI.color = Color.white;
                    GUI.DrawTexture(new Rect(15, 15, 70, 70), n.Achievement.Icon, ScaleMode.ScaleToFit);
                    GUI.color = Color.white;
                }
                else
                {
                    GUI.DrawTexture(new Rect(25, 30, 40, 40), texLockOpen, ScaleMode.ScaleToFit, true, 0, diffColor, 0, 0);
                }

                GUI.contentColor = COLOR_GOLD;
                GUI.Label(new Rect(85, 10, 280, 22), $"★ {Localization.Get("UNLOCKED")} ★", styleNotifyTitle);

                // AJUSTE DINÁMICO DE FUENTE
                styleNotifyName.fontSize = n.Achievement.Name.Length > 35 ? 13 : (n.Achievement.Name.Length > 20 ? 15 : 18);

                GUI.contentColor = diffColor;
                // Aumentamos la altura del Rect del nombre (de 28 a 45) para permitir multilínea
                GUI.Label(new Rect(85, 32, 290, 45), n.Achievement.Name, styleNotifyName);

                string diffText = $"[{AchievementsMod.GetDifficultyName(n.Achievement.Difficulty)}]";
                GUI.contentColor = COLOR_TEXT_DIM;
                GUI.Label(new Rect(85, 75, 280, 20), diffText, new GUIStyle(GUI.skin.label) { fontSize = 10, alignment = TextAnchor.MiddleLeft });
            }, "");
        }
    }

    private void DrawMainPanel()
    {
        // Fondo oscuro semi-transparente
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), texSolid, ScaleMode.StretchToFill, true, 0, new Color(0, 0, 0, 0.75f), 0, 0);

        // Ventana principal
        GUI.backgroundColor = COLOR_BG_PANEL;
        windowRect = GUI.Window(201, windowRect, DrawWindowContent, "", GUI.skin.window);
    }

    private void DrawWindowContent(int id)
    {
        // ==================== HEADER ====================
        Rect headerRect = new Rect(0, 0, windowRect.width, HEADER_HEIGHT);
        GUI.DrawTexture(headerRect, texSolid, ScaleMode.StretchToFill, true, 0, COLOR_BG_HEADER, 0, 0);

        // Línea de acento superior
        GUI.DrawTexture(new Rect(0, 0, windowRect.width, 3), texSolid, ScaleMode.StretchToFill, true, 0, COLOR_ACCENT, 0, 0);

        // Icono trofeo y título
        GUI.contentColor = COLOR_GOLD;
        GUI.Label(new Rect(0, 15, windowRect.width, 40), $"🏆 {Localization.Get("TITLE")} 🏆", styleHeader);

        // Subtítulo
        GUI.contentColor = COLOR_TEXT_DIM;
        GUI.Label(new Rect(0, 55, windowRect.width, 20), Localization.Get("SUBTITLE"), new GUIStyle(GUI.skin.label) { fontSize = 12, alignment = TextAnchor.MiddleCenter });
        // Créditos
        GUI.contentColor = COLOR_ACCENT;
        GUI.Label(new Rect(0, 75, windowRect.width, 20), Localization.Get("CREDITS"), styleCredits);

        // Contador de logros
        int unlocked = AchievementsMod.Instance.AllAchievements.Count(a => a.Unlocked);
        int total = AchievementsMod.Instance.AllAchievements.Count;
        GUI.contentColor = COLOR_GOLD;
        string counterText = $"{Localization.Get("PROGRESS")}: {unlocked}/{total} ({(total > 0 ? (int)((float)unlocked / total * 100) : 0)}%)";
        GUI.Label(new Rect(0, 95, windowRect.width, 20), counterText, new GUIStyle(GUI.skin.label) { fontSize = 14, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter });

        // Línea divisora
        GUI.DrawTexture(new Rect(20, HEADER_HEIGHT - 2, windowRect.width - 40, 2), texSolid, ScaleMode.StretchToFill, true, 0, COLOR_BORDER, 0, 0);

        // ==================== BÚSQUEDA ====================
        float searchY = HEADER_HEIGHT + 10;
        GUI.DrawTexture(new Rect(15, searchY, windowRect.width - 30, 36), texSolid, ScaleMode.StretchToFill, true, 0, COLOR_SEARCH_BG, 0, 0);

        GUI.contentColor = COLOR_TEXT_DIM;
        GUI.Label(new Rect(25, searchY + 8, 30, 20), "🔍", new GUIStyle(GUI.skin.label) { fontSize = 16 });

        GUI.backgroundColor = Color.clear;
        GUI.contentColor = COLOR_TEXT;
        searchQuery = GUI.TextField(new Rect(55, searchY + 2, windowRect.width - 80, 32), searchQuery, styleSearchField);

        if (string.IsNullOrEmpty(searchQuery))
        {
            GUI.contentColor = COLOR_TEXT_DIM;
            GUI.Label(new Rect(60, searchY + 8, 200, 20), Localization.Get("SEARCH"), new GUIStyle(GUI.skin.label) { fontSize = 13 });
        }

        // ==================== FILTROS ====================
        // Calcular si necesitamos dos filas de filtros
        float availableWidth = windowRect.width - 30;
        bool twoRowFilters = availableWidth < 650;
        float dynamicFilterHeight = twoRowFilters ? 65f : FILTER_HEIGHT;

        float filterY = searchY + SEARCH_HEIGHT + 5;
        DrawFilterButtons(filterY);

        // ==================== LISTA DE LOGROS ====================
        float listY = filterY + dynamicFilterHeight + 5;
        float listHeight = windowRect.height - listY - FOOTER_HEIGHT;

        var filteredAchievements = GetFilteredAchievements();

        Rect scrollArea = new Rect(15, listY, windowRect.width - 30, listHeight);
        Rect viewRect = new Rect(0, 0, scrollArea.width - 20, filteredAchievements.Count * (ITEM_HEIGHT + 8));

        GUI.DrawTexture(scrollArea, texSolid, ScaleMode.StretchToFill, true, 0, new Color(0.05f, 0.06f, 0.05f, 0.5f), 0, 0);

        scrollPos = GUI.BeginScrollView(scrollArea, scrollPos, viewRect, false, true);

        float y = 5;
        for (int i = 0; i < filteredAchievements.Count; i++)
        {
            var ach = filteredAchievements[i];
            DrawAchievementItem(new Rect(5, y, viewRect.width - 15, ITEM_HEIGHT), ach, i);
            y += ITEM_HEIGHT + 8;
        }

        if (filteredAchievements.Count == 0)
        {
            GUI.contentColor = COLOR_TEXT_DIM;
            GUI.Label(new Rect(0, 50, viewRect.width, 30), Localization.Get("NO_RESULTS"), new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 14 });
        }

        GUI.EndScrollView();

        // ==================== FOOTER ====================
        float footerY = windowRect.height - FOOTER_HEIGHT;
        GUI.DrawTexture(new Rect(0, footerY, windowRect.width, FOOTER_HEIGHT), texSolid, ScaleMode.StretchToFill, true, 0, COLOR_BG_HEADER, 0, 0);
        GUI.DrawTexture(new Rect(20, footerY, windowRect.width - 40, 1), texSolid, ScaleMode.StretchToFill, true, 0, COLOR_BORDER, 0, 0);

        // Leyenda de dificultad
        DrawDifficultyLegend(footerY + 10);

        // Botón cerrar
        Rect btnRect = new Rect(windowRect.width / 2 - 100, footerY + 55, 200, 38);
        GUI.backgroundColor = COLOR_BG_ITEM;
        GUI.contentColor = COLOR_TEXT;
        if (GUI.Button(btnRect, Localization.Get("CLOSE"), styleButton))
        {
            visible = false;
            if (CursorManager.Get() != null) CursorManager.Get().ShowCursor(false);
        }

        // Handle de resize (esquina inferior derecha)
        Rect resizeHandle = new Rect(windowRect.width - 20, windowRect.height - 20, 20, 20);
        GUI.DrawTexture(resizeHandle, texSolid, ScaleMode.StretchToFill, true, 0, COLOR_TEXT_DIM, 0, 0);
        GUI.contentColor = COLOR_TEXT;
        GUI.Label(resizeHandle, "⤡", new GUIStyle(GUI.skin.label) { fontSize = 14, alignment = TextAnchor.MiddleCenter });

        // Detectar resize
        if (Event.current.type == EventType.MouseDown && resizeHandle.Contains(Event.current.mousePosition))
        {
            isResizing = true;
            resizeStartPos = Event.current.mousePosition;
            resizeStartSize = new Vector2(windowRect.width, windowRect.height);
            Event.current.Use();
        }

        GUI.DragWindow(new Rect(0, 0, windowRect.width, HEADER_HEIGHT));
    }

    private void DrawFilterButtons(float y)
    {
        string[] filterNames = {
            Localization.Get("FILTER_ALL"),
            Localization.Get("FILTER_UNLOCKED"),
            Localization.Get("FILTER_LOCKED"),
            Localization.Get("FILTER_STEAM"),
            Localization.Get("FILTER_REWARD"),
            Localization.Get("DIFF_EASY"),
            Localization.Get("DIFF_MEDIUM"),
            Localization.Get("DIFF_HARD"),
            Localization.Get("DIFF_IMPOSSIBLE")
        };
        FilterType[] filterTypes = { FilterType.All, FilterType.Unlocked, FilterType.Locked, FilterType.Steam, FilterType.WithReward, FilterType.Easy, FilterType.Medium, FilterType.Hard, FilterType.Impossible };

        // Calcular ancho de cada botón basado en su texto
        float[] buttonWidths = new float[filterNames.Length];
        float totalNeededWidth = 0;
        float spacing = 4;

        for (int i = 0; i < filterNames.Length; i++)
        {
            GUIContent content = new GUIContent(filterNames[i]);
            float textWidth = styleFilterButton.CalcSize(content).x + 16; // padding extra
            buttonWidths[i] = Mathf.Max(textWidth, 50);
            totalNeededWidth += buttonWidths[i];
        }
        totalNeededWidth += (filterNames.Length - 1) * spacing;

        // Si no cabe, usar scroll horizontal o reducir proporcionalmente
        float availableWidth = windowRect.width - 30;
        float scale = availableWidth / totalNeededWidth;
        if (scale > 1f) scale = 1f;

        float x = 15;

        // Si los botones no caben, usar dos filas
        bool twoRows = scale < 0.85f;
        int buttonsPerRow = twoRows ? (filterNames.Length + 1) / 2 : filterNames.Length;
        float rowHeight = 28;

        for (int i = 0; i < filterNames.Length; i++)
        {
            int row = twoRows ? (i / buttonsPerRow) : 0;
            int col = twoRows ? (i % buttonsPerRow) : i;

            if (col == 0 && row > 0) x = 15;

            bool isActive = currentFilter == filterTypes[i];
            Color bgColor = isActive ? COLOR_FILTER_ACTIVE : COLOR_FILTER_INACTIVE;

            if (i >= 5)
            {
                Color diffColor = AchievementsMod.GetDifficultyColor(filterTypes[i] == FilterType.Easy ? AchievementDifficulty.Easy :
                                                                    filterTypes[i] == FilterType.Medium ? AchievementDifficulty.Medium :
                                                                    filterTypes[i] == FilterType.Hard ? AchievementDifficulty.Hard :
                                                                    AchievementDifficulty.Impossible);
                if (isActive)
                    bgColor = new Color(diffColor.r * 0.5f, diffColor.g * 0.5f, diffColor.b * 0.5f, 1f);
            }

            GUI.backgroundColor = bgColor;
            GUI.contentColor = isActive ? COLOR_TEXT : COLOR_TEXT_DIM;

            float btnWidth = twoRows ? (availableWidth - (buttonsPerRow - 1) * spacing) / buttonsPerRow : buttonWidths[i] * scale;
            float btnY = y + row * (rowHeight + 4);

            if (GUI.Button(new Rect(x, btnY, btnWidth, rowHeight), filterNames[i], styleFilterButton))
            {
                currentFilter = filterTypes[i];
                scrollPos = Vector2.zero;
            }

            x += btnWidth + spacing;
        }
    }

    private void DrawDifficultyLegend(float y)
    {
        float centerX = windowRect.width / 2;
        float legendWidth = 400;
        float startX = centerX - legendWidth / 2;
        float itemWidth = 90;
        float spacing = 15;

        GUI.contentColor = COLOR_TEXT_DIM;
        GUI.Label(new Rect(startX - 80, y + 5, 70, 20), Localization.Get("DIFFICULTY") + ":", new GUIStyle(GUI.skin.label) { fontSize = 11, alignment = TextAnchor.MiddleRight });

        string[] names = { Localization.Get("DIFF_EASY"), Localization.Get("DIFF_MEDIUM"), Localization.Get("DIFF_HARD"), Localization.Get("DIFF_IMPOSSIBLE") };
        AchievementDifficulty[] diffs = { AchievementDifficulty.Easy, AchievementDifficulty.Medium, AchievementDifficulty.Hard, AchievementDifficulty.Impossible };

        for (int i = 0; i < names.Length; i++)
        {
            float x = startX + i * (itemWidth + spacing);
            Color color = AchievementsMod.GetDifficultyColor(diffs[i]);

            // Cuadrado de color
            GUI.DrawTexture(new Rect(x, y + 7, 14, 14), texSolid, ScaleMode.StretchToFill, true, 0, color, 0, 0);

            // Texto
            GUI.contentColor = color;
            GUI.Label(new Rect(x + 18, y + 5, 70, 20), names[i], new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold });
        }
    }

    private List<AchievementsMod.AchievementData> GetFilteredAchievements()
    {
        var achievements = AchievementsMod.Instance.AllAchievements.AsEnumerable();

        // Filtro de búsqueda
        if (!string.IsNullOrEmpty(searchQuery))
        {
            string query = searchQuery.ToLower();
            achievements = achievements.Where(a =>
                a.Name.ToLower().Contains(query) ||
                a.Desc.ToLower().Contains(query) ||
                a.ID.ToLower().Contains(query));
        }

        // Filtro de categoría
        switch (currentFilter)
        {
            case FilterType.Unlocked:
                achievements = achievements.Where(a => a.Unlocked);
                break;
            case FilterType.Locked:
                achievements = achievements.Where(a => !a.Unlocked);
                break;
            case FilterType.Steam:
                achievements = achievements.Where(a => a.IsSteamAchievement);
                break;
            case FilterType.WithReward:
                achievements = achievements.Where(a => a.Reward != null && a.Reward.Type != RewardType.None);
                break;
            case FilterType.Easy:
                achievements = achievements.Where(a => a.Difficulty == AchievementDifficulty.Easy);
                break;
            case FilterType.Medium:
                achievements = achievements.Where(a => a.Difficulty == AchievementDifficulty.Medium);
                break;
            case FilterType.Hard:
                achievements = achievements.Where(a => a.Difficulty == AchievementDifficulty.Hard);
                break;
            case FilterType.Impossible:
                achievements = achievements.Where(a => a.Difficulty == AchievementDifficulty.Impossible);
                break;
        }

        return achievements.ToList();
    }

    private void DrawAchievementItem(Rect rect, AchievementsMod.AchievementData ach, int index)
    {
        bool isHovered = rect.Contains(Event.current.mousePosition);
        Color bgColor = isHovered ? COLOR_BG_ITEM_HOVER : COLOR_BG_ITEM;
        Color difficultyColor = AchievementsMod.GetDifficultyColor(ach.Difficulty);

        // Fondo del item
        GUI.DrawTexture(rect, texSolid, ScaleMode.StretchToFill, true, 0, bgColor, 0, 0);

        // Borde izquierdo con color de dificultad
        Color borderColor = ach.Unlocked ? difficultyColor : COLOR_LOCKED;
        GUI.DrawTexture(new Rect(rect.x, rect.y, 5, rect.height), texSolid, ScaleMode.StretchToFill, true, 0, borderColor, 0, 0);

        // Área del icono con fondo
        Rect iconRect = new Rect(rect.x + 15, rect.y + 20, 60, 60);
        Color iconBgColor = ach.Unlocked ? new Color(difficultyColor.r * 0.2f, difficultyColor.g * 0.2f, difficultyColor.b * 0.2f, 0.8f) : new Color(0.12f, 0.12f, 0.12f, 0.9f);
        GUI.DrawTexture(iconRect, texSolid, ScaleMode.StretchToFill, true, 0, iconBgColor, 0, 0);

        // Si tiene icono de Steam, mostrarlo
        if (ach.Icon != null)
        {
            GUI.color = ach.Unlocked ? Color.white : new Color(0.4f, 0.4f, 0.4f, 1f);
            GUI.DrawTexture(iconRect, ach.Icon, ScaleMode.ScaleToFit);
            GUI.color = Color.white;

            // Overlay de candado pequeño en esquina
            Rect lockOverlay = new Rect(iconRect.x + iconRect.width - 20, iconRect.y + iconRect.height - 20, 18, 18);
            Color lockColor = ach.Unlocked ? difficultyColor : COLOR_LOCKED;
            GUI.DrawTexture(lockOverlay, ach.Unlocked ? texLockOpen : texLockClosed, ScaleMode.ScaleToFit, true, 0, lockColor, 0, 0);
        }
        else
        {
            // Sin icono: mostrar candado grande centrado
            Rect lockRect = new Rect(iconRect.x + 14, iconRect.y + 14, 32, 32);
            Color lockColor = ach.Unlocked ? difficultyColor : COLOR_LOCKED;
            GUI.DrawTexture(lockRect, ach.Unlocked ? texLockOpen : texLockClosed, ScaleMode.ScaleToFit, true, 0, lockColor, 0, 0);
        }

        // Contenido de texto
        float textX = rect.x + 90;
        float textWidth = rect.width - 140;

        // --- LÓGICA DE ALTURA DINÁMICA ---
        GUI.contentColor = ach.Unlocked ? difficultyColor : COLOR_LOCKED;

        // Calculamos cuánto espacio real necesita el nombre
        float calculatedNameHeight = styleTitle.CalcHeight(new GUIContent(ach.Name), textWidth - 60);
        float nameHeight = Mathf.Clamp(calculatedNameHeight, 20f, 42f); // Máximo 2 líneas aproximadamente

        GUI.Label(new Rect(textX, rect.y + 10, textWidth - 60, nameHeight), ach.Name, styleTitle);

        string diffBadge = $"[{AchievementsMod.GetDifficultyName(ach.Difficulty)}]";
        GUI.contentColor = ach.Unlocked ? difficultyColor : new Color(difficultyColor.r * 0.5f, difficultyColor.g * 0.5f, difficultyColor.b * 0.5f, 1f);
        GUI.Label(new Rect(textX + textWidth - 100, rect.y + 12, 100, 20), diffBadge, new GUIStyle(GUI.skin.label) { fontSize = 10, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleRight });

        // La descripción comienza donde termina el nombre
        GUI.contentColor = ach.Unlocked ? COLOR_TEXT_DIM : new Color(0.4f, 0.4f, 0.4f, 1f);
        GUI.Label(new Rect(textX, rect.y + 12 + nameHeight, textWidth, ITEM_HEIGHT - nameHeight - 35), ach.Desc, styleDesc);

        // Indicadores inferiores
        float indicatorY = rect.y + rect.height - 22;
        float indicatorX = textX;

        // Indicador de Steam
        if (ach.IsSteamAchievement)
        {
            GUI.contentColor = new Color(0.4f, 0.6f, 0.8f, 1f);
            GUI.Label(new Rect(indicatorX, indicatorY, 80, 18), "🎮 Steam", new GUIStyle(GUI.skin.label) { fontSize = 10 });
            indicatorX += 70;
        }

        // Indicador de recompensa
        if (ach.Reward != null && ach.Reward.Type != RewardType.None)
        {
            string rewardText = ach.Reward.Type == RewardType.HuntingAbility ? $"🏹 {Localization.Get("REWARD_HUNTING_ABILITY")}" : $"🎁 {ach.Reward.ItemID}";
            GUI.contentColor = COLOR_GOLD;
            GUI.Label(new Rect(indicatorX, indicatorY, 120, 18), rewardText, new GUIStyle(GUI.skin.label) { fontSize = 10 });
            indicatorX += 100;
        }

        // Indicador de recompensa
        if (ach.Reward != null && ach.Reward.Type == RewardType.Enlightment)
        {
            string rewardText = ach.Reward.Type == RewardType.Enlightment ? $"🏹 {Localization.Get("REWARD_HEALTH")}" : $"🎁 {ach.Reward.ItemID}";
            GUI.contentColor = COLOR_GOLD;
            GUI.Label(new Rect(indicatorX, indicatorY, 120, 18), rewardText, new GUIStyle(GUI.skin.label) { fontSize = 10 });
            indicatorX += 100;
        }

        // Mod source
        if (ach.ModSource != "RealisticMod")
        {
            GUI.contentColor = COLOR_TEXT_DIM;
            GUI.Label(new Rect(indicatorX, indicatorY, 150, 18), $"📦 {ach.ModSource}", new GUIStyle(GUI.skin.label) { fontSize = 10 });
        }

        // Indicador de desbloqueado (estrella)
        if (ach.Unlocked)
        {
            GUI.contentColor = COLOR_GOLD;
            GUI.Label(new Rect(rect.x + rect.width - 35, rect.y + rect.height / 2 - 15, 30, 30), "★", new GUIStyle(GUI.skin.label) { fontSize = 24, alignment = TextAnchor.MiddleCenter });
        }

        GUI.contentColor = Color.white;
    }
}
