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
    private Texture2D _breezeTexture;

    // --- ESTADÍSTICAS PERSISTENTES ---
    public int totalKills = 0;
    public int trackingLevel = 0;
    public Dictionary<string, int> extinctionCounters = new Dictionary<string, int>();
    private int _lastDayReduced = 0;

    // --- VARIABLES DE ACECHO ---
    private float _stationaryTimer = 0f;
    private Vector3 _lastPosition;
    private List<AI> _nearbyAnimals = new List<AI>();
    private Dictionary<int, string> _assignedGenders = new Dictionary<int, string>();
    private Dictionary<int, string> _aiStates = new Dictionary<int, string>();
    private float _scanTimer = 0f;
    private bool _isAcechando = false;
    private AI _targetAI = null;

    private const int POPULATION_LIMIT = 50;

    void Awake() { Instance = this; }
    void Start() { LoadData(); _lastPosition = Player.Get() != null ? Player.Get().transform.position : Vector3.zero; }

    void Update()
    {
        if (Player.Get() == null) return;

        UpdatePopulationRecovery();

        bool hasApexLogro = IsAchievementUnlocked("APEX_PREDATOR");
        bool canHunt = trackingLevel >= 2 && IsAchievementUnlocked("HUNTING_INSTINCT_2");

        if (!canHunt)
        {
            if (_isAcechando) StopAcechar();
            return;
        }

        // Lógica de activación
        float speed = Vector3.Distance(Player.Get().transform.position, _lastPosition);
        bool isHoldingCtrl = UnityEngine.Input.GetKey(KeyCode.LeftControl);

        bool movementCheck = hasApexLogro ? true : (speed < 0.01f);
        float activationTime = hasApexLogro ? 2f : 5f;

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

            if (hasApexLogro) HandleAimbot();
        }
        else { _isAcechando = false; }
    }

    private void HandleAimbot()
    {
        try
        {
            if (UnityEngine.Input.GetMouseButton(0))
            {
                if (_targetAI == null || _targetAI.IsDead() || Vector3.Distance(Player.Get().transform.position, _targetAI.transform.position) > 25f)
                {
                    _targetAI = _nearbyAnimals.Where(a => a != null && !a.IsDead())
                                             .OrderBy(a => Vector3.Distance(Player.Get().transform.position, a.transform.position))
                                             .FirstOrDefault();
                }

                if (_targetAI != null)
                {
                    Vector3 targetPos = _targetAI.transform.position + Vector3.up * 0.5f;
                    Vector3 targetDir = targetPos - Camera.main.transform.position;
                    Quaternion lookRot = Quaternion.LookRotation(targetDir);

                    if (Player.Get().gameObject != null)
                    {
                        Player.Get().transform.rotation = Quaternion.Slerp(Player.Get().transform.rotation, Quaternion.Euler(0, lookRot.eulerAngles.y, 0), Time.deltaTime * 5f);
                    }
                }
            }
            else { _targetAI = null; }
        }
        catch (Exception)
        {
            float sosX = UnityEngine.Random.Range(-20f, 20f);
            float sosY = UnityEngine.Random.Range(-20f, 20f);
            CursorManager.Get()?.SetCursor(CursorManager.TYPE.Normal);
        }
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
                else
                {
                    _aiStates[id] = "Alert";
                    DamageInfo info = new DamageInfo();
                    info.m_Damage = 0.01f;
                    info.m_Damager = Player.Get().gameObject;
                    info.m_Position = ai.transform.position;
                    ai.TakeDamage(info);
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

        foreach (AI ai in aiManager.m_ActiveAIs)
        {
            if (ai != null && !ai.IsDead() && Vector3.Distance(Player.Get().transform.position, ai.transform.position) <= 25f)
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
        SetLayerRecursive(ai.gameObject, active ? 14 : LayerMask.NameToLayer("AI"));
        foreach (Material mat in ai.m_Renderer.materials)
        {
            if (active) { mat.EnableKeyword("_EMISSION"); mat.SetColor("_EmissionColor", Color.red * 0.6f); }
            else { mat.SetColor("_EmissionColor", Color.black); mat.DisableKeyword("_EMISSION"); }
        }
    }

    private void StopAcechar()
    {
        _isAcechando = false;
        foreach (AI ai in _nearbyAnimals) if (ai != null) ApplyAnimalGlow(ai, false);
        _nearbyAnimals.Clear();
        _aiStates.Clear();
        _targetAI = null;
    }

    private void SetLayerRecursive(GameObject obj, int layer)
    {
        if (obj == null) return;
        obj.layer = layer;
        foreach (Transform child in obj.transform) SetLayerRecursive(child.gameObject, layer);
    }

    private void UpdateLevels()
    {
        if (totalKills >= 20) trackingLevel = 1;
        if (totalKills >= 50) trackingLevel = 2;
        if (totalKills >= 100) trackingLevel = 3;

        if (AchievementsMod.Instance != null)
        {
            if (trackingLevel >= 1) AchievementsMod.Instance.Unlock("HUNTING_INSTINCT");
            if (totalKills >= 20) AchievementsMod.Instance.Unlock("HUNTER_MASTER");

            if (trackingLevel >= 2) AchievementsMod.Instance.Unlock("HUNTING_INSTINCT_2");
            if (totalKills >= 50) AchievementsMod.Instance.Unlock("MID_HUNTER");

            if (totalKills >= 100) { AchievementsMod.Instance.Unlock("HUNTING_INSTINCT_3"); AchievementsMod.Instance.Unlock("GREAT_HUNTER"); }
            if (totalKills >= 1000) AchievementsMod.Instance.Unlock("APEX_PREDATOR");
        }
        SaveData();
    }

    private string GetSaveFilePath()
    {
        string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RealisticMod", "saves");
        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
        string prefix = MainMenuChooseMode.s_DisplayMode == MainMenuChooseMode.MainMenuChooseModeType.Multiplayer ? "MPSlot" : "SPSlot";
        string fileName = SaveGame.s_MainSaveName;
        string slotNum = "0";
        if (!string.IsNullOrEmpty(fileName)) foreach (char c in fileName) if (char.IsDigit(c)) { slotNum = c.ToString(); break; }
        return Path.Combine(folder, $"{prefix}{slotNum}.ini");
    }

    private void SaveData()
    {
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
        catch { }
    }

    private void LoadData()
    {
        try
        {
            string path = GetSaveFilePath();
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
        catch { totalKills = 0; }
        UpdateLevels();
    }

    [HarmonyPatch(typeof(DeadBody), "OnEnable")]
    class Patch_DeadBody_Tracking
    {
        static void Postfix(DeadBody __instance)
        {
            if (__instance == null || Instance == null) return;

            Instance.totalKills++;
            // EXTRAER EL NOMBRE DEL ENUM DE FORMA SEGURA
            string speciesRaw = __instance.m_AIID.ToString();

            if (speciesRaw != "None")
            {
                if (!Instance.extinctionCounters.ContainsKey(speciesRaw))
                    Instance.extinctionCounters[speciesRaw] = 0;

                Instance.extinctionCounters[speciesRaw]++;
            }

            if (!trackedCorpses.Contains(__instance.gameObject))
                trackedCorpses.Add(__instance.gameObject);

            Instance.UpdateLevels();
        }
    }

    public void ResetAndLoad() { StopAcechar(); trackedCorpses.Clear(); LoadData(); }

    private bool IsAchievementUnlocked(string id)
    {
        if (AchievementsMod.Instance == null) return false;
        return AchievementsMod.Instance.AllAchievements.Any(a => a.ID == id && a.Unlocked);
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

            bool isApex = IsAchievementUnlocked("APEX_PREDATOR");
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