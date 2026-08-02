using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AIs;
using UnityEngine;

public class Ambushes
{
    private HashSet<string> triggeredCells = new HashSet<string>();
    private const float BASE_TRIGGER_TIME = 900f;
    public float villageMessageTimer = 0f;
    public string villageMessage = "";
    public void Check(DecaySpawn decay)
    {

        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);
        string key = lat + "W_" + lon + "S";

        // Revisa emboscadas manuales/pre-planificadas por coordenadas
        PrePlannedAmbushes();

        // Revisa emboscadas aleatorias por estrés de celda
        if (decay.CellStress.ContainsKey(key) && decay.CellStress[key] >= BASE_TRIGGER_TIME && !triggeredCells.Contains(key))
        {
            DetermineAndExecuteAmbush();
            triggeredCells.Add(key);
        }
    }

    // ==== Ejecutar Ambushes ==== //
    #region Ejecutar Ambushes desde Config
    private void ExecuteAmbushesFromConfig()
    {
        // Obtener logro de SpawnPoint
        ExecuteSpawnPoint();
        ExecuteSpawnPointCave();

        // Spawnear logro No Loose Ends
        ExecuteNoLooseEnds();

        // Waraha Villages
        #region Waraha Villages
        ExecuteWarahaNorthVillage();
        ExecuteWarahaSouthVillage40W48S();
        ExecuteWarahaWestVillage48W33S();
        ExecuteWarahaEastVillage36W39S();
        #endregion

        // Waraha Camps
        #region Waraha Camps
        ExecuteSmallWaharaCamp35w20s();
        ExecuteWarahaCamp37W18S();
        ExecuteWarahaCamp39W22S();
        ExecuteWarahaCamp46W17S();
        ExecuteRandomWaharaPatrol34W21S();
        ExecuteRandomAmbush46W39S();
        #endregion

        // Apex Predators (Jaguars, Pumas, Panthers)
        #region Apex Predators
        ExecutePreBlackPanther33w30s();
        ExecuteBlackPantherPreEncounter33w29s();
        ExecuteRandomJaguar53W20S();
        ExecuteRandomJaguar34W23S();
        ExecuteRandomJaguar39W21S();
        ExecuteRandomJaguar39W30S();
        ExecuteRandomJaguar38W33S();
        ExecuteRandomJaguar42W19S();
        ExecuteRandomJaguar43W39S();
        ExecuteRandomJaguar45W41S();
        ExecuteRandomJaguar47w35S();
        ExecuteRandomJaguar48W36S();
        ExecuteRandomJaguar41W47S();
        ExecuteJaguarCaverna39W29S();
        ExecuteTresTristesTigres32w20s();
        ExecuteRandomPuma43W25S();
        ExecuteRandomPuma49W15S();

        #endregion

        // Caiman Territories & Lakes
        #region Caiman Territories & Lakes
        ExecuteCaimans50w16S();
        ExecuteCaimans50w18S();
        ExecuteRandomCaiman33w19s();
        ExecuteCaimanLand39w39s();
        ExecuteCaimanLand2_39w39s();
        ExecuteCaimanLand38w41s();
        ExecuteNewWorldLake38W34S();
        ExecuteNewWorldLake239W35S();
        ExecuteNewWorldLake338W35S();
        ExecuteNewWorldLake438W35S();
        ExecuteNewWorldLake538W35S();
        ExecuteWestLake47W35S();
        ExecuteLaguna51W23S();
        #endregion

        // Caves & Underground
        #region Caves & Underground
        ExecuteElevatorCave();
        ExecuteUnderwaterCave35w29s();
        ExecuteUnderWorldEntrance42W40S();
        ExecuteCave40W39S();
        ExecuteCave48W15S();
        ExecuteRandomCave38w33S();
        ExecuteRandomCave44W33S();
        ExecuteRandomCave45W37S();
        #endregion

        // Wildlife & Uncharted Encounters
        #region Wildlife & Uncharted Encounters
        ExecuteRandomAnimals40W26S();
        ExecuteRandomAnimals38W27S();
        ExecuteRandomAnimals37W26S();
        ExecuteRandomAnimals36W25S();
        ExecuteRandomAnimals34W25S();
        ExecuteSerpientesRandom();
        ExecuteRandomSnakes44W41S();
        ExecuteRandomKid44W27S();
        ExecuteRandomKid53W22S();
        ExecuteLookingMan();
        #endregion

        // Special Locations & POI
        #region Special Locations & POI
        ExecuteDrugFactory();
        ExecuteThePort51W19S();
        ExecuteBoat37W42S();
        ExecuteWilson54W24S();
        ExecuteBlockedRock46W24S();
        ExecuteBambooBridge36w20s();
        ExecuteSubidaLambda42W25S();
        ExecuteLambda2_41W26S();
        ExecuteTroncoALambda2_49W24S();
        ExecuteSmallShelter33w20s();
        ExecutefEntradaNuevoMundo41W29S();
        ExecuteFaithJump43W48S();
        #endregion

        // Random Encounters & Ambushes
        #region Random Camps & Ambushes
        ExecuteRandomCamp43W49S();
        ExecuteRandomCamp2_43W49S();
        ExecuteRandomCamp4_43W49S();
        #endregion 

        // Aldea Yabahuaca
        YabahuacaVillage();

        



        // =============== Logros de Descubrimiento de Mapa =============== //
        #region Logros Descubrimiento de Animales Raros
        // Caimanes Albinos
        ExecuteLegendaryAlbinos();

        // Black Panther Night (32W 29S - Only at Night)
        ExecuteBlackPantherNight();
        #endregion

        #region Logros Exploración
        // Descubrimiento de la Drug Facility
        ExploreDrugFacility();

        // Descubrimiento del Nuevo Mundo
        ExecuteNewWorldEntrance();

        // The New World (41W 29S)
        ExecuteNewWorldEntrance();

        // The Under World (43W 40S)
        ExecuteUnderWorldEntrance();

        // Nowhere Left to Run (Farthest Cave - 43W 49S)
        ExecuteNowhereLeftToRun();

        // Faith Jump (Exact XYZ)
        ExecuteFaithJump();

        // Three Little Thugs (Exact XYZ)
        ExecuteThreeLittleThugs();

        // Bamboo Bridge (36W 20S)
        ExecuteBambooBridge();

        // Matthew 4:5 (Exact XYZ - Devil's Temptation)
        ExecuteMatthew45();


        // Thumbnail
        ExploreThumbnail();

        #endregion
    }


    // ==== Emboscadas sorpresa en ciertas coordenadas ==== //
    private void PrePlannedAmbushes()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        // Evento original 45W30S (inicial)
        if (lat == 45 && lon == 30 && !triggeredCells.Contains("AMBUSH_45W30S"))
        {
            Ambush45W30S(); //
            triggeredCells.Add("AMBUSH_45W30S");
            return;
        }

        // Lógica para ejecutar emboscadas desde archivos .ini / coordenadas fijas
        ExecuteAmbushesFromConfig();
    }

    // ==== Funciones de Emboscadas Sorpresas ==== //
    #region Emboscadas Sorpresas
    private void Ambush45W30S()
    {
        float chance = UnityEngine.Random.value; // Genera un número entre 0 y 1

        if (chance <= 0.40f) // 40% de probabilidad
        {
            // Caso 1: 1 Jaguar
            SpawnGroup(AI.AIID.Jaguar, 1, 4f);
        }
        else if (chance <= 0.80f) // Otro 40% (0.40 a 0.80)
        {
            // Caso 2: 2 Spearman
            SpawnGroup(AI.AIID.Spearman, 2, 3f);
        }
        else // El 20% restante (0.80 a 1.0)
        {
            // Caso 3: 1 Spearman y 1 Jaguar
            SpawnGroup(AI.AIID.Spearman, 1, 3f);
            SpawnGroup(AI.AIID.Jaguar, 1, 4f);
        }

        // DISPARAR EL LOGRO CON RETRASO DE 15 SEGUNDOS
        //RealisticDifficulty.Instance.StartCoroutine(DelayedAmbushAchievement("AMBUSH_SPAWNPOINT", 15f));

        Debug.Log("RealisticMod: [Special] Emboscada 45W-30S ejecutada.");
    }
    #endregion
    // ==== Funciones de Emboscadas Sorpresas ==== //
    #endregion
    // ==== Ejecutar Ambushes ==== //


    // ====================== Emboscadas pre-creadas para aldeas u otros eventos especiales ==================
    #region Creacion de Emboscadas Predefinidas para Logros y Eventos

    // ====================== Spawn Point ==================
    #region Logros SpawnPoint
    private void ExecuteSpawnPoint()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 45 && lon == 32);

        // Si entramos en la zona y aún no se ha activado el proceso
        if (enZonaActivacion && !triggeredCells.Contains("SPAWNPOINT_MESSAGE"))
        {
            // --- SPAWNS DE ENEMIGOS ---

            // BlackCaiman
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(509.9064f, 96.88165f, 1197.183f));

            triggeredCells.Add("SPAWNPOINT_MESSAGE");

            // Lanzamos la secuencia con el delay de 10 segundos
            RealisticDifficulty.Instance.StartCoroutine(DelayedSpawnPointSequence(10f));
            RealisticDifficulty.Instance.StartCoroutine(DelayedAmbushAchievement("STARTTHEGAME", 10f));

        }
    }

    // ==================================================

    private void ExecuteSpawnPointCave()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 45 && lon == 31) || (lat == 46 && lon == 31) || (lat == 46 && lon == 32);

        if (enZonaActivacion && !triggeredCells.Contains("SPAWNPOINTCAVE"))
        {
            // --- SPAWNS DE ENEMIGOS ---

            // Capybaras
            SpawnEnPoint(AI.AIID.Capybara, new Vector3(457.7707f, 113.1851f, 1202.026f));

            // SouthAmericanRattlesnakes
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(465.4571f, 112.0211f, 1201.48f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(468.5617f, 110.8142f, 1198.081f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(469.7044f, 109.9855f, 1189.097f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(493.7699f, 103.6386f, 1215.591f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(486.5754f, 106.9012f, 1221.596f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(485.2955f, 107.4969f, 1232.393f));

            // BrasilianWanderingSpiders
            SpawnEnPoint(AI.AIID.BrasilianWanderingSpider, new Vector3(482.5807f, 107.8169f, 1239.602f));

            triggeredCells.Add("SPAWNPOINTCAVE");
        }
    }

    // ==================================================

    private void ExecuteNoLooseEnds()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaSpawn = (lat == 45 && lon == 30) || (lat == 45 && lon == 31);
        bool enZonaActivacion = (lat == 45 && lon == 30);

        if (enZonaSpawn && !triggeredCells.Contains("NO_LOOSE_ENDS"))
        {
            // --- SPAWNS DE ENEMIGOS ---

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(485.8261f, 107.7221f, 1255.016f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(479.2906f, 107.6019f, 1253.609f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(483.028f, 107.6915f, 1254.754f));

            triggeredCells.Add("NO_LOOSE_ENDS");
        }

        if (enZonaActivacion)
        {
            RealisticDifficulty.Instance.StartCoroutine(DelayedAmbushAchievement("TIEUPLOOSEENDS", 5f));
        }
    }
    #endregion
    // ====================== Spawn Point ==================




    // ====================== Waraha Villages ==================
    #region Waraha Villages
    private void ExecuteWarahaNorthVillage()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 45 && lon == 25) || (lat == 45 && lon == 26) || (lat == 45 && lon == 27) || (lat == 46 && lon == 25) || (lat == 46 && lon == 26) || (lat == 46 && lon == 27);

        if (enZonaActivacion && !triggeredCells.Contains("WARAHA_NORTH_VILLAGE"))
        {
            TriggerVillageWarning("Waraha North Village");


            // --- SPAWNS DE ENEMIGOS ---

            // Thugs
            SpawnEnPoint(AI.AIID.Thug, new Vector3(458.6027f, 106.5022f, 1392.924f));

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(466.4462f, 106.5928f, 1397.088f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(464.5231f, 106.593f, 1403.671f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(464.8778f, 106.5929f, 1406.584f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(467.2175f, 106.5929f, 1405.219f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(471.5855f, 106.6171f, 1402.367f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(468.5673f, 106.5598f, 1411.513f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(465.7728f, 106.5863f, 1412.376f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(459.769f, 106.583f, 1407.118f));

            // Kids
            SpawnEnPoint(AI.AIID.Kid, new Vector3(462.1141f, 106.4661f, 1402.193f));
            SpawnEnPoint(AI.AIID.Kid, new Vector3(470.0916f, 106.5928f, 1407.053f));

            triggeredCells.Add("WARAHA_NORTH_VILLAGE");
            CheckWarahaNightmareProgression("WARAHA_NORTH"); 
            AchievementsMod.Instance.Unlock("WARAHANORTHVILLAGE");
            Debug.Log("RealisticMod: [INI] 'Waraha North Village' activada en coordenadas fijas.");
        }
    }

    // ==================================================
    private void ExecuteWarahaSouthVillage40W48S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 40 && lon == 47) || (lat == 40 && lon == 48) || (lat == 40 && lon == 49) || (lat == 41 && lon == 47) || (lat == 41 && lon == 48) || (lat == 41 && lon == 49);

        if (enZonaActivacion && !triggeredCells.Contains("WARAHASOUTHVILLAGE40W48S"))
        {
            TriggerVillageWarning("Waraha South Village");

            // --- SPAWNS DE ENEMIGOS ---

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(676.4225f, 95.94157f, 599.7812f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(673.4919f, 95.94157f, 599.7401f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(672.3803f, 95.94157f, 599.6664f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(672.8702f, 96.01997f, 597.4459f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(674.4784f, 96.00493f, 596.7034f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(676.2037f, 95.95811f, 596.9244f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(680.7556f, 95.97849f, 598.4f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(682.0843f, 95.96159f, 600.7006f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(683.7275f, 96.09823f, 599.9709f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(685.6665f, 96.23631f, 601.6563f));

            // Hunters
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(684.3032f, 96.09274f, 605.2072f));
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(681.7609f, 96.01996f, 607.2223f));

            // Thugs
            SpawnEnPoint(AI.AIID.Thug, new Vector3(678.1891f, 95.94968f, 609.0325f));
            SpawnEnPoint(AI.AIID.Thug, new Vector3(675.6493f, 95.88027f, 604.7762f));
            SpawnEnPoint(AI.AIID.Thug, new Vector3(682.0549f, 95.9851f, 602.2866f));

            triggeredCells.Add("WARAHASOUTHVILLAGE40W48S");
            CheckWarahaNightmareProgression("WARAHA_SOUTH");
            AchievementsMod.Instance.Unlock("WARAHASOUTHVILLAGE");
            Debug.Log("RealisticMod: [INI] 'WarahaSouthVillage40W48S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteWarahaWestVillage48W33S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 47 && lon == 33) || (lat == 47 && lon == 34) || (lat == 48 && lon == 33) || (lat == 48 && lon == 34) || (lat == 49 && lon == 34);

        if (enZonaActivacion && !triggeredCells.Contains("WARAHAWESTVILLAGE48W33S"))
        {
            TriggerVillageWarning("Waraha West Village");

            // --- SPAWNS DE ENEMIGOS ---

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(383.5432f, 131.6798f, 1131.57f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(382.1594f, 131.6798f, 1132.578f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(381.0394f, 131.6798f, 1132.311f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(380.165f, 131.6798f, 1131f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(380.85f, 131.6798f, 1128.39f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(382.342f, 131.6797f, 1126.217f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(383.5142f, 131.6798f, 1124.65f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(387.9273f, 131.6798f, 1125.76f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(389.7049f, 131.6798f, 1127.108f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(394.1832f, 131.6798f, 1130.148f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(394.9435f, 131.6798f, 1133.972f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(393.7435f, 131.6798f, 1131.849f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(393.8127f, 131.6798f, 1136.796f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(368.9786f, 131.968f, 1153.459f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(372.4359f, 131.876f, 1156.092f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(358.4817f, 131.5779f, 1146.852f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(354.0994f, 131.3017f, 1137.285f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(350.8295f, 131.0085f, 1126.531f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(353.4039f, 129.136f, 1113.966f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(365.292f, 129.4476f, 1116.034f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(367.4919f, 129.2584f, 1113.447f));

            // Hunters
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(394.3815f, 131.6857f, 1134.251f));
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(394.8519f, 131.6798f, 1141.691f));
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(396.5478f, 131.7123f, 1143.698f));
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(395.3519f, 131.8658f, 1146.125f));
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(394.2438f, 131.44f, 1147.947f));
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(388.9462f, 131.5056f, 1149.118f));
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(385.4001f, 131.3607f, 1149.47f));
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(383.2276f, 131.3476f, 1149.204f));
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(380.2717f, 131.3599f, 1146.497f));

            // Thugs
            SpawnEnPoint(AI.AIID.Thug, new Vector3(381.6527f, 131.9696f, 1142.51f));
            SpawnEnPoint(AI.AIID.Thug, new Vector3(380.7034f, 131.9159f, 1124.778f));
            SpawnEnPoint(AI.AIID.Thug, new Vector3(392.0658f, 131.81f, 1120.112f));
            SpawnEnPoint(AI.AIID.Thug, new Vector3(389.8745f, 131.6798f, 1135.741f));
            SpawnEnPoint(AI.AIID.Thug, new Vector3(381.59f, 131.7535f, 1141.779f));
            SpawnEnPoint(AI.AIID.Thug, new Vector3(370.1692f, 132.0809f, 1154.924f));
            SpawnEnPoint(AI.AIID.Thug, new Vector3(365.3708f, 129.2804f, 1114.487f));

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(371.774f, 129.2469f, 1103.303f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(365.8165f, 128.4508f, 1110.967f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(376.0719f, 131.5673f, 1127.553f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(387.269f, 131.6798f, 1127.522f));

            // Kids
            SpawnEnPoint(AI.AIID.Kid, new Vector3(391.1764f, 131.6798f, 1129.019f));
            SpawnEnPoint(AI.AIID.Kid, new Vector3(392.1035f, 131.6798f, 1132.886f));
            SpawnEnPoint(AI.AIID.Kid, new Vector3(388.1446f, 131.6798f, 1139.653f));
            SpawnEnPoint(AI.AIID.Kid, new Vector3(382.4851f, 131.6798f, 1140.139f));
            SpawnEnPoint(AI.AIID.Kid, new Vector3(377.6828f, 131.6799f, 1136.427f));

            triggeredCells.Add("WARAHAWESTVILLAGE48W33S");
            CheckWarahaNightmareProgression("WARAHA_WEST");
            AchievementsMod.Instance.Unlock("WARAHAWESTVILLAGE");
            Debug.Log("RealisticMod: [INI] 'WarahaWestVillage48W33S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteWarahaEastVillage36W39S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 36 && lon == 38) || (lat == 36 && lon == 39) || (lat == 36 && lon == 40) || (lat == 37 && lon == 38) || (lat == 37 && lon == 39);

        if (enZonaActivacion && !triggeredCells.Contains("WARAHAEASTVILLAGE36W39S"))
        {
            TriggerVillageWarning("Waraha East Village");

            // --- SPAWNS DE ENEMIGOS ---

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(848.0396f, 100.9017f, 930.7023f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(847.4248f, 101.2383f, 944.2527f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(846.2998f, 101.5173f, 946.3601f));

            // Kids
            SpawnEnPoint(AI.AIID.Kid, new Vector3(852.1478f, 101.2003f, 937.5132f));

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(850.3723f, 101.1161f, 942.926f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(853.873f, 101.185f, 943.6116f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(853.8228f, 101.2809f, 945.382f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(856.5887f, 101.2208f, 942.8912f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(860.7765f, 101.2253f, 942.2468f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(864.5143f, 101.2748f, 942.1548f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(865.8096f, 101.2372f, 939.6021f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(865.3445f, 101.0939f, 936.0427f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(867.0905f, 101.1085f, 933.009f));

            // Hunters
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(864.1771f, 101.0688f, 931.8284f));
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(862.3701f, 101.0672f, 929.7316f));
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(858.4012f, 101.0922f, 930.7225f));
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(854.1489f, 101.1157f, 931.5817f));

            // Thugs
            SpawnEnPoint(AI.AIID.Thug, new Vector3(849.2949f, 100.7824f, 929.955f));
            SpawnEnPoint(AI.AIID.Thug, new Vector3(858.0676f, 100.63f, 924.4205f));
            SpawnEnPoint(AI.AIID.Thug, new Vector3(862.4351f, 101.1443f, 941.4002f));

            triggeredCells.Add("WARAHAEASTVILLAGE36W39S");
            CheckWarahaNightmareProgression("WARAHA_EAST");
            AchievementsMod.Instance.Unlock("WARAHAEASTVILLAGE");
            Debug.Log("RealisticMod: [INI] 'WarahaEastVillage36W39S' activada en coordenadas fijas.");
        }
    }

    private void CheckWarahaNightmareProgression(string villageId)
    {
        // 1. Registro de progreso en la sesión actual
        if (!RealisticDifficulty.Instance.sessionData.villagesVisited.Contains(villageId))
        {
            RealisticDifficulty.Instance.sessionData.villagesVisited.Add(villageId);

            // 2. Si ya visitó las 4 aldeas, desbloquear logro global
            if (RealisticDifficulty.Instance.sessionData.villagesVisited.Count >= 4)
            {
                AchievementsMod.Instance.Unlock("WARAHADESTRUCTOR");
            }
        }
    }
    #endregion
    // ====================== Waraha Villages ==================




    // ====================== Villages ==================
    #region Villages
    private void YabahuacaVillage()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        // Definimos las celdas GPS que activan esta emboscada según el .ini
        bool enZonaActivacion = (lat == 31 && lon == 36) || (lat == 32 && lon == 36) ||
                                (lat == 32 && lon == 35) || (lat == 31 && lon == 35) ||
                                (lat == 30 && lon == 35) || (lat == 30 && lon == 36) ||
                                (lat == 31 && lon == 37) || (lat == 32 && lon == 34);

        if (enZonaActivacion && !triggeredCells.Contains("YABAHUACA_VILLAGE"))
        {
            // --- SPAWNS DE ENEMIGOS (DATOS EXACTOS DEL .INI) ---
            // Mostramos la advertencia en pantalla
            TriggerVillageWarning("Yabahuaca Village");

            // Thugs
            SpawnEnPoint(AI.AIID.Thug, new Vector3(1050.559f, 92.81874f, 1057.16f));
            SpawnEnPoint(AI.AIID.Thug, new Vector3(1053.669f, 92.79807f, 1051.727f));

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(1062.976f, 92.79807f, 1055.162f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(1064.458f, 92.79807f, 1057.374f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(1070.653f, 93.36092f, 1060.96f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(1070.118f, 93.43896f, 1064.514f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(1078.019f, 92.85275f, 1060.123f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(1076.905f, 92.87504f, 1066.698f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(1073.153f, 92.80418f, 1076.665f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(1075.633f, 92.83541f, 1076.326f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(1066.513f, 92.79805f, 1075.552f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(1062.112f, 92.90819f, 1072.814f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(1055.317f, 92.79807f, 1067.901f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(1055.7f, 92.79807f, 1071.895f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(1053.476f, 92.80711f, 1062.51f));

            // Kids / Especiales
            SpawnEnPoint(AI.AIID.Kid, new Vector3(1065.798f, 92.88203f, 1065.619f));

            triggeredCells.Add("YABAHUACA_VILLAGE");
            Debug.Log("RealisticMod: [INI] 'Nueva Emboscada' activada en coordenadas fijas.");
        }
    }

    #endregion
    // ====================== Villages ==================


    // ====================== Shuffle of Functions ====================== 
    #region Shuffle of Functions
    private void ExecuteBlockedRock46W24S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 45 && lon == 24) || (lat == 46 && lon == 24);

        if (enZonaActivacion && !triggeredCells.Contains("BLOCKEDROCK46W24S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // SouthAmericanRattlesnakes
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(461.6818f, 110.7434f, 1480.151f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(449.3796f, 112.0523f, 1486.082f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(449.4982f, 111.8692f, 1490f));

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(452.8584f, 111.7088f, 1488.063f));

            // Hunters
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(451.1308f, 111.7776f, 1485.728f));

            // Kids
            SpawnEnPoint(AI.AIID.Kid, new Vector3(447.666f, 111.8862f, 1489.343f));

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(499.3079f, 112.9558f, 1464.691f));

            triggeredCells.Add("BLOCKEDROCK46W24S");
            Debug.Log("RealisticMod: [INI] 'BlockedRock46W24S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteWarahaCamp37W18S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 37 && lon == 18) || (lat == 37 && lon == 19) || (lat == 38 && lon == 17) || (lat == 38 && lon == 18) || (lat == 38 && lon == 19);

        if (enZonaActivacion && !triggeredCells.Contains("WARAHACAMP37W18S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Hunters
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(801.2148f, 128.9406f, 1672.856f));
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(815.1171f, 132.8091f, 1682.056f));

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(811.9297f, 132.8091f, 1690.392f));

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(800.9031f, 129.9038f, 1683.279f));

            triggeredCells.Add("WARAHACAMP37W18S");
            Debug.Log("RealisticMod: [INI] 'WarahaCamp37W18S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomJaguar39W21S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 39 && lon == 21);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMJAGUAR39W21S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(720.6515f, 123.7123f, 1598.425f));

            triggeredCells.Add("RANDOMJAGUAR39W21S");
            Debug.Log("RealisticMod: [INI] 'RandomJaguar39W21S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteWarahaCamp39W22S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 38 && lon == 22) || (lat == 39 && lon == 21) || (lat == 39 && lon == 22) || (lat == 39 && lon == 23);

        if (enZonaActivacion && !triggeredCells.Contains("WARAHACAMP39W22S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(749.8598f, 135.6963f, 1557.12f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(743.3173f, 135.6169f, 1549.759f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(738.3096f, 135.3779f, 1552.801f));

            // Hunters
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(736.3279f, 135.3419f, 1545.621f));

            triggeredCells.Add("WARAHACAMP39W22S");
            Debug.Log("RealisticMod: [INI] 'WarahaCamp39W22S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteElevatorCave()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 40 && lon == 18) || (lat == 40 && lon == 19);

        if (enZonaActivacion && !triggeredCells.Contains("ELEVATORCAVE"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(687.4401f, 115.2355f, 1692.94f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(684.8138f, 115.5354f, 1691.829f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(692.7563f, 113.0935f, 1704.625f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(693.1036f, 113.132f, 1707.207f));

            // Hunters
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(682.8202f, 113.082f, 1703.175f));

            triggeredCells.Add("ELEVATORCAVE");
            Debug.Log("RealisticMod: [INI] 'ElevatorCave' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomJaguar42W19S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 42 && lon == 18) || (lat == 42 && lon == 19) || (lat == 43 && lon == 19);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMJAGUAR42W19S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Pumas
            SpawnEnPoint(AI.AIID.Puma, new Vector3(586.9777f, 138.6987f, 1676.908f));

            // SouthAmericanRattlesnakes
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(596.9791f, 134.9943f, 1675.073f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(602.1881f, 137.0665f, 1678.529f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(613.7655f, 136.6104f, 1684.405f));

            triggeredCells.Add("RANDOMJAGUAR42W19S");
            Debug.Log("RealisticMod: [INI] 'RandomJaguar42W19S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteWarahaCamp46W17S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 46 && lon == 18) || (lat == 47 && lon == 16) || (lat == 47 && lon == 17) || (lat == 47 && lon == 18) || (lat == 48 && lon == 18);

        if (enZonaActivacion && !triggeredCells.Contains("WARAHACAMP46W17S"))
        {
            // --- SPAWNS DE ENEMIGOS ---

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(417.2959f, 104.0903f, 1723.202f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(420.4124f, 104.0951f, 1723.337f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(409.5634f, 103.6079f, 1720.444f));

            // Kids
            SpawnEnPoint(AI.AIID.Kid, new Vector3(414.2734f, 104.0902f, 1722.431f));
            SpawnEnPoint(AI.AIID.Kid, new Vector3(417.1956f, 104.0903f, 1724.512f));

            triggeredCells.Add("WARAHACAMP46W17S");
            Debug.Log("RealisticMod: [INI] 'WarahaCamp46W17S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteCave48W15S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 47 && lon == 17) || (lat == 48 && lon == 14) || (lat == 48 && lon == 15) || (lat == 48 && lon == 16) || (lat == 48 && lon == 17);

        if (enZonaActivacion && !triggeredCells.Contains("CAVE48W15S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // SouthAmericanRattlesnakes
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(385.375f, 91.2438f, 1761.844f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(379.2534f, 89.98344f, 1767.537f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(373.3792f, 89.90974f, 1773.995f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(372.1095f, 90.23432f, 1782.211f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(391.9546f, 85.87733f, 1782.469f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(381.0763f, 86.12727f, 1793.281f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(386.4179f, 88.1275f, 1810.41f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(388.0569f, 88.1591f, 1811.554f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(388.5988f, 88.64739f, 1822.025f));

            // GoliathBirdEaters
            SpawnEnPoint(AI.AIID.GoliathBirdEater, new Vector3(368.129f, 90.10191f, 1784.537f));
            SpawnEnPoint(AI.AIID.GoliathBirdEater, new Vector3(373.5233f, 87.78915f, 1789.633f));
            SpawnEnPoint(AI.AIID.GoliathBirdEater, new Vector3(380.5423f, 85.76183f, 1784.505f));

            // BrasilianWanderingSpiders
            SpawnEnPoint(AI.AIID.BrasilianWanderingSpider, new Vector3(390.5862f, 85.75453f, 1781.839f));
            SpawnEnPoint(AI.AIID.BrasilianWanderingSpider, new Vector3(385.2163f, 86.7568f, 1796.595f));
            SpawnEnPoint(AI.AIID.BrasilianWanderingSpider, new Vector3(386.2978f, 86.73038f, 1805.749f));

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(385.4497f, 89.65454f, 1831.528f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(386.5152f, 89.65454f, 1834.715f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(390.1884f, 89.65454f, 1830.867f));

            triggeredCells.Add("CAVE48W15S");
            Debug.Log("RealisticMod: [INI] 'Cave48W15S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomPuma49W15S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 49 && lon == 15);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMPUMA49W15S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Pumas
            SpawnEnPoint(AI.AIID.Puma, new Vector3(318.6334f, 93.98001f, 1797.36f));

            triggeredCells.Add("RANDOMPUMA49W15S");
            Debug.Log("RealisticMod: [INI] 'RandomPuma49W15S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteCaimans50w16S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 50 && lon == 16) || (lat == 50 && lon == 17);

        if (enZonaActivacion && !triggeredCells.Contains("CAIMANS50W16S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // BlackCaimans
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(271.7043f, 87.39705f, 1775.986f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(275.7852f, 86.76038f, 1761.964f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(277.6316f, 86.76012f, 1754.02f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(285.4639f, 86.76012f, 1751.292f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(287.2516f, 86.76011f, 1743.886f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(287.892f, 86.76449f, 1734.032f));

            triggeredCells.Add("CAIMANS50W16S");
            Debug.Log("RealisticMod: [INI] 'Caimans50w16S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteCaimans50w18S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 50 && lon == 18) || (lat == 51 && lon == 18) || (lat == 51 && lon == 19);

        if (enZonaActivacion && !triggeredCells.Contains("CAIMANS50W18S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // BlackCaimans
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(286.0696f, 86.77885f, 1701.105f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(274.6577f, 86.76005f, 1701.773f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(263.0518f, 87.48212f, 1696.379f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(247.0711f, 86.85472f, 1692.879f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(229.3159f, 86.82197f, 1684.669f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(233.438f, 86.76014f, 1675.686f));

            triggeredCells.Add("CAIMANS50W18S");
            Debug.Log("RealisticMod: [INI] 'Caimans50w18S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteThePort51W19S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 50 && lon == 19) || (lat == 50 && lon == 20) || (lat == 51 && lon == 18) || (lat == 51 && lon == 19) || (lat == 51 && lon == 20) || (lat == 52 && lon == 19) || (lat == 52 && lon == 20);

        if (enZonaActivacion && !triggeredCells.Contains("THEPORT51W19S"))
        {
            TriggerVillageWarning("The Port");

            // --- SPAWNS DE ENEMIGOS ---

            // BlackCaimans
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(248.0923f, 88.68971f, 1663.84f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(263.0518f, 87.48212f, 1696.379f));

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(244.2171f, 90.10291f, 1657.714f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(241.8726f, 90.22895f, 1657.282f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(239.06f, 90.18451f, 1657.401f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(242.1776f, 91.5941f, 1652.028f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(247.3537f, 91.56402f, 1652.245f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(247.8244f, 90.92532f, 1670.538f));

            // Hunters
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(248.5719f, 91.4992f, 1662.961f));

            // Kids
            SpawnEnPoint(AI.AIID.Kid, new Vector3(240.3365f, 88.95781f, 1662.395f));

            triggeredCells.Add("THEPORT51W19S");
            Debug.Log("RealisticMod: [INI] 'ThePort51W19S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomJaguar53W20S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 53 && lon == 20);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMJAGUAR53W20S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(162.7103f, 92.29538f, 1644.629f));

            triggeredCells.Add("RANDOMJAGUAR53W20S");
            Debug.Log("RealisticMod: [INI] 'RandomJaguar53W20S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomKid53W22S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 53 && lon == 22);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMKID53W22S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Kids
            SpawnEnPoint(AI.AIID.Kid, new Vector3(167.3677f, 93.10324f, 1559.662f));

            triggeredCells.Add("RANDOMKID53W22S");
            Debug.Log("RealisticMod: [INI] 'RandomKid53W22S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteWilson54W24S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 54 && lon == 25) || (lat == 54 && lon == 26) || (lat == 54 && lon == 27) || (lat == 55 && lon == 26) || (lat == 55 && lon == 27);

        if (enZonaActivacion && !triggeredCells.Contains("WILSON54W24S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // BlackCaimans
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(115.9234f, 89.62969f, 1401.493f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(105.7686f, 88.60709f, 1384.011f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(102.4654f, 87.75688f, 1385.318f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(99.14457f, 87.07523f, 1391.072f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(105.5475f, 87.50521f, 1396.781f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(111.83f, 89.55698f, 1382.978f));

            // SouthAmericanRattlesnakes
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(126.4497f, 93.09137f, 1401.084f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(135.7704f, 93.82643f, 1411.855f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(137.1495f, 93.84937f, 1415.162f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(136.2612f, 93.09106f, 1419.371f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(138.3367f, 92.8919f, 1423.711f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(135.4063f, 91.21598f, 1424.788f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(120.6425f, 88.59601f, 1422.133f));

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(113.3342f, 88.36008f, 1409.58f));

            triggeredCells.Add("WILSON54W24S");
            Debug.Log("RealisticMod: [INI] 'Wilson54W24S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteLaguna51W23S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 50 && lon == 23) || (lat == 50 && lon == 24) || (lat == 50 && lon == 25) || (lat == 51 && lon == 23) || (lat == 51 && lon == 24) || (lat == 51 && lon == 25);

        if (enZonaActivacion && !triggeredCells.Contains("LAGUNA51W23S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // BlackCaimans
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(258.7171f, 94.14417f, 1489.415f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(266.918f, 94.04937f, 1489.339f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(258.9988f, 93.8885f, 1477.148f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(261.8871f, 93.25966f, 1472.183f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(266.2733f, 93.25025f, 1472.423f));

            // SouthAmericanRattlesnakes
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(262.7395f, 95.09219f, 1483.438f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(253.5139f, 95.70763f, 1479.099f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(254.2348f, 95.90763f, 1476.935f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(276.9836f, 97.66703f, 1478.934f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(274.4637f, 97.05744f, 1478.863f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(275.7128f, 96.58246f, 1472.806f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(287.3814f, 102.3767f, 1474.913f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(292.0076f, 102.3055f, 1489.031f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(282.2997f, 101.8722f, 1502.755f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(279.3064f, 100.7924f, 1501.457f));

            // Kids
            SpawnEnPoint(AI.AIID.Kid, new Vector3(261.0209f, 97.81941f, 1484.347f));

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(273.3635f, 97.01015f, 1489.035f));

            triggeredCells.Add("LAGUNA51W23S");
            Debug.Log("RealisticMod: [INI] 'Laguna51W23S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteDrugFactory()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 49 && lon == 25) || (lat == 49 && lon == 26) || (lat == 49 && lon == 27) || (lat == 49 && lon == 28) || (lat == 50 && lon == 26) || (lat == 50 && lon == 27) || (lat == 50 && lon == 28) || (lat == 51 && lon == 26) || (lat == 51 && lon == 27) || (lat == 51 && lon == 28);

        if (enZonaActivacion && !triggeredCells.Contains("DRUGFACTORY"))
        {
            TriggerVillageWarning("Drug Factory");

            // --- SPAWNS DE ENEMIGOS ---

            // SouthAmericanRattlesnakes
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(280.2671f, 101.2413f, 1385.148f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(279.0745f, 101.1867f, 1389.199f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(283.1913f, 100.7039f, 1391.345f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(287.622f, 100.6283f, 1392.566f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(289.1335f, 101.1903f, 1398.234f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(289.869f, 101.2188f, 1399.828f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(290.5406f, 101.3402f, 1401.342f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(286.4778f, 101.1188f, 1408.073f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(292.9958f, 101.1699f, 1411.255f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(293.4831f, 101.9033f, 1400.636f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(311.1431f, 101.0993f, 1377.07f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(312.0078f, 101.0889f, 1375.023f));

            // BlackCaimans
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(293.8541f, 100.9084f, 1385.756f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(283.787f, 100.6828f, 1390.601f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(299.277f, 101.9577f, 1396.215f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(307.1613f, 100.7942f, 1387.69f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(312.7343f, 100.809f, 1384.915f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(311.3337f, 101.1392f, 1381.153f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(316.4237f, 100.7942f, 1372.489f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(313.3435f, 101.097f, 1368.135f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(309.4467f, 100.7942f, 1364.045f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(311.0493f, 101.093f, 1358.093f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(313.0847f, 100.8247f, 1353.593f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(314.4431f, 100.7942f, 1348.126f));

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(305.1954f, 101.1201f, 1356.081f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(279.8003f, 108.2965f, 1367.454f));

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(302.7286f, 103.8735f, 1360.726f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(304.1987f, 103.8559f, 1366.232f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(296.6986f, 105.8295f, 1368.883f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(292.273f, 107.2264f, 1363.474f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(285.1505f, 107.0471f, 1369.39f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(276.6347f, 106.563f, 1371.914f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(275.042f, 106.5699f, 1370.248f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(273.81f, 106.563f, 1368.724f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(274.2773f, 106.6926f, 1367.303f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(278.3883f, 107.0217f, 1360.245f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(283.3027f, 107.5942f, 1357.227f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(287.3426f, 107.1153f, 1355.009f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(291.3723f, 108.2804f, 1355.373f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(292.5624f, 107.5434f, 1350.19f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(283.34f, 108.3923f, 1364.349f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(275.5676f, 108.5777f, 1352.281f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(278.9196f, 108.5899f, 1349.394f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(279.0604f, 108.7651f, 1353.674f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(277.6218f, 108.7211f, 1354.957f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(263.08f, 105.0992f, 1358.938f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(265.1992f, 107.1051f, 1343.088f));

            // Thugs
            SpawnEnPoint(AI.AIID.Thug, new Vector3(290.9829f, 102.8164f, 1376.663f));

            // Kids
            SpawnEnPoint(AI.AIID.Kid, new Vector3(280.5326f, 107.222f, 1356.747f));
            SpawnEnPoint(AI.AIID.Kid, new Vector3(285.9441f, 107.2939f, 1349.151f));
            SpawnEnPoint(AI.AIID.Kid, new Vector3(286.3102f, 107.2624f, 1347.401f));
            SpawnEnPoint(AI.AIID.Kid, new Vector3(283.4862f, 108.083f, 1343.714f));

            triggeredCells.Add("DRUGFACTORY");
            Debug.Log("RealisticMod: [INI] 'DrugFactory' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteTroncoALambda2_49W24S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 47 && lon == 24) || (lat == 48 && lon == 24) || (lat == 49 && lon == 24);

        if (enZonaActivacion && !triggeredCells.Contains("TRONCOALAMBDA2-49W24S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // BlackCaimans
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(368.894f, 99.05502f, 1483.67f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(374.9376f, 99.65134f, 1481.557f));

            // SouthAmericanRattlesnakes
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(376.3802f, 100.5693f, 1477.028f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(378.3486f, 100.4414f, 1483.694f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(370.1214f, 100.2024f, 1489.801f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(376.1684f, 101.2967f, 1490.077f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(395.5824f, 103.8461f, 1495.274f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(397.2355f, 103.8461f, 1491.258f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(400.584f, 103.8461f, 1492.202f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(400.0424f, 103.9526f, 1496.191f));

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(380.9957f, 99.17662f, 1494.755f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(377.8696f, 99.17619f, 1493.897f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(391.9904f, 104.6285f, 1492.866f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(387.1971f, 103.2681f, 1491.082f));

            triggeredCells.Add("TRONCOALAMBDA2-49W24S");
            Debug.Log("RealisticMod: [INI] 'TroncoALambda2-49W24S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomKid44W27S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 44 && lon == 27);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMKID44W27S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Kids
            SpawnEnPoint(AI.AIID.Kid, new Vector3(529.6782f, 106.0853f, 1383.235f));

            triggeredCells.Add("RANDOMKID44W27S");
            Debug.Log("RealisticMod: [INI] 'RandomKid44W27S' activada en coordenadas fijas.");
        }
    }

    // ==================================================
    private void ExecuteRandomPuma43W25S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 43 && lon == 25);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMPUMA43W25S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Pumas
            SpawnEnPoint(AI.AIID.Puma, new Vector3(564.0818f, 118.9542f, 1437.858f));

            triggeredCells.Add("RANDOMPUMA43W25S");
            Debug.Log("RealisticMod: [INI] 'RandomPuma43W25S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteSubidaLambda42W25S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 42 && lon == 25) || (lat == 42 && lon == 26);

        if (enZonaActivacion && !triggeredCells.Contains("SUBIDALAMBDA42W25S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(626.6398f, 132.6677f, 1428.486f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(630.1263f, 132.687f, 1431.089f));

            // Thugs
            SpawnEnPoint(AI.AIID.Thug, new Vector3(635.0868f, 133.4421f, 1428.417f));

            // Hunters
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(624.5262f, 132.4893f, 1424.497f));
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(631.4444f, 132.9018f, 1437.099f));

            triggeredCells.Add("SUBIDALAMBDA42W25S");
            Debug.Log("RealisticMod: [INI] 'SubidaLambda42W25S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteLambda2_41W26S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 40 && lon == 26) || (lat == 40 && lon == 27) || (lat == 41 && lon == 25) || (lat == 41 && lon == 26);

        if (enZonaActivacion && !triggeredCells.Contains("LAMBDA2-41W26S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // SouthAmericanRattlesnakes
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(647.0447f, 139.2094f, 1418.996f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(650.815f, 139.4982f, 1420.177f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(646.8297f, 139.9201f, 1425.461f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(641.5646f, 139.9801f, 1428.673f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(650.9568f, 138.3209f, 1415.892f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(655.016f, 139.13f, 1418.155f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(658.3518f, 137.9885f, 1414.429f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(688.0951f, 145.0283f, 1388.571f));

            // Kids
            SpawnEnPoint(AI.AIID.Kid, new Vector3(649.5964f, 139.4389f, 1420.504f));
            SpawnEnPoint(AI.AIID.Kid, new Vector3(659.009f, 138.2655f, 1404.754f));
            SpawnEnPoint(AI.AIID.Kid, new Vector3(659.4254f, 137.5091f, 1402.661f));

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(657.3103f, 137.6594f, 1412.802f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(655.5844f, 137.5091f, 1407.971f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(655.1076f, 137.5091f, 1404.299f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(658.6403f, 137.5091f, 1401.372f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(662.9679f, 137.5091f, 1401.298f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(665.6797f, 137.5643f, 1405.721f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(664.3251f, 137.5091f, 1408.849f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(659.7264f, 137.5091f, 1410.132f));

            // Hunters
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(658.5748f, 137.5091f, 1406.729f));

            // Pumas
            SpawnEnPoint(AI.AIID.Puma, new Vector3(682.569f, 143.3533f, 1397.541f));

            triggeredCells.Add("LAMBDA2-41W26S");
            Debug.Log("RealisticMod: [INI] 'Lambda2-41W26S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomAnimals40W26S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 40 && lon == 26) || (lat == 40 && lon == 27) || (lat == 41 && lon == 27);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMANIMALS40W26S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // SouthAmericanRattlesnakes
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(687.603f, 145.0096f, 1389.207f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(691.2736f, 144.0623f, 1390.556f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(690.9797f, 143.7657f, 1381.987f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(701.5499f, 144.4221f, 1383.789f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(701.4208f, 147.1579f, 1370.98f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(678.1763f, 146.4773f, 1363.667f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(676.7257f, 146.8201f, 1360.511f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(669.675f, 145.8454f, 1364.406f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(664.3804f, 144.0504f, 1370.111f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(659.1679f, 141.7493f, 1383.122f));

            // Tapirs
            SpawnEnPoint(AI.AIID.Tapir, new Vector3(706.5899f, 148.6695f, 1373.11f));

            // Pumas
            SpawnEnPoint(AI.AIID.Puma, new Vector3(687.7634f, 147.0473f, 1363.152f));

            triggeredCells.Add("RANDOMANIMALS40W26S");
            Debug.Log("RealisticMod: [INI] 'RandomAnimals40W26S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomAnimals38W27S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 37 && lon == 27) || (lat == 38 && lon == 26) || (lat == 38 && lon == 27);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMANIMALS38W27S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // SouthAmericanRattlesnakes
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(764.718f, 148.3435f, 1382.3f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(770.5079f, 147.7624f, 1386.103f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(777.1653f, 147.7357f, 1388.954f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(791.5493f, 148.4903f, 1385.37f));

            // BrasilianWanderingSpiders
            SpawnEnPoint(AI.AIID.BrasilianWanderingSpider, new Vector3(771.9988f, 147.4353f, 1389.987f));

            // GoliathBirdEaters
            SpawnEnPoint(AI.AIID.GoliathBirdEater, new Vector3(774.3217f, 147.8962f, 1391.463f));
            SpawnEnPoint(AI.AIID.GoliathBirdEater, new Vector3(799.6814f, 150.9808f, 1383.24f));

            // Mouses
            SpawnEnPoint(AI.AIID.Mouse, new Vector3(803.8145f, 151.5481f, 1386.96f));
            SpawnEnPoint(AI.AIID.Mouse, new Vector3(805.9228f, 151.2046f, 1383.385f));

            triggeredCells.Add("RANDOMANIMALS38W27S");
            Debug.Log("RealisticMod: [INI] 'RandomAnimals38W27S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomAnimals37W26S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 36 && lon == 26) || (lat == 37 && lon == 26);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMANIMALS37W26S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(827.6024f, 141.2412f, 1394.45f));

            // BlackCaimans
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(840.1669f, 134.8908f, 1403.706f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(839.8051f, 134.6433f, 1408.115f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(842.1458f, 134.8656f, 1414.911f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(858.5753f, 133.8588f, 1420.553f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(864.5445f, 133.2759f, 1422.905f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(868.2085f, 133.2718f, 1422.443f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(869.8351f, 133.2716f, 1416.358f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(869.8505f, 133.2716f, 1407.388f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(868.3995f, 133.2716f, 1399.578f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(864.0786f, 133.2716f, 1397.022f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(857.7214f, 133.2716f, 1401.688f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(849.714f, 133.9241f, 1404.901f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(838.3466f, 136.683f, 1399.747f));

            triggeredCells.Add("RANDOMANIMALS37W26S");
            Debug.Log("RealisticMod: [INI] 'RandomAnimals37W26S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomAnimals36W25S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 35 && lon == 25) || (lat == 36 && lon == 24) || (lat == 36 && lon == 25) || (lat == 37 && lon == 25);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMANIMALS36W25S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // BlackCaimans
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(855.7541f, 134.6671f, 1444.495f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(855.2065f, 139.608f, 1464.944f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(861.1874f, 136.319f, 1457.333f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(857.3933f, 134.8405f, 1448.271f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(857.6754f, 134.3015f, 1443.286f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(859.5496f, 134.1692f, 1437.794f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(867.0081f, 133.3777f, 1436.441f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(872.778f, 133.2734f, 1437.032f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(875.9846f, 133.2182f, 1441.28f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(878.2305f, 133.307f, 1447.247f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(881.7633f, 131.2027f, 1448.845f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(887.5286f, 130.692f, 1448.749f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(893.1879f, 131.1467f, 1448.137f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(896.951f, 131.133f, 1448.179f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(899.0114f, 130.6968f, 1448.804f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(901.7693f, 130.0838f, 1449.509f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(904.1481f, 131.4435f, 1454.614f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(906.7587f, 132.4085f, 1456.624f));

            // SouthAmericanRattlesnakes
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(853.9332f, 135.12f, 1444.931f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(844.5716f, 137.4664f, 1447.899f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(842.8096f, 140.2982f, 1457.807f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(849.8476f, 140.3439f, 1462.936f));

            triggeredCells.Add("RANDOMANIMALS36W25S");
            Debug.Log("RealisticMod: [INI] 'RandomAnimals36W25S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomAnimals34W25S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 34 && lon == 25) || (lat == 34 && lon == 26) || (lat == 35 && lon == 25) || (lat == 35 && lon == 26) || (lat == 36 && lon == 26);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMANIMALS34W25S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // BlackCaimans
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(918.8895f, 135.0963f, 1457.373f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(923.7577f, 134.1805f, 1452.734f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(932.6516f, 134.6723f, 1452.982f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(939.9462f, 134.6335f, 1449.459f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(941.7062f, 135.0897f, 1439.84f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(939.6343f, 134.409f, 1435.392f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(936.7408f, 133.2962f, 1432.461f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(931.0272f, 135.3459f, 1430.116f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(925.9474f, 134.9081f, 1420.853f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(919.9265f, 135.6942f, 1419.436f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(915.6958f, 135.2772f, 1414.297f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(909.6246f, 134.7805f, 1411.956f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(904.4573f, 135.0343f, 1412.165f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(898.9779f, 135.8152f, 1412.812f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(887.6903f, 136.4125f, 1405.748f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(883.9786f, 133.6264f, 1400.771f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(880.4732f, 133.2765f, 1397.651f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(873.6871f, 133.2718f, 1398.407f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(870.0933f, 133.2718f, 1402.202f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(867.8989f, 131.2744f, 1408.555f));

            triggeredCells.Add("RANDOMANIMALS34W25S");
            Debug.Log("RealisticMod: [INI] 'RandomAnimals34W25S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomJaguar34W23S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 34 && lon == 23) || (lat == 35 && lon == 22);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMJAGUAR34W23S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(918.8831f, 137.4785f, 1539.138f));

            triggeredCells.Add("RANDOMJAGUAR34W23S");
            Debug.Log("RealisticMod: [INI] 'RandomJaguar34W23S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomWaharaPatrol34W21S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 34 && lon == 20) || (lat == 34 && lon == 21) || (lat == 35 && lon == 20) || (lat == 35 && lon == 21);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMWAHARAPATROL34W21S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(941.9613f, 139.6564f, 1620.09f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(946.8633f, 137.9783f, 1620.078f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(931.5131f, 141.5687f, 1623.096f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(913.6689f, 145.4784f, 1612.976f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(914.9347f, 145.355f, 1607.3f));

            triggeredCells.Add("RANDOMWAHARAPATROL34W21S");
            Debug.Log("RealisticMod: [INI] 'RandomWaharaPatrol34W21S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteSmallWaharaCamp35w20s()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 34 && lon == 19) || (lat == 35 && lon == 19) || (lat == 35 && lon == 20);

        if (enZonaActivacion && !triggeredCells.Contains("SMALLWAHARACAMP35W20S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(926.2389f, 140.5488f, 1657.502f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(923.2905f, 140.7906f, 1658.793f));

            // Kids
            SpawnEnPoint(AI.AIID.Kid, new Vector3(922.9637f, 140.3345f, 1655.318f));

            triggeredCells.Add("SMALLWAHARACAMP35W20S");
            Debug.Log("RealisticMod: [INI] 'SmallWaharaCamp35w20s' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomCaiman33w19s()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 33 && lon == 19);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMCAIMAN33W19S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // BlackCaimans
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(968.1988f, 131.2906f, 1648.731f));

            triggeredCells.Add("RANDOMCAIMAN33W19S");
            Debug.Log("RealisticMod: [INI] 'RandomCaiman33w19s' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteSmallShelter33w20s()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 32 && lon == 20) || (lat == 33 && lon == 19) || (lat == 33 && lon == 20);

        if (enZonaActivacion && !triggeredCells.Contains("SMALLSHELTER33W20S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // SouthAmericanRattlesnakes
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(1001.446f, 144.4557f, 1644.111f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(1007.021f, 143.2004f, 1649.21f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(1013.117f, 144.3253f, 1646.338f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(1009.079f, 144.8389f, 1630.667f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(1002.26f, 144.5285f, 1629.677f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(999.9056f, 144.5284f, 1622.281f));

            triggeredCells.Add("SMALLSHELTER33W20S");
            Debug.Log("RealisticMod: [INI] 'SmallShelter33w20s' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteTresTristesTigres32w20s()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 32 && lon == 19) || (lat == 32 && lon == 20) || (lat == 33 && lon == 20);

        if (enZonaActivacion && !triggeredCells.Contains("TRESTRISTESTIGRES32W20S"))
        {
            TriggerVillageWarning("Tres Tristes Tigres");

            // --- SPAWNS DE ENEMIGOS ---

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(1027.429f, 154.1294f, 1615.748f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(1030.601f, 153.5151f, 1619.365f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(1033.723f, 152.6356f, 1622.719f));

            triggeredCells.Add("TRESTRISTESTIGRES32W20S");
            RealisticDifficulty.Instance.StartCoroutine(DelayedAmbushAchievement("TresTristesTigres", 10f));
            Debug.Log("RealisticMod: [INI] 'TresTristesTigres32w20s' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteBambooBridge36w20s()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 36 && lon == 20) || (lat == 37 && lon == 20);

        if (enZonaActivacion && !triggeredCells.Contains("BAMBOOBRIDGE36W20S"))
        {
            TriggerVillageWarning("Bamboo Bridge");

            // --- SPAWNS DE ENEMIGOS ---

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(864.1135f, 141.568f, 1626.946f));

            // SouthAmericanRattlesnakes
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(863.0615f, 141.5071f, 1623.426f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(826.0043f, 139.1266f, 1612.842f));

            // BrasilianWanderingSpiders
            SpawnEnPoint(AI.AIID.BrasilianWanderingSpider, new Vector3(858.724f, 141.2358f, 1618.181f));
            SpawnEnPoint(AI.AIID.BrasilianWanderingSpider, new Vector3(858.7272f, 141.3864f, 1617.087f));
            SpawnEnPoint(AI.AIID.BrasilianWanderingSpider, new Vector3(856.7994f, 141.1933f, 1618.401f));
            SpawnEnPoint(AI.AIID.BrasilianWanderingSpider, new Vector3(831.6981f, 138.5162f, 1622.119f));

            // GoliathBirdEaters
            SpawnEnPoint(AI.AIID.GoliathBirdEater, new Vector3(832.2198f, 138.5487f, 1619.167f));

            // Pumas
            SpawnEnPoint(AI.AIID.Puma, new Vector3(828.9592f, 138.5647f, 1631.829f));

            triggeredCells.Add("BAMBOOBRIDGE36W20S");
            Debug.Log("RealisticMod: [INI] 'BambooBridge36w20s' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteUnderwaterCave35w29s()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 34 && lon == 29) || (lat == 35 && lon == 29);

        if (enZonaActivacion && !triggeredCells.Contains("UNDERWATERCAVE35W29S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // BlackCaimans
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(926.3942f, 143.2032f, 1300.612f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(929.0736f, 139.1977f, 1298.071f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(927.3892f, 138.9867f, 1299.097f));

            // Hunters
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(922.1495f, 145.5357f, 1289.976f));
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(927.4553f, 145.5357f, 1289.726f));

            // Kids
            SpawnEnPoint(AI.AIID.Kid, new Vector3(923.6925f, 146.0018f, 1298.506f));

            triggeredCells.Add("UNDERWATERCAVE35W29S");
            Debug.Log("RealisticMod: [INI] 'UnderwaterCave35w29s' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteBlackPantherPreEncounter33w29s()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 33 && lon == 29) || (lat == 33 && lon == 30) || (lat == 34 && lon == 29);

        if (enZonaActivacion && !triggeredCells.Contains("BLACKPANTHERPREENCOUNTER33W29S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // SouthAmericanRattlesnakes
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(976.4808f, 155.8573f, 1306.907f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(980.2534f, 155.7292f, 1309.878f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(980.0975f, 152.5007f, 1299.944f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(989.8658f, 152.5087f, 1290.189f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(976.5241f, 144.5129f, 1291.853f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(982.4618f, 144.8713f, 1286.733f));

            // BlackCaimans
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(976.0895f, 142.4854f, 1284.134f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(973.3018f, 142.863f, 1286.612f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(970.1634f, 142.4592f, 1289.567f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(967.903f, 143.0738f, 1293.253f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(963.926f, 143.1528f, 1295.289f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(980.7632f, 142.002f, 1278.305f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(982.4854f, 141.647f, 1275.017f));

            triggeredCells.Add("BLACKPANTHERPREENCOUNTER33W29S");
            Debug.Log("RealisticMod: [INI] 'BlackPantherPreEncounter33w29s' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecutePreBlackPanther33w30s()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 32 && lon == 30) || (lat == 33 && lon == 30);

        if (enZonaActivacion && !triggeredCells.Contains("PREBLACKPANTHER33W30S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // SouthAmericanRattlesnakes
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(1013.114f, 144.6793f, 1277.363f));

            // BlackCaimans
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(991.2908f, 144.0373f, 1274.363f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(995.1662f, 145.0444f, 1271.454f));

            triggeredCells.Add("PREBLACKPANTHER33W30S");
            Debug.Log("RealisticMod: [INI] 'PreBlackPanther33w30s' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecutefEntradaNuevoMundo41W29S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 40 && lon == 28) || (lat == 41 && lon == 28) || (lat == 41 && lon == 29);

        if (enZonaActivacion && !triggeredCells.Contains("FENTRADANUEVOMUNDO41W29S"))
        {
            TriggerVillageWarning("The New World");

            // --- SPAWNS DE ENEMIGOS ---

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(667.3257f, 147.8244f, 1318.754f));

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(671.2745f, 147.7941f, 1314.755f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(674.9518f, 147.7941f, 1314.518f));

            // Hunters
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(678.9057f, 147.7941f, 1316.04f));
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(679.8876f, 147.7941f, 1318.255f));
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(675.543f, 147.7941f, 1328.971f));

            // SouthAmericanRattlesnakes
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(672.1729f, 147.7941f, 1327.426f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(675.742f, 147.7941f, 1327.596f));

            triggeredCells.Add("FENTRADANUEVOMUNDO41W29S");
            Debug.Log("RealisticMod: [INI] 'fEntradaNuevoMundo41W29S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteSerpientesRandom()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 40 && lon == 29) || (lat == 41 && lon == 29) || (lat == 41 && lon == 30);

        if (enZonaActivacion && !triggeredCells.Contains("SERPIENTESRANDOM"))
        {
            // --- SPAWNS DE ENEMIGOS ---

            // SouthAmericanRattlesnakes
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(677.2724f, 147.1864f, 1311.266f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(678.6498f, 145.6589f, 1305.919f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(675.4616f, 144.9631f, 1303.752f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(674.3379f, 144.0329f, 1298.466f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(677.1262f, 144.1486f, 1299.343f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(680.3474f, 143.8636f, 1296.363f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(684.7748f, 143.6417f, 1294.739f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(682.5522f, 140.7726f, 1286.131f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(675.3514f, 140.0753f, 1282.036f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(669.159f, 137.877f, 1278.666f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(663.1099f, 141.5319f, 1286.15f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(668.6473f, 143.5985f, 1294.319f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(663.3996f, 146.6557f, 1296.578f));

            triggeredCells.Add("SERPIENTESRANDOM");
            Debug.Log("RealisticMod: [INI] 'SerpientesRandom' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteJaguarCaverna39W29S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 36 && lon == 29) || (lat == 37 && lon == 28) || (lat == 37 && lon == 29) || (lat == 38 && lon == 29) || (lat == 39 && lon == 29);

        if (enZonaActivacion && !triggeredCells.Contains("JAGUARCAVERNA39W29S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(764.2396f, 144.1907f, 1299.15f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(763.886f, 149.9203f, 1302.896f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(777.1131f, 150.8729f, 1305.407f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(783.9236f, 151.0599f, 1301.726f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(784.6842f, 151.1685f, 1303.98f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(790.2632f, 155.6243f, 1316.8f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(806.2253f, 159.1158f, 1312.603f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(812.5992f, 157.248f, 1321.521f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(823.1281f, 159.1308f, 1304.974f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(853.3624f, 159.7391f, 1299.4f));

            triggeredCells.Add("JAGUARCAVERNA39W29S");
            Debug.Log("RealisticMod: [INI] 'JaguarCaverna39W29S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomJaguar39W30S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 39 && lon == 30) || (lat == 39 && lon == 31);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMJAGUAR39W30S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(756.1309f, 130.246f, 1240.135f));

            triggeredCells.Add("RANDOMJAGUAR39W30S");
            Debug.Log("RealisticMod: [INI] 'RandomJaguar39W30S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomJaguar38W33S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 39 && lon == 33);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMJAGUAR38W33S"))
        {
            // --- SPAWNS DE ENEMIGOS ---

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(758.2137f, 124.2636f, 1169.419f));

            triggeredCells.Add("RANDOMJAGUAR38W33S");
            Debug.Log("RealisticMod: [INI] 'RandomJaguar38W33S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomCave38w33S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 37 && lon == 32) || (lat == 37 && lon == 33) || (lat == 38 && lon == 33);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMCAVE38W33S"))
        {
            // --- SPAWNS DE ENEMIGOS ---

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(784.8643f, 124.1415f, 1154.985f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(790.0307f, 123.3126f, 1153.498f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(797.0483f, 121.5502f, 1163.073f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(803.9542f, 121.3223f, 1157.649f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(802.9559f, 122.0888f, 1143.123f));

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(811.5564f, 122.2928f, 1165.14f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(811.6171f, 122.3532f, 1168.585f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(817.179f, 122.778f, 1168.372f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(823.1009f, 124.0361f, 1163.391f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(828.122f, 125.642f, 1159.14f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(838.3868f, 127.6631f, 1158.01f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(838.0439f, 128.4795f, 1164.704f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(838.5393f, 128.7548f, 1166.815f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(833.1644f, 128.9708f, 1170.223f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(829.6481f, 129.2357f, 1172.854f));

            triggeredCells.Add("RANDOMCAVE38W33S");
            Debug.Log("RealisticMod: [INI] 'RandomCave38w33S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteNewWorldLake38W34S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 38 && lon == 34) || (lat == 39 && lon == 34) || (lat == 39 && lon == 35);

        if (enZonaActivacion && !triggeredCells.Contains("NEWWORLDLAKE38W34S"))
        {
            // --- SPAWNS DE ENEMIGOS ---

            // BlackCaimans
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(787.1191f, 120.7791f, 1127.589f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(785.7975f, 113.9807f, 1121.09f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(784.2761f, 112.6327f, 1122.76f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(781.2761f, 111.9124f, 1123.661f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(779.1936f, 111.1551f, 1122.076f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(778.6585f, 111.0807f, 1119.798f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(779.1034f, 112.6194f, 1115.713f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(776.8592f, 113.3257f, 1113.211f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(774.663f, 113.5269f, 1112.022f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(773.92f, 113.1791f, 1115.296f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(772.5095f, 113.0945f, 1118.408f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(770.4027f, 114.2571f, 1120.832f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(767.3414f, 114.124f, 1120.947f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(764.9896f, 114.1165f, 1116.865f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(764.5643f, 114.1164f, 1112.839f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(775.7905f, 110.2425f, 1114.945f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(778.5787f, 109.8816f, 1115.888f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(782.2165f, 109.1398f, 1118.205f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(784.7511f, 109.2294f, 1121.361f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(785.035f, 110.9281f, 1125.095f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(781.8921f, 112.3964f, 1126.391f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(786.571f, 106.818f, 1122.638f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(783.1905f, 103.4335f, 1120.688f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(762.3348f, 114.1208f, 1113.816f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(759.8486f, 114.1164f, 1107.982f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(758.4691f, 114.1164f, 1103.218f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(753.6863f, 114.1164f, 1100.044f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(748.1864f, 113.3842f, 1101.789f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(735.5383f, 116.053f, 1103.166f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(730.1939f, 115.4494f, 1093.462f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(741.5991f, 115.4461f, 1094.158f));

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(778.8545f, 120.5034f, 1126.548f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(784.8703f, 120.2329f, 1115.939f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(787.1139f, 119.7213f, 1105.344f));

            triggeredCells.Add("NEWWORLDLAKE38W34S");
            Debug.Log("RealisticMod: [INI] 'NewWorldLake38W34S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteNewWorldLake239W35S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 39 && lon == 35) || (lat == 39 && lon == 36) || (lat == 40 && lon == 36);

        if (enZonaActivacion && !triggeredCells.Contains("NEWWORLDLAKE239W35S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // BlackCaimans
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(744.8504f, 115.0816f, 1089.114f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(750.5579f, 114.5734f, 1087.93f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(753.3072f, 115.5154f, 1093.23f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(756.9207f, 113.7076f, 1080.819f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(755.5809f, 114.5905f, 1070.545f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(756.7379f, 113.8301f, 1061.494f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(749.2124f, 113.4951f, 1057.64f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(740.9305f, 113.5356f, 1057.26f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(734.5566f, 113.6302f, 1056.824f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(727.5548f, 113.6205f, 1057.283f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(720.6064f, 113.0358f, 1046.809f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(717.882f, 113.063f, 1041.699f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(715.1691f, 113.063f, 1035.426f));

            triggeredCells.Add("NEWWORLDLAKE239W35S");
            Debug.Log("RealisticMod: [INI] 'NewWorldLake239W35S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteNewWorldLake338W35S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 38 && lon == 36) || (lat == 38 && lon == 37);

        if (enZonaActivacion && !triggeredCells.Contains("NEWWORLDLAKE338W35S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // BlackCaimans
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(765.4304f, 114.7145f, 1043.922f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(766.5969f, 114.0437f, 1048.855f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(775.9909f, 111.5202f, 1037.793f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(777.6264f, 111.405f, 1032.02f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(783.6392f, 112.0715f, 1026.201f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(777.5818f, 111.8516f, 1021.326f));

            triggeredCells.Add("NEWWORLDLAKE338W35S");
            Debug.Log("RealisticMod: [INI] 'NewWorldLake338W35S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteNewWorldLake438W35S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 38 && lon == 37) || (lat == 39 && lon == 36) || (lat == 39 && lon == 37);

        if (enZonaActivacion && !triggeredCells.Contains("NEWWORLDLAKE438W35S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // BlackCaimans
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(741.2271f, 102.3901f, 1032.055f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(737.7556f, 101.8342f, 1034.124f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(734.2401f, 102.2706f, 1035.335f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(730.2185f, 102.9962f, 1033.597f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(726.4502f, 103.3721f, 1028.052f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(727.9838f, 103.7904f, 1020.669f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(734.1321f, 104.4923f, 1016.02f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(741.8749f, 104.1658f, 1011.465f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(748.5793f, 103.7591f, 1010.237f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(751.8646f, 103.7576f, 1008.512f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(754.2964f, 103.7438f, 1004.885f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(757.5479f, 104.3596f, 995.2338f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(763.1339f, 104.5785f, 992.9095f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(767.9818f, 104.5786f, 997.5551f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(771.6558f, 104.7844f, 992.2628f));

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(779.0258f, 105.8263f, 993.9011f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(761.6934f, 105.9519f, 1014.627f));

            triggeredCells.Add("NEWWORLDLAKE438W35S");
            Debug.Log("RealisticMod: [INI] 'NewWorldLake438W35S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteNewWorldLake538W35S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 38 && lon == 38) || (lat == 38 && lon == 39) || (lat == 39 && lon == 39);

        if (enZonaActivacion && !triggeredCells.Contains("NEWWORLDLAKE538W35S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // BlackCaimans
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(761.5257f, 99.67376f, 979.1503f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(763.083f, 99.66396f, 974.7745f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(768.9049f, 100.9263f, 974.1617f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(774.8382f, 100.6773f, 971.5017f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(777.4664f, 100.5569f, 968.1879f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(764.0508f, 90.66519f, 944.0093f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(762.5294f, 91.57926f, 936.7394f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(760.6866f, 91.60373f, 930.9637f));

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(788.8819f, 103.5613f, 970.2219f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(764.7108f, 90.71959f, 946.2025f));

            triggeredCells.Add("NEWWORLDLAKE538W35S");
            Debug.Log("RealisticMod: [INI] 'NewWorldLake538W35S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteCaimanLand39w39s()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 37 && lon == 40) || (lat == 38 && lon == 39) || (lat == 38 && lon == 40) || (lat == 39 && lon == 39) || (lat == 39 && lon == 40);

        if (enZonaActivacion && !triggeredCells.Contains("CAIMANLAND39W39S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // BlackCaimans
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(765.3528f, 91.59856f, 927.6428f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(767.8041f, 91.7729f, 919.7899f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(761.0898f, 91.56823f, 914.3901f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(750.9609f, 91.59563f, 913.9464f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(747.565f, 91.62095f, 906.6707f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(751.8357f, 91.83727f, 899.0911f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(760.1179f, 91.9726f, 892.3238f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(765.7302f, 91.77238f, 893.0967f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(768.3994f, 91.78974f, 900.6096f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(777.9226f, 92.042f, 903.222f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(781.5901f, 91.80724f, 896.7416f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(786.376f, 91.56968f, 894.0032f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(788.2092f, 91.4247f, 886.0831f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(789.4095f, 91.45063f, 882.2719f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(798.3152f, 91.99347f, 883.9669f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(802.9119f, 91.57959f, 885.5916f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(806.2729f, 91.60072f, 892.2734f));

            triggeredCells.Add("CAIMANLAND39W39S");
            Debug.Log("RealisticMod: [INI] 'CaimanLand39w39s' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteCaimanLand2_39w39s()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 36 && lon == 41) || (lat == 37 && lon == 40);

        if (enZonaActivacion && !triggeredCells.Contains("CAIMANLAND2_39W39S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // BlackCaimans
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(806.8608f, 91.75243f, 904.7068f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(818.3847f, 91.47525f, 902.7317f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(824.3159f, 91.48166f, 892.8544f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(831.5948f, 91.61414f, 883.0248f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(841.4938f, 91.90726f, 882.6208f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(847.1682f, 92.18849f, 877.3997f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(850.5186f, 91.85842f, 871.4376f));

            triggeredCells.Add("CAIMANLAND2_39W39S");
            Debug.Log("RealisticMod: [INI] 'CaimanLand2_39w39s' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteBoat37W42S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 36 && lon == 42) || (lat == 37 && lon == 42);

        if (enZonaActivacion && !triggeredCells.Contains("BOAT37W42S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // BlackCaimans
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(832.4319f, 90.67252f, 826.9982f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(828.8718f, 89.08409f, 817.5998f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(828.4272f, 91.83421f, 810.2377f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(834.5238f, 93.45369f, 813.6966f));

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(846.3171f, 97.0275f, 830.4731f));

            triggeredCells.Add("BOAT37W42S");
            Debug.Log("RealisticMod: [INI] 'Boat37W42S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteCaimanLand38w41s()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 38 && lon == 40) || (lat == 38 && lon == 41) || (lat == 39 && lon == 40) || (lat == 39 && lon == 41) || (lat == 40 && lon == 41);

        if (enZonaActivacion && !triggeredCells.Contains("CAIMANLAND38W41S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(781.4977f, 91.87788f, 859.7771f));

            // BlackCaimans
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(773.322f, 91.88452f, 867.4354f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(774.1115f, 91.51134f, 872.7184f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(773.8224f, 91.59309f, 885.7302f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(769.1547f, 92.13704f, 889.3138f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(763.0308f, 91.7822f, 890.6726f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(756.4783f, 91.85632f, 885.0971f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(749.7745f, 91.79695f, 879.7079f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(742.5828f, 91.89016f, 880.7998f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(736.1199f, 91.85196f, 876.62f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(731.1399f, 92.25265f, 871.414f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(726.2046f, 90.68092f, 867.5195f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(721.996f, 90.6627f, 867.7288f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(719.2831f, 90.66166f, 866.3042f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(718.5795f, 90.66164f, 863.9985f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(719.5438f, 90.66164f, 861.4009f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(722.781f, 90.66163f, 860.6745f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(726.0193f, 90.66163f, 860.0819f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(729.4334f, 90.66163f, 860.3293f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(730.9965f, 90.66162f, 860.3997f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(734.4377f, 90.66162f, 857.8228f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(736.1715f, 90.66162f, 856.979f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(737.7255f, 90.66162f, 855.8703f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(739.3914f, 90.66162f, 854.6453f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(741.1764f, 90.66162f, 854.1833f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(745.267f, 91.96009f, 858.0901f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(746.2731f, 91.91751f, 864.0039f));

            triggeredCells.Add("CAIMANLAND38W41S");
            Debug.Log("RealisticMod: [INI] 'CaimanLand38w41s' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteCave40W39S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 40 && lon == 37) || (lat == 40 && lon == 38) || (lat == 40 && lon == 39);

        if (enZonaActivacion && !triggeredCells.Contains("CAVE40W39S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(701.5185f, 97.64005f, 949.0917f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(703.6613f, 99.50224f, 958.4575f));

            // SouthAmericanRattlesnakes
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(708.1631f, 103.2242f, 971.2124f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(709.8133f, 104.9537f, 974.7878f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(711.9316f, 107.5647f, 979.0239f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(710.9651f, 110.0851f, 984.1172f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(710.5419f, 111.6869f, 992.8932f));

            triggeredCells.Add("CAVE40W39S");
            Debug.Log("RealisticMod: [INI] 'Cave40W39S' activada en coordenadas fijas.");
        }
    }


    // ==================================================

    private void ExecuteRandomCave44W33S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 44 && lon == 33) || (lat == 44 && lon == 34) || (lat == 45 && lon == 34);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMCAVE44W33S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // SouthAmericanRattlesnakes
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(539.9476f, 114.5429f, 1129.443f));

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(539.402f, 114.9198f, 1127.015f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(540.4667f, 115.1983f, 1126.6f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(537.0591f, 114.7086f, 1127.178f));

            // Kids
            SpawnEnPoint(AI.AIID.Kid, new Vector3(533.9727f, 115.09f, 1124.727f));

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(525.4289f, 114.9139f, 1116.698f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(512.6782f, 114.986f, 1120.312f));

            triggeredCells.Add("RANDOMCAVE44W33S");
            Debug.Log("RealisticMod: [INI] 'RandomCave44W33S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomJaguar47w35S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 47 && lon == 35);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMJAGUAR47W35S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(394.5351f, 121.6144f, 1086.115f));

            triggeredCells.Add("RANDOMJAGUAR47W35S");
            Debug.Log("RealisticMod: [INI] 'RandomJaguar47w35S' activada en coordenadas fijas.");
        }
    }

    // ==================================================


    private void ExecuteWestLake47W35S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 47 && lon == 35) || (lat == 48 && lon == 35) || (lat == 48 && lon == 36);

        if (enZonaActivacion && !triggeredCells.Contains("WESTLAKE47W35S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // BlackCaimans
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(395.7036f, 119.4863f, 1076.832f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(388.7043f, 119.6291f, 1067.703f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(378.096f, 119.945f, 1060.84f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(369.5148f, 120.2526f, 1060.985f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(359.3502f, 121.2362f, 1063.255f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(404.3151f, 119.6514f, 1081.668f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(410.9438f, 119.8066f, 1082.974f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(420.0828f, 119.82f, 1084.52f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(421.5845f, 119.6726f, 1091.31f));

            triggeredCells.Add("WESTLAKE47W35S");
            Debug.Log("RealisticMod: [INI] 'WestLake47W35S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomJaguar48W36S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 48 && lon == 36);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMJAGUAR48W36S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(380.2047f, 121.5271f, 1053.957f));

            triggeredCells.Add("RANDOMJAGUAR48W36S");
            Debug.Log("RealisticMod: [INI] 'RandomJaguar48W36S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomCave45W37S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 44 && lon == 37) || (lat == 45 && lon == 37);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMCAVE45W37S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(511.6721f, 114.9552f, 1007.508f));

            // Hunters
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(511.4688f, 114.9552f, 1011.725f));

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(509.1377f, 114.9552f, 1012.946f));

            triggeredCells.Add("RANDOMCAVE45W37S");
            Debug.Log("RealisticMod: [INI] 'RandomCave45W37S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomJaguar43W39S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 42 && lon == 39) || (lat == 43 && lon == 39);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMJAGUAR43W39S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(589.2725f, 106.888f, 945.5609f));

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(597.8923f, 108.8952f, 940.7572f));

            triggeredCells.Add("RANDOMJAGUAR43W39S");
            Debug.Log("RealisticMod: [INI] 'RandomJaguar43W39S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteUnderWorldEntrance42W40S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 42 && lon == 40) || (lat == 43 && lon == 40);

        if (enZonaActivacion && !triggeredCells.Contains("UNDERWORLDENTRANCE42W40S"))
        {
            TriggerVillageWarning("A Land Down Under");

            // --- SPAWNS DE ENEMIGOS ---

            // Thugs
            SpawnEnPoint(AI.AIID.Thug, new Vector3(608.5892f, 112.7181f, 891.16f));
            SpawnEnPoint(AI.AIID.Thug, new Vector3(610.5557f, 112.4981f, 891.3281f));
            SpawnEnPoint(AI.AIID.Thug, new Vector3(586.3641f, 116.7428f, 883.4515f));

            // Hunters
            SpawnEnPoint(AI.AIID.Hunter, new Vector3(608.7308f, 113.449f, 888.1547f));

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(613.2845f, 114.82f, 879.3792f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(592.8101f, 114.5205f, 882.0605f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(597.7867f, 113.703f, 880.9365f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(604.2225f, 113.934f, 879.4631f));

            // SouthAmericanRattlesnakes
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(614.5059f, 114.4282f, 882.0244f));

            triggeredCells.Add("UNDERWORLDENTRANCE42W40S");
            Debug.Log("RealisticMod: [INI] 'UnderWorldEntrance42W40S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomSnakes44W41S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 44 && lon == 41);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMSNAKES44W41S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // SouthAmericanRattlesnakes
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(549.2868f, 119.032f, 872.7848f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(546.8472f, 119.0553f, 872.4191f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(544.85f, 118.6178f, 867.8338f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(534.2954f, 118.2246f, 869.4561f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(529.5703f, 116.8252f, 874.3763f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(525.591f, 116.2331f, 874.6922f));
            SpawnEnPoint(AI.AIID.SouthAmericanRattlesnake, new Vector3(521.9709f, 116.1419f, 870.4882f));

            triggeredCells.Add("RANDOMSNAKES44W41S");
            Debug.Log("RealisticMod: [INI] 'RandomSnakes44W41S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteLookingMan()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 44 && lon == 40);

        if (enZonaActivacion && !triggeredCells.Contains("LOOKINGMAN"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Thugs
            SpawnEnPoint(AI.AIID.Thug, new Vector3(527.8176f, 121.5748f, 913.5756f));

            triggeredCells.Add("LOOKINGMAN");
            Debug.Log("RealisticMod: [INI] 'LookingMan' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomAmbush46W39S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 46 && lon == 39) || (lat == 46 && lon == 40);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMAMBUSH46W39S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(466.3512f, 120.6793f, 916.2766f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(465.9417f, 121.1714f, 914.3652f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(463.7908f, 121.8602f, 911.6036f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(459.8485f, 121.6365f, 915.2257f));

            triggeredCells.Add("RANDOMAMBUSH46W39S");
            Debug.Log("RealisticMod: [INI] 'RandomAmbush46W39S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomJaguar45W41S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 45 && lon == 41);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMJAGUAR45W41S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(494.688f, 122.4566f, 852.329f));

            triggeredCells.Add("RANDOMJAGUAR45W41S");
            Debug.Log("RealisticMod: [INI] 'RandomJaguar45W41S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomJaguar41W47S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 41 && lon == 47);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMJAGUAR41W47S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Jaguars
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(655.0465f, 99.23483f, 641.7145f));
            SpawnEnPoint(AI.AIID.Jaguar, new Vector3(648.9074f, 100.82f, 642.4917f));

            triggeredCells.Add("RANDOMJAGUAR41W47S");
            Debug.Log("RealisticMod: [INI] 'RandomJaguar41W47S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteFaithJump43W48S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 43 && lon == 48) || (lat == 43 && lon == 49);

        if (enZonaActivacion && !triggeredCells.Contains("FAITHJUMP43W48S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // BlackCaimans
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(570.0041f, 94.16212f, 589.5596f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(566.6855f, 94.16068f, 587.0696f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(570.5654f, 94.16068f, 589.1131f));
            SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(592.0164f, 95.95727f, 580.811f));

            triggeredCells.Add("FAITHJUMP43W48S");
            Debug.Log("RealisticMod: [INI] 'FaithJump43W48S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomCamp43W49S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 42 && lon == 49) || (lat == 43 && lon == 49);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMCAMP43W49S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Pumas
            SpawnEnPoint(AI.AIID.Puma, new Vector3(605.5878f, 100.3419f, 570.0863f));

            // Spearmans
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(595.8618f, 97.06581f, 565.1505f));
            SpawnEnPoint(AI.AIID.Spearman, new Vector3(592.4204f, 97.14142f, 564.5618f));

            // Kids
            SpawnEnPoint(AI.AIID.Kid, new Vector3(594.3463f, 97.02465f, 567.8557f));

            triggeredCells.Add("RANDOMCAMP43W49S");
            Debug.Log("RealisticMod: [INI] 'RandomCamp43W49S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomCamp2_43W49S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 43 && lon == 49);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMCAMP2_43W49S"))
        {

            // --- SPAWNS DE ENEMIGOS ---

            // Thugs
            SpawnEnPoint(AI.AIID.Thug, new Vector3(579.522f, 112.8991f, 581.7256f));
            SpawnEnPoint(AI.AIID.Thug, new Vector3(574.2253f, 112.8655f, 581.4205f));
            SpawnEnPoint(AI.AIID.Thug, new Vector3(567.9546f, 113.112f, 580.8657f));

            triggeredCells.Add("RANDOMCAMP2_43W49S");
            Debug.Log("RealisticMod: [INI] 'RandomCamp2_43W49S' activada en coordenadas fijas.");
        }
    }

    // ==================================================

    private void ExecuteRandomCamp4_43W49S()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 43 && lon == 48);

        if (enZonaActivacion && !triggeredCells.Contains("RANDOMCAMP4_43W49S"))
        {
            // --- SPAWNS DE ENEMIGOS ---

            // Kids
            SpawnEnPoint(AI.AIID.Kid, new Vector3(577.7657f, 112.6984f, 584.544f));

            triggeredCells.Add("RANDOMCAMP4_43W49S");
            Debug.Log("RealisticMod: [INI] 'RandomCamp4_43W49S' activada en coordenadas fijas.");
        }
    }

    #endregion
    // ====================== Shuffle of Functions ====================== 


    private void TriggerVillageWarning(string msg)
    {
        villageMessage = msg;
        villageMessageTimer = 8; // Duración de 8 segundos
    }
    #endregion
    // ====================== Emboscadas pre-creadas para aldeas u otros eventos especiales ==================


    // ====================== Descubrimiento de Mapa ================== 
    #region Logros de Descubrimiento de Mapa
    private void ExecuteLegendaryAlbinos()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        // Definimos las dos zonas exactas
        bool caiman1 = (lat == 55 && lon == 27);
        bool caiman2 = (lat == 36 && lon == 41);

        bool closeToCaiman1 = (lat == 54 && lon == 26) || (lat == 54 && lon == 27);

        if (caiman1 || caiman2)
        {
            string id = caiman1 ? "LegendaryCaiman55W27S" : "LegendaryCaiman36W41S";

            // 1. Registro de progreso (Solo si es la primera vez que visita esta zona en este slot)
            if (!RealisticDifficulty.Instance.sessionData.albinosFound.Contains(id))
            {
                RealisticDifficulty.Instance.sessionData.albinosFound.Add(id);
                // Si ya tiene los 2 registrados en este slot, soltamos el logro global
                if (RealisticDifficulty.Instance.sessionData.albinosFound.Count >= 2)
                {
                    AchievementsMod.Instance.Unlock("AlbinoCaiman");
                }
            }

            // 2. Lógica de Spawns (Se repite siempre que el jugador vuelva a la celda)
            if (!triggeredCells.Contains(id))
            {
                // ¿Tiene el logro global desbloqueado?
                bool yaTieneLogro = AchievementsMod.Instance.AllAchievements.Any(a => a.ID == "AlbinoCaiman" && a.Unlocked);

                if (caiman1)
                {
                    // --- SPAWNS PARA 55W 27S ---

                    // Solo spawnear al Albino si NO tiene el logro todavía
                    if (!yaTieneLogro)
                    {
                        TriggerVillageWarning("The Great White Caiman has appeared...");
                        SpawnEnPoint(AI.AIID.AlbinoCaiman, new Vector3(101.5051f, 88.15948f, 1375.046f));
                    }

                    // Acompañantes (Aparecen SIEMPRE)
                    SpawnEnPoint(AI.AIID.BrasilianWanderingSpider, new Vector3(104.5863f, 88.72745f, 1375.192f));
                    SpawnEnPoint(AI.AIID.GoliathBirdEater, new Vector3(99.88374f, 87.58784f, 1377.319f));
                    SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(89.21436f, 86.76424f, 1380.153f));
                    SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(82.0238f, 86.76362f, 1381.974f));
                    SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(83.62946f, 86.76015f, 1389.162f));
                    SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(91.4937f, 85.5498f, 1396.314f));
                }
                else if (caiman2)
                {
                    // --- SPAWNS PARA LA SEGUNDA UBICACIÓN ---
                    if (!yaTieneLogro)
                    {
                        TriggerVillageWarning("The Great White Caiman has appeared...");
                        SpawnEnPoint(AI.AIID.AlbinoCaiman, new Vector3(883.9183f, 91.85196f, 867.6784f));
                    }


                    // BlackCaimans
                    SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(873.5071f, 92.40987f, 861.5644f));
                    SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(869.9477f, 92.05958f, 859.1936f));
                    SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(870.433f, 91.89777f, 862.5178f));
                    SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(868.5748f, 91.85899f, 865.7538f));
                    SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(865.2968f, 91.92507f, 868.7943f));
                    SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(864.5594f, 92.5788f, 863.8027f));
                    SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(866.2074f, 92.32635f, 861.4493f));
                    SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(874.5634f, 92.68989f, 861.022f));
                    SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(876.9678f, 92.50391f, 864.1591f));
                    SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(878.0885f, 92.0349f, 866.5419f));
                    SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(874.6827f, 91.85196f, 869.9432f));
                    SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(860.8296f, 91.82612f, 849.121f));
                    SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(854.6149f, 91.85793f, 852.0546f));
                    SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(849.8246f, 91.89469f, 854.3781f));
                    SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(846.8073f, 91.8522f, 855.2654f));
                    SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(844.2775f, 91.85197f, 855.7624f));
                    SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(850.2642f, 91.61825f, 841.8502f));
                    SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(853.5043f, 92.30941f, 860.2852f));
                    SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(853.8971f, 91.8532f, 869.8642f));

                    SpawnGroup(AI.AIID.BlackCaiman, 4, 12f);
                }

                triggeredCells.Add(id);
            }
        }
    }

    private void ExploreDrugFacility()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        bool enZonaActivacion = (lat == 50 && lon == 27);

        // Si entramos en la zona y aún no se ha activado el proceso
        if (enZonaActivacion && !triggeredCells.Contains("DRUGFACILITY"))
        {
            triggeredCells.Add("DRUGFACILITY");

            // Lanzamos la secuencia con el delay de 10 segundos
            RealisticDifficulty.Instance.StartCoroutine(DelayedAmbushAchievement("DrugFactory", 3f));

        }
    }

    // 1. The New World (41W 29S)
    private void ExecuteNewWorldEntrance()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);
        bool enZona = (lat == 41 && lon == 29);

        if (enZona && !triggeredCells.Contains("THE_NEW_WORLD"))
        {
            triggeredCells.Add("THE_NEW_WORLD");
            RealisticDifficulty.Instance.StartCoroutine(DelayedAmbushAchievement("TheNewWorld", 3f));
        }
    }

    // 2. The Under World (43W 40S)
    private void ExecuteUnderWorldEntrance()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);
        bool enZona = (lat == 43 && lon == 40);

        if (enZona && !triggeredCells.Contains("THE_UNDER_WORLD"))
        {
            triggeredCells.Add("THE_UNDER_WORLD");
            RealisticDifficulty.Instance.StartCoroutine(DelayedAmbushAchievement("TheUnderWorld", 3f));
        }
    }

    // 3. Nowhere Left to Run (Farthest Cave - Basado en tu ExecuteCave48W15S o similar)
    private void ExecuteNowhereLeftToRun()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);
        // Coordenadas extremas del mapa (final del mapa)
        bool enZona = (lat == 43 && lon == 49);

        if (enZona && !triggeredCells.Contains("NOWHERE_LEFT_TO_RUN"))
        {
            triggeredCells.Add("NOWHERE_LEFT_TO_RUN");
            RealisticDifficulty.Instance.StartCoroutine(DelayedAmbushAchievement("NowhereLeftToRun", 4f));
        }
    }

    // 5. Faith Jump (Exact XYZ)
    private void ExecuteFaithJump()
    {
        Vector3 targetPos = new Vector3(575.7721f, 111.0971f, 593.8439f);
        float dist = Vector3.Distance(Player.Get().transform.position, targetPos);

        if (dist < 3f && !triggeredCells.Contains("FAITH_JUMP")) // 3 metros de margen
        {
            triggeredCells.Add("FAITH_JUMP");
            RealisticDifficulty.Instance.StartCoroutine(DelayedAmbushAchievement("FaithJump", 2f));
        }
    }

    // 6. Three Little Thugs (Exact XYZ)
    private void ExecuteThreeLittleThugs()
    {
        Vector3 targetPos = new Vector3(579.522f, 112.8991f, 581.7256f);
        float dist = Vector3.Distance(Player.Get().transform.position, targetPos);

        if (dist < 3f && !triggeredCells.Contains("THREE_LITTLE_THUGS"))
        {
            triggeredCells.Add("THREE_LITTLE_THUGS");
            RealisticDifficulty.Instance.StartCoroutine(DelayedAmbushAchievement("ThreeLittleThugs", 3f));
        }
    }

    // 8. Bamboo Bridge (36W 20S) - Delay 6s
    private void ExecuteBambooBridge()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);
        bool enZona = (lat == 36 && lon == 20);

        if (enZona && !triggeredCells.Contains("BAMBOO_BRIDGE"))
        {
            triggeredCells.Add("BAMBOO_BRIDGE");
            RealisticDifficulty.Instance.StartCoroutine(DelayedAmbushAchievement("BambooBridge", 6f));
        }
    }

    private void ExecuteBlackPantherNight()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);

        // Verificamos posición y usamos el método IsNight() que vimos en el dump de MainLevel
        if (lat == 32 && lon == 29 && MainLevel.Instance.IsNight() && !triggeredCells.Contains("BLACK_PANTHER_NIGHT"))
        {
            triggeredCells.Add("BLACK_PANTHER_NIGHT");
            SpawnEnPoint(AI.AIID.BlackPanther, new Vector3(1012.274f, 144.6496f, 1281.376f));

            RealisticDifficulty.Instance.StartCoroutine(DelayedAmbushAchievement("BlackPanther", 5f));
        }
    }

    // 10. Matthew 4:5 (Exact XYZ) - "Be tempted by the Devil"
    private void ExecuteMatthew45()
    {
        Vector3 targetPos = new Vector3(527.8176f, 121.5748f, 913.5756f);
        float dist = Vector3.Distance(Player.Get().transform.position, targetPos);

        if (dist < 1.5f && !triggeredCells.Contains("MATTHEW_4_5")) // Margen más estrecho por ser "exacto"
        {
            TriggerVillageWarning("JUMP. JUMP. JUMP. JUMP. JUMP. JUMP. JUMP");

            triggeredCells.Add("MATTHEW_4_5");
            // Asumiendo que "Matthew45" es el ID del logro en tu AchievementsMod
            RealisticDifficulty.Instance.StartCoroutine(DelayedAmbushAchievement("Matthew45", 15f));
            Debug.Log("RealisticMod: Player is being tempted by the Devil at Matthew 4:5 point.");
        }
    }

    // 11. Thumbnail
    private void ExploreThumbnail()
    {
        Vector3 targetPos = new Vector3(632.5552f, 95.98626f, 699.8364f);
        float dist = Vector3.Distance(Player.Get().transform.position, targetPos);

        if (dist < 1.5f && !triggeredCells.Contains("Thumbnail")) // Margen más estrecho por ser "exacto"
        {
            TriggerVillageWarning("You matter.");

            triggeredCells.Add("Thumbnail");
            // Asumiendo que "Matthew45" es el ID del logro en tu AchievementsMod
            RealisticDifficulty.Instance.StartCoroutine(DelayedAmbushAchievement("ThumbnailFinder", 1f));
            Debug.Log("RealisticMod: Player is being tempted by the Devil at Matthew 4:5 point.");
        }
    }
    #endregion
    // ====================== Descubrimiento de Mapa ================== //


    // ====================== Funciones de Ambushes ====================== //
    #region Funciones de Ambushes
    private IEnumerator DelayedAmbushAchievement(string achievementID, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (AchievementsMod.Instance != null)
        {
            // Desbloquea el logro que le pases por parámetro
            AchievementsMod.Instance.Unlock(achievementID);
            Debug.Log($"RealisticMod: Logro {achievementID} desbloqueado tras {delay}s.");
        }
    }

    private IEnumerator DelayedSpawnPointSequence(float delay)
    {
        // Esperamos los 10 segundos
        yield return new WaitForSeconds(delay);

        // Mostramos el mensaje
        TriggerVillageWarning("There are still natives searching for you. Get Ready.");

        // Spawn del Caimán Negro
        SpawnEnPoint(AI.AIID.BlackCaiman, new Vector3(509.9064f, 96.88165f, 1197.183f));

        // Desbloqueamos el logro (usando tu sistema de delay anterior de 5s adicionales si quieres, 
        // o puedes ponerlo directo aquí quitando el StartCoroutine interno)
        RealisticDifficulty.Instance.StartCoroutine(DelayedAmbushAchievement("STARTTHEGAME", 5f));

        Debug.Log("RealisticMod: Secuencia SpawnPoint ejecutada tras " + delay + "s de retraso.");
    }

    private void DetermineAndExecuteAmbush()
    {
        var data = RealisticDifficulty.Instance.sessionData;
        data.ambushesSurvived++;

        if (data.ambushesSurvived >= 500) data.ambushesSurvived = 1;

        int count = data.ambushesSurvived;
        int spearmanCount = 0, thugCount = 0, jaguarCount = 0, pumaCount = 0, cocodriloCount = 0;

        if (count >= 200)
        {
            spearmanCount = Random.Range(2, 4);
            jaguarCount = (Random.value < 0.3f) ? 1 : 0;
            if (AchievementsMod.Instance != null) AchievementsMod.Instance.Unlock("AMBUSH_200");
        }
        else if (count == 100)
        {
            spearmanCount = 10; jaguarCount = 2; thugCount = 3; pumaCount = 1; cocodriloCount = 1;
            ForceLegendaryAmbush();
        }
        else
        {
            int multiplier = (count <= 100) ? count : (201 - count);
            multiplier = Mathf.Clamp(multiplier, 1, 100);

            spearmanCount = Mathf.Min(10, 2 + Mathf.RoundToInt(Random.Range(2, 5) * (multiplier / 10f)));
            thugCount = (Random.value < (0.10f + (multiplier / 500f))) ? Mathf.Min(2, 1 + Mathf.FloorToInt(multiplier / 50f)) : 0;
            jaguarCount = (Random.value < (0.20f + (multiplier / 400f))) ? Mathf.Min(2, 1 + Mathf.FloorToInt(multiplier / 60f)) : 0;
            pumaCount = (Random.value < (0.06f + (multiplier / 500f))) ? 1 : 0;
            cocodriloCount = (Random.value < (0.02f + (multiplier / 500f))) ? 1 : 0;
        }

        CheckCountAchievements(count);
        ExecuteTacticalAmbush(spearmanCount, thugCount, jaguarCount, pumaCount, cocodriloCount);
    }

    public void ForceManualAmbush() => DetermineAndExecuteAmbush();

    public void ForceLegendaryAmbush()
    {
        RealisticDifficulty.Instance.sessionData.ambushesSurvived++;
        TriggerTacticLegendary();
        if (AchievementsMod.Instance != null) AchievementsMod.Instance.Unlock("AMBUSH_LEGENDARY");
    }

    private void CheckCountAchievements(int c)
    {
        if (AchievementsMod.Instance == null) return;
        if (c == 1) AchievementsMod.Instance.Unlock("AMBUSH_1");
        if (c == 5) AchievementsMod.Instance.Unlock("AMBUSH_5");
        if (c == 10) AchievementsMod.Instance.Unlock("AMBUSH_10");
        if (c == 20) AchievementsMod.Instance.Unlock("AMBUSH_20");
        if (c == 50) AchievementsMod.Instance.Unlock("AMBUSH_50");
        if (c == 100) AchievementsMod.Instance.Unlock("AMBUSH_100");
        if (c == 101) AchievementsMod.Instance.Unlock("AMBUSH_101");
    }

    private void ExecuteTacticalAmbush(int s, int t, int j, int p, int c)
    {
        Player player = Player.Get();
        if (Random.value < 0.005f) { TriggerTacticLegendary(); return; }

        if (player.m_SwimController != null && player.m_SwimController.IsSwimming())
        {
            TriggerTacticAquatic();
            return;
        }

        if (s >= 2 && t == 0 && j == 0) { TriggerTacticSilent(s, t); return; }

        if (s >= 4) TriggerTacticDistraction(s, t, j, p, c);
        else
        {
            SpawnGroup(AI.AIID.Spearman, s, 20f);
            if (t > 0) SpawnGroup(AI.AIID.Thug, t, 22f);
            if (j > 0) SpawnGroup(AI.AIID.Jaguar, j, 25f);
            if (p > 0) SpawnGroup(AI.AIID.Puma, p, 25f);
            if (c > 0) SpawnGroup(AI.AIID.BlackCaiman, c, 15f);
        }
    }
#endregion

    #region TÁCTICAS DE COMBATE
    private void TriggerTacticDistraction(int s, int t, int j, int p, int c)
    {
        int northS = s / 2;
        int southS = s - northS;
        SpawnGroup(AI.AIID.Spearman, northS, 25f, Vector3.forward);
        RealisticDifficulty.Instance.StartCoroutine(DelayedSpawn(4f, () => {
            SpawnGroup(AI.AIID.Spearman, southS, 25f, Vector3.back);
            if (t > 0) SpawnGroup(AI.AIID.Thug, t, 26f);
            if (j > 0) SpawnGroup(AI.AIID.Jaguar, j, 28f);
        }));

        // DISPARAR EL LOGRO CON RETRASO DE 10 SEGUNDOS
        RealisticDifficulty.Instance.StartCoroutine(DelayedAmbushAchievement("AMBUSH_DISTRACTION", 10f));
    }

    private void TriggerTacticSilent(int s, int t)
    {
        SpawnGroup(AI.AIID.Spearman, 2, 8f, -Player.Get().transform.forward);
        if (s > 2 || t > 0)
        {
            SpawnGroup(AI.AIID.Spearman, s - 2, 30f, Vector3.forward);
            SpawnGroup(AI.AIID.Jaguar, 1, 31f, Vector3.forward);
        }

        // DISPARAR EL LOGRO CON RETRASO DE 10 SEGUNDOS
        RealisticDifficulty.Instance.StartCoroutine(DelayedAmbushAchievement("AMBUSH_SILENT", 10f));
    }

    private void TriggerTacticAquatic()
    {
        SpawnGroup(AI.AIID.Spearman, 4, 30f);
        SpawnGroup(AI.AIID.BlackCaiman, 2, 10f);
    }

    private void TriggerTacticLegendary()
    {
        SpawnEnPoint(AI.AIID.Spearman, Player.Get().transform.position + Vector3.forward * 20f);
        SpawnEnPoint(AI.AIID.Spearman, Player.Get().transform.position + Vector3.forward * 20f);
        SpawnEnPoint(AI.AIID.Spearman, Player.Get().transform.position + Vector3.forward * 20f);
        SpawnEnPoint(AI.AIID.Spearman, Player.Get().transform.position + Vector3.forward * 20f);
        SpawnEnPoint(AI.AIID.Jaguar, Player.Get().transform.position + Vector3.left * 18f);
        SpawnEnPoint(AI.AIID.Jaguar, Player.Get().transform.position + Vector3.left * 18f);
        SpawnEnPoint(AI.AIID.Jaguar, Player.Get().transform.position + Vector3.left * 18f);
        SpawnEnPoint(AI.AIID.AlbinoCaiman, Player.Get().transform.position + Vector3.right * 15f);

        // DISPARAR EL LOGRO CON RETRASO DE 10 SEGUNDOS
        RealisticDifficulty.Instance.StartCoroutine(DelayedAmbushAchievement("AMBUSH_LEGENDARY", 10f));
    }
    #endregion

    #region UTILIDADES DE SPAWN
    private void SpawnEnPoint(AI.AIID id, Vector3 pos)
    {
        GameObject prefab = GreenHellGame.Instance.GetPrefab(id.ToString());
        if (prefab == null) return;
        pos.y = MainLevel.GetTerrainY(pos);
        GameObject enemy = Object.Instantiate(prefab, pos, Quaternion.identity);
        AI ai = enemy.GetComponent<AI>();
        if (ai != null)
        {
            DamageInfo info = new DamageInfo { m_Damage = 0.01f, m_Damager = Player.Get().gameObject, m_Position = pos };
            ai.TakeDamage(info);
        }
    }

    private void SpawnGroup(AI.AIID id, int count, float dist, Vector3? direction = null)
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 offset = direction.HasValue ? direction.Value : Random.onUnitSphere;
            Vector3 pos = Player.Get().transform.position + (offset.normalized * dist) + (Random.insideUnitSphere * 2f);
            SpawnEnPoint(id, pos);
        }
    }

    private IEnumerator DelayedSpawn(float delay, System.Action action)
    {
        yield return new WaitForSeconds(delay);
        action.Invoke();
    }
    #endregion
    // ====================== Funciones de Ambushes ====================== //

    public void Reset() => triggeredCells.Clear();
}
