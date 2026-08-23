using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AIs;
using HarmonyLib;
using UnityEngine;

public class CorpseTracker : MonoBehaviour
{
    private static CorpseTracker Instance;
    private static List<GameObject> trackedCorpses = new List<GameObject>();
    private static HashSet<int> countedAIs = new HashSet<int>();
    private Texture2D _breezeTexture;
    private Dictionary<int, Material[]> _originalAnimalMaterials = new Dictionary<int, Material[]>();
    private Dictionary<int, Material[]> _glowAnimalMaterials = new Dictionary<int, Material[]>();

    // --- ESTADÍSTICAS PERSISTENTES ---
    public int totalKills = 0;
    public int trackingLevel = 0;
    public Dictionary<string, int> extinctionCounters = new Dictionary<string, int>();
    private int _lastDayReduced = 0;
    private int currentSlot = -1;
    private string currentModePrefix = "SP";

    // --- VARIABLES DE ACECHO ---
    private float _stationaryTimer = 0f;
    private Vector3 _lastPosition;
    private List<AI> _nearbyAnimals = new List<AI>();
    private Dictionary<int, string> _assignedGenders = new Dictionary<int, string>();
    private Dictionary<int, string> _aiStates = new Dictionary<int, string>();
    private float _scanTimer = 0f;
    private bool _isAcechando = false;

    private const int POPULATION_LIMIT = 50;

    void Awake() { Instance = this; }
    void Start() { _lastPosition = Player.Get() != null ? Player.Get().transform.position : Vector3.zero; }

    void Update()
    {
        if (Player.Get() == null) return;

        UpdatePopulationRecovery();

        bool hasApexSkill = totalKills >= 1000;
        bool canHunt = trackingLevel >= 2;

        if (!canHunt)
        {
            if (_isAcechando) StopAcechar();
            return;
        }

        // Lógica de activación
        float speed = Vector3.Distance(Player.Get().transform.position, _lastPosition);
        bool isHoldingCtrl = UnityEngine.Input.GetKey(KeyCode.LeftControl);

        bool movementCheck = hasApexSkill ? true : (speed < 0.01f);
        float activationTime = hasApexSkill ? 2f : 5f;

        if (isHoldingCtrl && movementCheck)
        {
            _stationaryTimer += Time.deltaTime;
        }
        else
        {
            if (_isAcechando) StopAcechar();
            _stationaryTimer = 0f;
        }
        _lastPosition = Player.Get().transform.position;

        if (_stationaryTimer >= activationTime)
        {
            _isAcechando = true;
            _scanTimer += Time.deltaTime;
            if (_scanTimer >= 0.4f)
            {
                ScanNearbyAnimals();
                UpdateAIStates();
                _scanTimer = 0f;
            }

        }
        else { _isAcechando = false; }
    }

    private void UpdateAIStates()
    {
        Vector3 playerPos = Player.Get().transform.position;
        foreach (AI ai in _nearbyAnimals.ToList())
        {
            if (ai == null) continue;
            int id = ai.gameObject.GetInstanceID();
            float dist = Vector3.Distance(playerPos, ai.transform.position);

            string currentState = _aiStates.ContainsKey(id) ? _aiStates[id] : "Calm";

            if (ai.m_HealthModule != null && ai.m_HealthModule.m_TimeSinceLastDamage < 8f)
            {
                _aiStates[id] = "Fleeing";
            }
            else if (dist < 8f) // Menor a 8M hacemos que el animal sienta la presencia y huya
            {
                if (currentState == "Fleeing") _aiStates[id] = "Alert";
                else if (currentState != "Alert")
                {
                    _aiStates[id] = "Alert";
                    // Pulso único e anônimo para provocar a resposta de ameaça
                    // que a IA nativa não oferece neste contexto.
                    DamageInfo stimulus = new DamageInfo();
                    stimulus.m_Damage = 0.01f;
                    stimulus.m_Damager = null;
                    stimulus.m_Position = ai.transform.position;
                    ai.TakeDamage(stimulus);
                }
            }
            else
            {
                if (currentState == "Fleeing") _aiStates[id] = "Alert";
                else _aiStates[id] = "Calm";
            }
        }
    }

    private void UpdatePopulationRecovery()
    {
        if (MainLevel.Instance == null || MainLevel.Instance.m_TODSky == null) return;
        int currentDay = MainLevel.Instance.m_TODSky.Cycle.Day;
        if (_lastDayReduced == 0) { _lastDayReduced = currentDay; return; }

        if (currentDay - _lastDayReduced >= 2)
        {
            foreach (string key in extinctionCounters.Keys.ToList())
                if (extinctionCounters[key] > 0) extinctionCounters[key]--;
            _lastDayReduced = currentDay;
            SaveData();
        }
    }

    private void ScanNearbyAnimals()
    {
        AIManager aiManager = AIManager.Get();
        if (aiManager == null || aiManager.m_ActiveAIs == null) return;

        Vector3 playerPos = Player.Get().transform.position;
        for (int i = _nearbyAnimals.Count - 1; i >= 0; i--)
        {
            AI existing = _nearbyAnimals[i];
            if (existing == null || existing.IsDead() || Vector3.Distance(playerPos, existing.transform.position) > 25f)
            {
                if (existing != null) ApplyAnimalGlow(existing, false);
                if (existing != null)
                {
                    int existingId = existing.gameObject.GetInstanceID();
                    _aiStates.Remove(existingId);
                    _assignedGenders.Remove(existingId);
                }
                _nearbyAnimals.RemoveAt(i);
            }
        }

        foreach (AI ai in aiManager.m_ActiveAIs)
        {
            if (ai != null && !ai.IsDead() && Vector3.Distance(playerPos, ai.transform.position) <= 25f)
            {
                int id = ai.gameObject.GetInstanceID();
                if (!_nearbyAnimals.Contains(ai))
                {
                    _nearbyAnimals.Add(ai);
                    ApplyAnimalGlow(ai, true);
                    if (!_assignedGenders.ContainsKey(id))
                        _assignedGenders[id] = UnityEngine.Random.value > 0.5f ? "Male" : "Female";
                }
            }
        }
    }

    private string SanitizeName(string rawName)
    {
        if (string.IsNullOrEmpty(rawName)) return "Unknown";

        // Reglas de sanitización para nombres compuestos
        if (rawName.Contains("CaimanLizard")) return "Lizard";
        if (rawName.Contains("BlackCaiman") || rawName.Contains("AlbinoCaiman")) return "Caiman";
        if (rawName.Contains("PoisonDartFrog")) return "Frog";
        if (rawName.Contains("RedFootedTortoise")) return "Tortoise";
        if (rawName.Contains("GoliathBirdEater")) return "Spider";
        if (rawName.Contains("SouthAmericanRattlesnake")) return "Snake";

        return rawName.Replace(" ", "");
    }

    private void ApplyAnimalGlow(AI ai, bool active)
    {
        if (ai == null || ai.m_Renderer == null) return;
        int id = ai.gameObject.GetInstanceID();
        if (active)
        {
            if (_glowAnimalMaterials.ContainsKey(id)) return;
            Material[] originals = ai.m_Renderer.sharedMaterials;
            Material[] glow = new Material[originals.Length];
            for (int i = 0; i < originals.Length; i++)
            {
                if (originals[i] == null) continue;
                glow[i] = new Material(originals[i]);
                glow[i].EnableKeyword("_EMISSION");
                if (glow[i].HasProperty("_EmissionColor")) glow[i].SetColor("_EmissionColor", Color.red * 0.6f);
            }
            _originalAnimalMaterials[id] = originals;
            _glowAnimalMaterials[id] = glow;
            ai.m_Renderer.sharedMaterials = glow;
        }
        else
        {
            Material[] originals;
            if (_originalAnimalMaterials.TryGetValue(id, out originals)) ai.m_Renderer.sharedMaterials = originals;
            Material[] glow;
            if (_glowAnimalMaterials.TryGetValue(id, out glow))
                foreach (Material mat in glow) if (mat != null) Destroy(mat);
            _originalAnimalMaterials.Remove(id);
            _glowAnimalMaterials.Remove(id);
        }
    }

    private void StopAcechar()
    {
        _isAcechando = false;
        foreach (AI ai in _nearbyAnimals) if (ai != null) ApplyAnimalGlow(ai, false);
        foreach (Material[] materials in _glowAnimalMaterials.Values)
            foreach (Material mat in materials) if (mat != null) Destroy(mat);
        _originalAnimalMaterials.Clear();
        _glowAnimalMaterials.Clear();
        _nearbyAnimals.Clear();
        _aiStates.Clear();
        _assignedGenders.Clear();
    }

    private void UpdateLevels()
    {
        if (totalKills >= 20) trackingLevel = 1;
        if (totalKills >= 50) trackingLevel = 2;
        if (totalKills >= 100) trackingLevel = 3;

        SaveData();
    }

    private string GetSaveFilePath()
    {
        string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RealisticMod", "trackers");
        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
        return Path.Combine(folder, currentModePrefix + "_slot" + currentSlot + ".ini");
    }

    private string GetLegacySaveFilePath()
    {
        string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RealisticMod", "saves");
        return Path.Combine(folder, currentModePrefix + "Slot" + currentSlot + ".ini");
    }

    private void MigrateLegacyDataIfNeeded(string isolatedPath)
    {
        if (File.Exists(isolatedPath)) return;

        string legacyPath = GetLegacySaveFilePath();
        if (!File.Exists(legacyPath)) return;

        string legacyContents = File.ReadAllText(legacyPath);
        if (legacyContents.IndexOf("[HunterSkill]", StringComparison.OrdinalIgnoreCase) < 0) return;

        string isolatedFolder = Path.GetDirectoryName(isolatedPath);
        if (!Directory.Exists(isolatedFolder)) Directory.CreateDirectory(isolatedFolder);
        File.Copy(legacyPath, isolatedPath, false);
        Debug.Log("CorpseTracker: dados antigos importados para " + currentModePrefix + " slot " + currentSlot + ".");
    }

    private void SaveData()
    {
        if (currentSlot < 0) return;
        try
        {
            using (StreamWriter sw = new StreamWriter(GetSaveFilePath()))
            {
                sw.WriteLine("[HunterSkill]");
                sw.WriteLine($"totalKills={totalKills}");
                sw.WriteLine($"trackingLevel={trackingLevel}");
                sw.WriteLine($"lastDayReduced={_lastDayReduced}");
                sw.WriteLine("[ExtinctionCounters]");
                foreach (var entry in extinctionCounters)
                {
                    // Forzamos que la llave sea un string limpio
                    string speciesKey = entry.Key.ToString().Trim();
                    if (speciesKey != "None")
                        sw.WriteLine($"{speciesKey}={entry.Value}");
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogError("CorpseTracker: falha ao salvar dados: " + e.Message);
        }
    }

    private void LoadData()
    {
        try
        {
            string path = GetSaveFilePath();
            MigrateLegacyDataIfNeeded(path);
            if (File.Exists(path))
            {
                extinctionCounters.Clear();
                string[] lines = File.ReadAllLines(path);
                string currentSection = "";
                foreach (string line in lines)
                {
                    string cleanLine = line.Trim();
                    if (string.IsNullOrEmpty(cleanLine)) continue;
                    if (cleanLine.StartsWith("[") && cleanLine.EndsWith("]")) { currentSection = cleanLine; continue; }

                    string[] parts = cleanLine.Split('=');
                    if (parts.Length < 2) continue;
                    string key = parts[0].Trim();
                    string val = parts[1].Trim();

                    if (currentSection == "[HunterSkill]")
                    {
                        if (key == "totalKills") totalKills = int.Parse(val);
                        if (key == "trackingLevel") trackingLevel = int.Parse(val);
                        if (key == "lastDayReduced") _lastDayReduced = int.Parse(val);
                    }
                    else if (currentSection == "[ExtinctionCounters]")
                    {
                        if (key != "None") extinctionCounters[key] = int.Parse(val);
                    }
                }
            }
        }
        catch (Exception e)
        {
            SaveSystem.PreserveCorruptFile(GetSaveFilePath());
            totalKills = 0;
            trackingLevel = 0;
            _lastDayReduced = 0;
            extinctionCounters.Clear();
            Debug.LogError("CorpseTracker: falha ao carregar dados; estado reiniciado com segurança: " + e.Message);
        }
        UpdateLevels();
    }

    [HarmonyPatch(typeof(AI), "OnDie")]
    class Patch_AI_OnDie
    {
        static void Postfix(AI __instance)
        {
            if (__instance == null || Instance == null || Player.Get() == null) return;
            int id = __instance.gameObject.GetInstanceID();
            if (countedAIs.Contains(id)) return;

            DamageInfo lastDamage = __instance.m_LastDamageInfo;
            GameObject damager = lastDamage != null ? lastDamage.m_Damager : null;
            Player player = Player.Get();
            bool killedByPlayer = damager != null &&
                (damager == player.gameObject || damager.transform.IsChildOf(player.transform));
            if (!killedByPlayer) return;

            countedAIs.Add(id);
            Instance.totalKills++;
            string speciesRaw = __instance.m_ID.ToString();
            if (speciesRaw != "None")
            {
                if (!Instance.extinctionCounters.ContainsKey(speciesRaw)) Instance.extinctionCounters[speciesRaw] = 0;
                Instance.extinctionCounters[speciesRaw]++;
            }
            Instance.UpdateLevels();
            Debug.Log("CorpseTracker: morte confirmada do jogador: " + speciesRaw + ".");
        }
    }

    [HarmonyPatch(typeof(DeadBody), "OnEnable")]
    class Patch_DeadBody_Tracking
    {
        static void Postfix(DeadBody __instance)
        {
            if (__instance == null || Instance == null) return;

            if (!trackedCorpses.Contains(__instance.gameObject))
                trackedCorpses.Add(__instance.gameObject);
        }
    }

    public void ConfigureSaveSlot(int slot, string modePrefix)
    {
        currentSlot = slot;
        currentModePrefix = modePrefix;
        StopAcechar();
        trackedCorpses.Clear();
        countedAIs.Clear();
        totalKills = 0;
        trackingLevel = 0;
        _lastDayReduced = 0;
        extinctionCounters.Clear();
        LoadData();
        Debug.Log("CorpseTracker: save isolado configurado para " + modePrefix + " slot " + slot + ".");
    }

    void OnDisable()
    {
        StopAcechar();
        trackedCorpses.Clear();
        countedAIs.Clear();
        if (_breezeTexture != null) Destroy(_breezeTexture);
        _breezeTexture = null;
        if (Instance == this) Instance = null;
    }

    void OnGUI()
    {
        if (Player.Get() == null || trackingLevel < 1) return;
        if (_breezeTexture == null) { _breezeTexture = new Texture2D(1, 1); _breezeTexture.SetPixel(0, 0, Color.white); _breezeTexture.Apply(); }

        if (_isAcechando)
        {
            GUIStyle statusStyle = new GUIStyle(GUI.skin.label) { fontSize = 36, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.BoldAndItalic, font = Font.CreateDynamicFontFromOSFont("Ink Free", 36) };
            statusStyle.normal.textColor = Color.red;
            GUI.Label(new Rect(0, (Screen.height / 2) + 150, Screen.width, 50), "• HUNTING •", statusStyle);

            bool isApex = totalKills >= 1000;
            foreach (AI animal in _nearbyAnimals)
            {
                if (animal == null || animal.IsDead()) continue;
                Vector3 screenPos = Camera.main.WorldToScreenPoint(animal.transform.position + Vector3.up * 1.5f);
                if (screenPos.z <= 0) continue;

                int aiID = animal.gameObject.GetInstanceID();
                string speciesName = animal.m_ID.ToString();
                int kills = extinctionCounters.ContainsKey(speciesName) ? extinctionCounters[speciesName] : 0;
                int remaining = POPULATION_LIMIT - kills;
                float dist = Vector3.Distance(Player.Get().transform.position, animal.transform.position);

                // --- INFO DE POBLACIÓN ---
                string popText = remaining <= 1 ? "IN EXTINCTION" : (remaining <= 10 ? "IN DANGER" : (remaining <= 25 ? "Low Population" : "Abundant"));
                Color popColor = remaining <= 1 ? Color.magenta : (remaining <= 10 ? Color.red : (remaining <= 25 ? Color.yellow : Color.green));

                string mood = _aiStates.ContainsKey(aiID) ? _aiStates[aiID] : "Calm";
                Color moodColor = mood == "Fleeing" ? Color.red : (mood == "Alert" ? Color.yellow : Color.cyan);

                // TEXTO ULTRA PEQUEÑO (fontSize 11)
                GUIStyle infoStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
                infoStyle.normal.textColor = popColor;

                string gender = _assignedGenders.ContainsKey(aiID) ? _assignedGenders[aiID] : "Unknown";
                string sanitized = SanitizeName(speciesName);

                string fullInfo = isApex ? $"{sanitized} ({gender})\nDist: {dist:F1}m | <color=#{ColorUtility.ToHtmlStringRGB(moodColor)}>{mood}</color>\n{popText}" : popText;

                GUI.Label(new Rect(screenPos.x - 100, Screen.height - screenPos.y - 50, 200, 50), fullInfo, infoStyle);
            }
        }

        Vector3 pPos = Player.Get().transform.position;
        for (int i = trackedCorpses.Count - 1; i >= 0; i--)
        {
            GameObject c = trackedCorpses[i];
            if (c == null || !c.activeInHierarchy) { trackedCorpses.RemoveAt(i); continue; }
            float d = Vector3.Distance(pPos, c.transform.position);
            if (d < 35f && d > 1.5f)
            {
                DrawBreeze(pPos, c.transform.position, trackingLevel == 3 ? 12 : 5, trackingLevel == 3 ? Color.white : (trackingLevel == 2 ? new Color(1f, 0.85f, 0.3f) : new Color(1f, 0.95f, 0.8f)), trackingLevel == 3 ? 1f : (trackingLevel == 2 ? 0.7f : 0.4f), false);
            }
        }
        if (_isAcechando) foreach (AI a in _nearbyAnimals) if (a != null && !a.IsDead()) DrawBreeze(pPos, a.transform.position, 10, Color.red, 1.0f, true);
    }

    private void DrawBreeze(Vector3 start, Vector3 end, int density, Color color, float alpha, bool isLive)
    {
        float pulse = (Mathf.Sin(Time.time * (isLive ? 5f : 2f)) + 1f) / 2f;
        for (int step = 1; step <= density; step++)
        {
            float lerpVal = step / (float)density;
            Vector3 worldPoint = Vector3.Lerp(start, end, Mathf.Clamp01(lerpVal - ((Time.time * 0.4f) % 0.2f)));
            worldPoint.y += 0.5f + (Mathf.Sin(Time.time + step) * 0.15f);
            Vector3 sPos = Camera.main.WorldToScreenPoint(worldPoint);
            if (sPos.z > 0)
            {
                GUI.color = new Color(color.r, color.g, color.b, pulse * alpha * (1f - lerpVal));
                GUI.DrawTexture(new Rect(sPos.x, Screen.height - sPos.y, isLive ? 5 : 3, isLive ? 5 : 3), _breezeTexture);
            }
        }
        GUI.color = Color.white;
    }
}
