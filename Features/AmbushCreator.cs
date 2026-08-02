/*using System.IO;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Text;
using System.Globalization;
using AIs;

// Clases de datos
public class CoordinateData
{
    public float x, y, z;
    public int lat, lon;

    // Formato legible: X=1234.5f, Y=67.8f, Z=910.1f, GPS=45W 23S
    public string ToLine()
    {
        return string.Format(CultureInfo.InvariantCulture,
            "X={0}f, Y={1}f, Z={2}f, GPS={3}W {4}S",
            x, y, z, lat, lon);
    }

    public static CoordinateData FromLine(string line)
    {
        CoordinateData c = new CoordinateData();

        // Parsear X=valor
        c.x = ExtractFloat(line, "X=");
        c.y = ExtractFloat(line, "Y=");
        c.z = ExtractFloat(line, "Z=");

        // Parsear GPS=45W 23S
        int gpsIndex = line.IndexOf("GPS=");
        if (gpsIndex >= 0)
        {
            string gpsPart = line.Substring(gpsIndex + 4);
            int wIndex = gpsPart.IndexOf('W');
            int sIndex = gpsPart.IndexOf('S');
            c.lat = int.Parse(gpsPart.Substring(0, wIndex).Trim());
            c.lon = int.Parse(gpsPart.Substring(wIndex + 1, sIndex - wIndex - 1).Trim());
        }

        return c;
    }

    private static float ExtractFloat(string line, string key)
    {
        int start = line.IndexOf(key);
        if (start < 0) return 0f;
        start += key.Length;

        int end = start;
        while (end < line.Length && (char.IsDigit(line[end]) || line[end] == '.' || line[end] == '-'))
            end++;

        return float.Parse(line.Substring(start, end - start), CultureInfo.InvariantCulture);
    }
}

public class SpawnData
{
    public string EnemyType;
    public CoordinateData Pos;

    // Formato: Enemy=Spearman, X=1234.5f, Y=67.8f, Z=910.1f, GPS=45W 23S
    public string ToLine()
    {
        return "Enemy=" + EnemyType + ", " + Pos.ToLine();
    }

    public static SpawnData FromLine(string line)
    {
        SpawnData s = new SpawnData();

        // Extraer Enemy=Tipo
        int enemyStart = line.IndexOf("Enemy=") + 6;
        int enemyEnd = line.IndexOf(',', enemyStart);
        s.EnemyType = line.Substring(enemyStart, enemyEnd - enemyStart).Trim();

        // El resto es la coordenada
        s.Pos = CoordinateData.FromLine(line);

        return s;
    }
}

public class AmbushPoint
{
    public string Name;
    public List<CoordinateData> TriggerZones = new List<CoordinateData>();
    public List<SpawnData> Spawns = new List<SpawnData>();
}

public class AmbushCreator : MonoBehaviour
{
    private AmbushPoint currentAmbush = null;
    private bool showNameInput = false;
    private bool showEnemySelector = false;
    private string tempName = "Nueva Emboscada";
    private string savePath;
    private Vector2 scrollPos;
    private AI.AIID selectedEnemy = AI.AIID.Spearman;

    private float displayMessageTimer = 0f;
    private string displayMessage = "";

    void Start()
    {
        string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RealisticMod");
        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
        savePath = Path.Combine(folder, "custom_ambushes.ini");
    }

    void Update()
    {
        if (Player.Get() == null) return;

        if (UnityEngine.Input.GetKeyDown(KeyCode.F1))
        {
            if (showNameInput) { CancelCreation(); }
            else if (currentAmbush == null) showNameInput = true;
            else AddTriggerZone();
        }

        if (UnityEngine.Input.GetKeyDown(KeyCode.F2))
        {
            if (showEnemySelector) { showEnemySelector = false; }
            else if (currentAmbush != null) showEnemySelector = true;
        }

        if (UnityEngine.Input.GetKeyDown(KeyCode.F3) && currentAmbush != null)
        {
            SaveToIni();
        }

        UpdateInputState();
        if (displayMessageTimer > 0) displayMessageTimer -= Time.deltaTime;
    }

    private void CancelCreation()
    {
        showNameInput = false;
        showEnemySelector = false;
        currentAmbush = null;
        ShowScreenMessage("Creación Cancelada");
        ResetGameInput();
    }

    private void UpdateInputState()
    {
        bool isMenuOpen = showNameInput || showEnemySelector;
        if (CursorManager.Get() != null && isMenuOpen)
            CursorManager.Get().ShowCursor(true);
    }

    private void ResetGameInput()
    {
        if (CursorManager.Get() != null) CursorManager.Get().ShowCursor(false);
    }

    private void AddTriggerZone()
    {
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);
        Vector3 p = Player.Get().transform.position;
        currentAmbush.TriggerZones.Add(new CoordinateData { x = p.x, y = p.y, z = p.z, lat = lat, lon = lon });
        ShowScreenMessage("Trigger Añadido: " + lat + "W " + lon + "S");
    }

    private void ConfirmSpawn(AI.AIID type)
    {
        Vector3 p = Player.Get().transform.position;
        int lat, lon; Player.Get().GetGPSCoordinates(out lat, out lon);
        currentAmbush.Spawns.Add(new SpawnData
        {
            EnemyType = type.ToString(),
            Pos = new CoordinateData { x = p.x, y = p.y, z = p.z, lat = lat, lon = lon }
        });
        showEnemySelector = false;
        ShowScreenMessage(type.ToString() + " Spawn Configurado");
        ResetGameInput();
    }

    // ==================== GUARDADO INI ====================
    private void SaveToIni()
    {
        try
        {
            StringBuilder sb = new StringBuilder();

            // Si el archivo ya existe, leer contenido previo
            if (File.Exists(savePath))
            {
                sb.Append(File.ReadAllText(savePath));
                if (!sb.ToString().EndsWith("\n")) sb.AppendLine();
                sb.AppendLine(); // Línea en blanco entre emboscadas
            }

            // Header de la emboscada
            sb.AppendLine("; ========================================");
            sb.AppendLine("; Emboscada: " + currentAmbush.Name);
            sb.AppendLine("; Triggers: " + currentAmbush.TriggerZones.Count + " | Spawns: " + currentAmbush.Spawns.Count);
            sb.AppendLine("; ========================================");
            sb.AppendLine("[" + SanitizeName(currentAmbush.Name) + "]");

            // Triggers con comentario
            if (currentAmbush.TriggerZones.Count > 0)
            {
                sb.AppendLine("; Zonas de activación (el jugador entra aquí para activar)");
                for (int i = 0; i < currentAmbush.TriggerZones.Count; i++)
                {
                    sb.AppendLine("Trigger" + i + " = " + currentAmbush.TriggerZones[i].ToLine());
                }
            }

            // Spawns con comentario
            if (currentAmbush.Spawns.Count > 0)
            {
                sb.AppendLine("; Puntos de spawn de enemigos");
                for (int i = 0; i < currentAmbush.Spawns.Count; i++)
                {
                    sb.AppendLine("Spawn" + i + " = " + currentAmbush.Spawns[i].ToLine());
                }
            }

            File.WriteAllText(savePath, sb.ToString());

            Debug.Log("[AmbushCreator] Guardado: " + currentAmbush.Name + " | Triggers: " + currentAmbush.TriggerZones.Count + " | Spawns: " + currentAmbush.Spawns.Count);
            ShowScreenMessage("Emboscada Guardada: " + currentAmbush.Name);

            currentAmbush = null;
            showNameInput = false;
            showEnemySelector = false;
            ResetGameInput();
        }
        catch (Exception e)
        {
            Debug.LogError("[AmbushCreator] Error al guardar: " + e.Message);
            ShowScreenMessage("ERROR al guardar!");
        }
    }

    private string SanitizeName(string name)
    {
        return name.Replace("[", "").Replace("]", "").Replace("=", "").Replace("\n", " ");
    }

    // ==================== CARGA INI ====================
    public static List<AmbushPoint> LoadAllAmbushes(string path)
    {
        List<AmbushPoint> list = new List<AmbushPoint>();
        if (!File.Exists(path)) return list;

        try
        {
            AmbushPoint current = null;
            string[] lines = File.ReadAllLines(path);

            foreach (string rawLine in lines)
            {
                string line = rawLine.Trim();

                // Ignorar líneas vacías y comentarios
                if (string.IsNullOrEmpty(line) || line.StartsWith(";")) continue;

                // Nueva sección [NombreEmboscada]
                if (line.StartsWith("[") && line.EndsWith("]"))
                {
                    if (current != null) list.Add(current);
                    current = new AmbushPoint { Name = line.Substring(1, line.Length - 2) };
                }
                else if (current != null && line.Contains("="))
                {
                    int eq = line.IndexOf('=');
                    string key = line.Substring(0, eq).Trim();
                    string val = line.Substring(eq + 1).Trim();

                    if (key.StartsWith("Trigger"))
                        current.TriggerZones.Add(CoordinateData.FromLine(val));
                    else if (key.StartsWith("Spawn"))
                        current.Spawns.Add(SpawnData.FromLine(val));
                }
            }

            if (current != null) list.Add(current);
        }
        catch (Exception e)
        {
            Debug.LogError("[AmbushCreator] Error al cargar INI: " + e.Message);
        }

        return list;
    }

    private void ShowScreenMessage(string msg)
    {
        displayMessage = msg;
        displayMessageTimer = 3.5f;
    }

    void OnGUI()
    {
        if (displayMessageTimer > 0)
        {
            GUIStyle style = new GUIStyle(GUI.skin.label) { fontSize = 28, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            style.normal.textColor = Color.green;
            GUI.Label(new Rect(0, Screen.height / 4, Screen.width, 50), displayMessage, style);
        }

        if (showNameInput)
        {
            Rect r = new Rect(Screen.width / 2 - 150, Screen.height / 2 - 60, 300, 130);
            GUI.Box(r, "EDITOR DE EMBOSCADAS");
            tempName = GUI.TextField(new Rect(r.x + 10, r.y + 35, 280, 25), tempName);
            if (GUI.Button(new Rect(r.x + 10, r.y + 70, 135, 30), "ACEPTAR"))
            {
                currentAmbush = new AmbushPoint { Name = tempName };
                showNameInput = false;
                AddTriggerZone();
            }
            if (GUI.Button(new Rect(r.x + 155, r.y + 70, 135, 30), "CANCELAR (F1)")) CancelCreation();
        }

        if (showEnemySelector)
        {
            Rect r = new Rect(Screen.width / 2 - 200, Screen.height / 2 - 220, 400, 440);
            GUI.Box(r, "SELECCIONAR ENEMIGO");
            scrollPos = GUI.BeginScrollView(new Rect(r.x + 10, r.y + 30, 380, 320), scrollPos, new Rect(0, 0, 350, 2500));
            int y = 0;
            foreach (AI.AIID id in Enum.GetValues(typeof(AI.AIID)))
            {
                if (GUI.Button(new Rect(0, y, 350, 25), id.ToString())) selectedEnemy = id;
                y += 30;
            }
            GUI.EndScrollView();
            if (GUI.Button(new Rect(r.x + 10, r.y + 390, 185, 35), "CONFIRMAR")) ConfirmSpawn(selectedEnemy);
            if (GUI.Button(new Rect(r.x + 205, r.y + 390, 185, 35), "SALIR (F2)")) { showEnemySelector = false; ResetGameInput(); }
        }
    }
}*/