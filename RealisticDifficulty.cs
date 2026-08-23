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

    [Serializable]
    public class SaveData
    {
        public float secondsStarving = 0f;
        public int ambushesSurvived = 0; // Contador de emboscadas sobrevividas
        public bool isRealisticMode = false; // Detectar si estamos en el modo Realista

        //private RealTimeMap mapFeature;

        // Contador de animales para habilidades de caza
        public int totalAnimalsKilled = 0;

        public List<string> villagesVisited = new List<string>();

        // Registro de albinos encontrados por save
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
    private string currentModePrefix = "SP";
    private string currentSaveName = null;
    private float nextSaveIdentityCheck = 0f;
    private bool saveIdentityWarningLogged = false;
    private BodilyNeedsSystem bodilyNeedsSystem;

    //private RealTimeMap mapFeature;

    public void Start()
    {
        Instance = this;
        NormalizeSessionData();
        saveSystem = new SaveSystem();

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
        bodilyNeedsSystem = BodilyNeedsSystem.Initialize(this.gameObject);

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
        string modePrefix;
        int detectedSlot;
        string saveName;
        if (TryGetActiveSaveIdentity(out modePrefix, out detectedSlot, out saveName))
        {
            ConfigureActiveSave(detectedSlot, modePrefix, saveName);
        }
        else
        {
            ConfigureActiveSave(slotIndex, SaveSystem.GetCurrentModePrefix(), "callback-slot-" + slotIndex);
        }
    }

    private bool TryGetActiveSaveIdentity(out string modePrefix, out int slot, out string saveName)
    {
        modePrefix = null;
        slot = -1;
        saveName = SaveGame.s_MainSaveName;
        if (string.IsNullOrEmpty(saveName)) return false;

        string name = System.IO.Path.GetFileNameWithoutExtension(saveName);
        string digits;
        if (name.StartsWith(SaveGame.SP_SLOT_NAME, StringComparison.OrdinalIgnoreCase))
        {
            modePrefix = "SP";
            digits = name.Substring(SaveGame.SP_SLOT_NAME.Length);
        }
        else if (name.StartsWith(SaveGame.MP_SLOT_NAME, StringComparison.OrdinalIgnoreCase))
        {
            modePrefix = "MP";
            digits = name.Substring(SaveGame.MP_SLOT_NAME.Length);
        }
        else
        {
            return false;
        }

        return int.TryParse(digits, out slot) && slot >= 0;
    }

    private void ConfigureActiveSave(int slotIndex, string modePrefix, string saveName)
    {
        if (currentSlot == slotIndex && currentModePrefix == modePrefix && currentSaveName == saveName) return;

        currentSlot = slotIndex;
        currentModePrefix = modePrefix;
        currentSaveName = saveName;
        saveIdentityWarningLogged = false;
        sessionData = saveSystem.Load<SaveData>(slotIndex, modePrefix);
        NormalizeSessionData();

        if (bodilyNeedsSystem != null)
        {
            bodilyNeedsSystem.ConfigureSaveSlot(slotIndex, modePrefix);
        }

        // RESETEAR EL TRACKER DE CADÁVERES AQUÍ
        CorpseTracker tracker = this.gameObject.GetComponent<CorpseTracker>();
        if (tracker != null)
        {
            tracker.ConfigureSaveSlot(slotIndex, modePrefix);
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
        Debug.Log("RealisticMod: save ativo configurado: " + modePrefix + " slot " + slotIndex + " (" + saveName + ").");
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
        if (sessionData.villagesVisited == null) sessionData.villagesVisited = new List<string>();
        if (sessionData.albinosFound == null) sessionData.albinosFound = new List<string>();
        if (sessionData.activePipes == null) sessionData.activePipes = new List<SaveData.AqueductData>();
        if (sessionData.activeVoltaLamps == null) sessionData.activeVoltaLamps = new List<SaveData.VoltaLampData>();
    }

    public void Update()
    {
        if (Player.Get() == null) return;

        if (Time.unscaledTime >= nextSaveIdentityCheck)
        {
            nextSaveIdentityCheck = Time.unscaledTime + 1f;
            string modePrefix;
            int slot;
            string saveName;
            if (TryGetActiveSaveIdentity(out modePrefix, out slot, out saveName))
            {
                ConfigureActiveSave(slot, modePrefix, saveName);
            }
            else if (!saveIdentityWarningLogged)
            {
                saveIdentityWarningLogged = true;
                Debug.LogWarning("RealisticMod: save ativo ainda não identificado; persistência aguardando SPSlot/MPSlot.");
            }
        }

        // F4: diagnóstico de coordenadas; apenas registra posição e GPS no log.
        if (UnityEngine.Input.GetKeyDown(KeyCode.F4))
        {
            Vector3 p = Player.Get().transform.position;
            int lat, lon;
            Player.Get().GetGPSCoordinates(out lat, out lon);
            Debug.Log($"COORDENADA GPS {lat}W {lon}S: new Vector3({p.x:F2}f, {p.y:F2}f, {p.z:F2}f)");
        }

        // Ejecución de features de estrés y supervivencia
        decayFeature.UpdateStress(Player.Get().transform.position);
        ambushFeature.Check(decayFeature);
        survivalFeature.Update(ref sessionData.secondsStarving, currentSlot);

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
        saveSystem.Save(currentSlot, currentModePrefix, sessionData);
        if (bodilyNeedsSystem != null) bodilyNeedsSystem.OnSave();
    }

    public void OnSaveAndQuit()
    {
        saveSystem.Save(currentSlot, currentModePrefix, sessionData);
        if (bodilyNeedsSystem != null) bodilyNeedsSystem.OnSave();
    }
}
