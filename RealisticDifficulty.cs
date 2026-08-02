// Propósito: Clase principal (Mod). Gestiona dificultad, contador de emboscadas y parches.
// Autor: Leuan
using System;
using System.Collections.Generic;
using AIs;
using HarmonyLib;
using UnityEngine;

public class RealisticDifficulty : Mod
{
    public static RealisticDifficulty Instance;

    public DecaySpawn decayFeature = new DecaySpawn();
    public Ambushes ambushFeature = new Ambushes();
    public Survival survivalFeature = new Survival();
    public SaveSystem saveSystem;
    public AchievementsMod achSystem = new AchievementsMod();

    [Serializable]
    public class SaveData
    {
        public float secondsStarving = 0f;
        public int ambushesSurvived = 0; // Contador de emboscadas sobrevividas
        public bool isRealisticMode = false; // Detectar si estamos en el modo Realista

        //private RealTimeMap mapFeature;

        // Contador de Animales (para logros y habilidades)
        public int totalAnimalsKilled = 0;

        // Registro de celdas exploradas (para logros)
        public List<string> discoveredCells = new List<string>();
        public List<string> villagesVisited = new List<string>();

        // Registro de albinos encontrados (para logros)
        public List<string> albinosFound = new List<string>();

        // --- NUEVA DATA PARA LJO_WATERPIPING ---
        [Serializable]
        public class AqueductData
        {
            public float sX, sY, sZ; // Inicio
            public float eX, eY, eZ; // Fin
            public bool isHidden = false; // Estado del camuflaje
            public bool waterStateKnown = false; // Compatibilidad: false en saves antiguos
            public bool hasWaterSource = false; // Persistir detección de agua entre cargas
        }
        public List<AqueductData> activePipes = new List<AqueductData>();

        [Serializable]
        public class VoltaLampData
        {
            public float x, y, z;
            public float rotationY;
        }
        public List<VoltaLampData> activeVoltaLamps = new List<VoltaLampData>();
    }

    public SaveData sessionData = new SaveData();
    private int currentSlot = -1;

    //private RealTimeMap mapFeature;

    public void Start()
    {
        Instance = this;
        NormalizeSessionData();
        saveSystem = new SaveSystem();
        achSystem.Initialize(this.gameObject);

        // Registrar el sistema de creación de emboscadas dinámicas
        /*if (this.gameObject.GetComponent<AmbushCreator>() == null)
        {
            this.gameObject.AddComponent<AmbushCreator>();
        }*/

        /*mapFeature = gameObject.GetComponent<RealTimeMap>();
        if (mapFeature == null)
        {
            mapFeature = gameObject.AddComponent<RealTimeMap>();
        }*/

        // --- Sistema de Build Menu ---
        if (this.gameObject.GetComponent<LJO_BuildMenu>() == null)
        {
            LJO_BuildMenu.Initialize(this.gameObject);
        }
        // -----------------------------------


        // --- NUEVO: Inicializar Sistema de Cañerías ---
        if (this.gameObject.GetComponent<LJO_WaterPiping>() == null)
        {
            LJO_WaterPiping.Initialize(this.gameObject);
        }

        if (this.gameObject.GetComponent<LJO_VoltaLamp>() == null)
        {
            LJO_VoltaLamp.Initialize(this.gameObject);
        }

        // Sistema de Necesidades
        BodilyNeedsSystem.Initialize(this.gameObject);

        // Añadir el rastreador de cadáveres
        if (this.gameObject.GetComponent<CorpseTracker>() == null)
        {
            this.gameObject.AddComponent<CorpseTracker>();
        }

        try
        {
            new Harmony("com.leuan.realisticmod.main").PatchAll();
            Debug.Log("RealisticMod: Ejecutado Correctamente");
        }
        catch (Exception e) { Debug.LogError("RealisticMod: [Error] Start: " + e.Message); }
    }

    public void OnReadSaveSlot(int slotIndex)
    {
        currentSlot = slotIndex;
        sessionData = saveSystem.Load<SaveData>(slotIndex);
        NormalizeSessionData();

        // RESETEAR EL TRACKER DE CADÁVERES AQUÍ
        CorpseTracker tracker = this.gameObject.GetComponent<CorpseTracker>();
        if (tracker != null)
        {
            tracker.ResetAndLoad();
        }

        // --- RECARGAR CAÑERÍAS GUARDADAS ---
        LJO_WaterPiping piping = this.gameObject.GetComponent<LJO_WaterPiping>();
        if (piping != null)
        {
            // Esperamos un segundo a que el mundo cargue para spawnear las líneas
            Invoke("ReloadEngineeringDelayed", 1.5f);
        }
        /*// RESETEAR EL MAPA AQUÍ
        if (mapFeature != null)
        {
            mapFeature.ResetMap(); // Esto asegura que isMapOpen sea false al iniciar
        }*/


        if (ambushFeature != null) ambushFeature.Reset();
    }

    private void ReloadEngineeringDelayed()
    {
        LJO_WaterPiping piping = this.gameObject.GetComponent<LJO_WaterPiping>();
        if (piping != null)
        {
            piping.LoadAllPipesFromSave();
        }

        LJO_VoltaLamp lamps = this.gameObject.GetComponent<LJO_VoltaLamp>();
        if (lamps != null)
        {
            lamps.LoadAllLampsFromSave();
        }
    }

    private void NormalizeSessionData()
    {
        if (sessionData == null) sessionData = new SaveData();
        if (sessionData.discoveredCells == null) sessionData.discoveredCells = new List<string>();
        if (sessionData.villagesVisited == null) sessionData.villagesVisited = new List<string>();
        if (sessionData.albinosFound == null) sessionData.albinosFound = new List<string>();
        if (sessionData.activePipes == null) sessionData.activePipes = new List<SaveData.AqueductData>();
        if (sessionData.activeVoltaLamps == null) sessionData.activeVoltaLamps = new List<SaveData.VoltaLampData>();
    }

    public void Update()
    {
        if (Player.Get() == null) return;

         // F1: Debug de Coordenadas (Muestra Vector3 y GPS para usar en el Creador o F3)
        if (UnityEngine.Input.GetKeyDown(KeyCode.F4))
        {
            Vector3 p = Player.Get().transform.position;
            int lat, lon;
            Player.Get().GetGPSCoordinates(out lat, out lon);
            Debug.Log($"COORDENADA GPS {lat}W {lon}S: new Vector3({p.x:F2}f, {p.y:F2}f, {p.z:F2}f)");
        }

        // F2: Restauración Total (HP, Nutrición, Energía y Limpieza al 100%)
        if (UnityEngine.Input.GetKeyDown(KeyCode.F5))
        {
            PlayerConditionModule cond = PlayerConditionModule.Get();
            if (cond != null)
            {
                cond.m_HP = cond.GetMaxHP();
                cond.m_Energy = cond.GetMaxEnergy();
                cond.m_Hydration = cond.GetMaxHydration();
                cond.m_NutritionCarbo = cond.GetMaxNutritionCarbo();
                cond.m_NutritionFat = cond.GetMaxNutritionFat();
                cond.m_NutritionProteins = cond.GetMaxNutritionProtein();
                cond.m_Stamina = cond.GetMaxStamina();
                cond.m_Dirtiness = 0f; // Limpia la mugre de las manos

                Debug.Log("RealisticMod: [Debug] Estadísticas restauradas al máximo.");
            }
        }

        // F8: Spawn Grappling Hook (Corregido)
        if (UnityEngine.Input.GetKeyDown(KeyCode.F8))
        {
            if (Player.Get() != null)
            {
                // Cambiamos 'GameObject' por 'Item' porque ItemsManager devuelve el componente directamente
                Item item = ItemsManager.Get().CreateItem(Enums.ItemID.grappling_hook_gun, true, Vector3.zero, Quaternion.identity);

                if (item != null)
                {
                // Si la mochila está llena, usamos item.gameObject para moverlo al mundo
                item.gameObject.transform.position = Player.Get().transform.position + Player.Get().transform.forward;
                Debug.Log("RealisticMod: Mochila llena, Grappling Hook soltado en el suelo.");
                }
            }
            Debug.Log("RealisticMod: [Debug] F8 ejecutado: Grappling Hook entregado.");
        }

        // Ejecución de features de estrés y supervivencia
        decayFeature.UpdateStress(Player.Get().transform.position);
        ambushFeature.Check(decayFeature);
        survivalFeature.Update(ref sessionData.secondsStarving, currentSlot);

        // Exploración
        TrackExploration();
    }

    private void TrackExploration()
    {
        if (Player.Get() == null) return;

        int lat, lon;
        Player.Get().GetGPSCoordinates(out lat, out lon);
        string cellID = $"{lat}W{lon}S";

        // Si es una celda nueva que nunca ha pisado en este slot
        if (!sessionData.discoveredCells.Contains(cellID))
        {
            sessionData.discoveredCells.Add(cellID);

            // Al explorar 560 celdas, otorgar el logro.
             if (sessionData.discoveredCells.Count == 560)
            {
                achSystem.Unlock("JUNGLE_EXPLORER");
            }
        }
    }

    void OnGUI()
    {
        if (ambushFeature != null && ambushFeature.villageMessageTimer > 0)
        {
            ambushFeature.villageMessageTimer -= Time.deltaTime;

            GUIStyle warningStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 36,
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.BoldAndItalic,
                font = Font.CreateDynamicFontFromOSFont("Ink Free", 36)
            };
            warningStyle.normal.textColor = Color.white;

            // Dibuja el texto en la parte superior-centro de la pantalla
            GUI.Label(new Rect(0, 100, Screen.width, 50), ambushFeature.villageMessage, warningStyle);
        }
    }

    public void OnSave()
    {
        NormalizeSessionData();
        saveSystem.Save(currentSlot, sessionData);
    }

    public void OnSaveAndQuit() => saveSystem.Save(currentSlot, sessionData);
}
