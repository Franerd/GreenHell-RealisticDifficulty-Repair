// Propósito: Interfaz UI independiente para el menú de construcción de LJO.
// Exclusivamente gráfico y lector de JSON. Delega la lógica de construcción a otros scripts.
// Autor: Leuan

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class LJO_BuildMenu : MonoBehaviour
{
    public static bool IsMenuOpen { get; private set; }
    // =====================================================
    // EL MEGÁFONO (EVENTO)
    // Otros scripts se suscribirán a esto para saber qué construir
    // =====================================================
    public static Action<string> OnBuildRequested;

    // =====================================================
    // RUTAS Y DATOS
    // =====================================================
    private static readonly string MENU_FOLDER = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "RealisticMod", "assets", "BuildMenu");

    private static readonly string JSON_PATH = Path.Combine(MENU_FOLDER, "menu_data.json");

    [Serializable]
    public class BuildItem
    {
        public string id;
        public string name;
        public string description;
        public string iconName; // ej: "bamboo_pipe.png"
        public int costAmount;  // Referencia visual, la lógica real irá en el otro script
    }

    [Serializable]
    public class BuildCategory
    {
        public string id;
        public string title;
        public string iconName; // ej: "elec_icon.png"
        public List<BuildItem> items = new List<BuildItem>();
    }

    [Serializable]
    public class MenuDatabase
    {
        public List<BuildCategory> categories = new List<BuildCategory>();
    }

    private MenuDatabase database = new MenuDatabase();
    private Dictionary<string, Texture2D> loadedTextures = new Dictionary<string, Texture2D>();

    // =====================================================
    // ESTADO DE LA UI
    // =====================================================
    private bool isMenuOpen = false;
    private BuildCategory selectedCategory = null;

    // Texturas generadas por código para fondos hermosos
    private Texture2D bgTex;
    private Texture2D panelTex;
    private Texture2D hoverTex;

    void Start()
    {
        CreateTextures();
        LoadDatabase();
    }

    void Update()
    {
        // CAMBIADO A F6 PARA EVITAR CONFLICTO CON LA CURACIÓN EN F5
        if (Input.GetKeyDown(KeyCode.F6))
        {
            ToggleMenu();
        }

        // Si el menú está abierto y apretamos ESC, volver atrás o cerrar
        if (isMenuOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            if (selectedCategory != null)
                selectedCategory = null; // Volver al menú principal
            else
                ToggleMenu(); // Cerrar todo
        }
    }

    void LateUpdate()
    {
        // Green Hell may restore its gameplay cursor state after the menu opens.
        // Keep the cursor released for as long as this menu is visible.
        if (isMenuOpen)
        {
            EnsureMenuCursor();
        }
    }

    // =====================================================
    // LÓGICA DE APERTURA / CIERRE
    // =====================================================
    private void ToggleMenu()
    {
        isMenuOpen = !isMenuOpen;
        IsMenuOpen = isMenuOpen;
        selectedCategory = null;

        Player p = Player.Get();

        if (isMenuOpen)
        {
            if (p != null)
            {
                p.BlockMoves();
                p.BlockRotation();
            }

            EnsureMenuCursor();
            // Recargamos el JSON cada vez que abrimos por si editaste el archivo en vivo
            LoadDatabase();
        }
        else
        {
            if (p != null)
            {
                p.UnblockMoves();
                p.UnblockRotation();
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void OnDisable()
    {
        IsMenuOpen = false;
    }

    private void EnsureMenuCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // =====================================================
    // DIBUJO DE LA INTERFAZ (OnGUI)
    // =====================================================
    void OnGUI()
    {
        if (!isMenuOpen) return;

        // OnGUI runs after the normal update loop, so this also wins over a
        // cursor reset made by the game during the current frame.
        EnsureMenuCursor();

        // Fondo oscuro para desenfocar/tapar el juego
        GUI.color = new Color(1, 1, 1, 0.8f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), bgTex);
        GUI.color = Color.white;

        if (selectedCategory == null)
        {
            DrawMainMenu();
        }
        else
        {
            DrawCategoryProfile();
        }
    }

    private void DrawMainMenu()
    {
        float centerX = Screen.width / 2f;
        float centerY = Screen.height / 2f;
        float btnSize = 160f;
        float spacing = 20f;

        // Título principal
        GUIStyle titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 36, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        titleStyle.normal.textColor = new Color(0.6f, 0.85f, 0.3f); // Verde lima LJO
        GUI.Label(new Rect(0, centerY - btnSize - 80f, Screen.width, 50), "LJO ENGINEERING", titleStyle);

        // Dibujar las 4 categorías (Malla 2x2)
        int cols = 2;
        for (int i = 0; i < database.categories.Count; i++)
        {
            int row = i / cols;
            int col = i % cols;

            float x = centerX - btnSize - (spacing / 2) + (col * (btnSize + spacing));
            float y = centerY - btnSize + (spacing / 2) + (row * (btnSize + spacing));
            Rect btnRect = new Rect(x, y, btnSize, btnSize);

            DrawBeautifulButton(btnRect, database.categories[i].title, database.categories[i].iconName);

            // Detectar Click
            if (Event.current.type == EventType.MouseDown && btnRect.Contains(Event.current.mousePosition))
            {
                selectedCategory = database.categories[i];
            }
        }
    }

    private void DrawCategoryProfile()
    {
        float panelW = Screen.width * 0.7f;
        float panelH = Screen.height * 0.7f;
        float panelX = (Screen.width - panelW) / 2f;
        float panelY = (Screen.height - panelH) / 2f;

        // Fondo del perfil
        GUI.DrawTexture(new Rect(panelX, panelY, panelW, panelH), panelTex);

        // Cabecera
        GUIStyle headerStyle = new GUIStyle(GUI.skin.label) { fontSize = 30, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
        headerStyle.normal.textColor = Color.white;

        Texture2D catIcon = GetTexture(selectedCategory.iconName);
        if (catIcon != null) GUI.DrawTexture(new Rect(panelX + 20, panelY + 20, 60, 60), catIcon);

        GUI.Label(new Rect(panelX + 90, panelY + 20, panelW - 100, 60), selectedCategory.title.ToUpper(), headerStyle);

        // Lista de items a construir
        float itemY = panelY + 100f;
        foreach (var item in selectedCategory.items)
        {
            Rect itemRect = new Rect(panelX + 20, itemY, panelW - 40, 80);

            // Efecto Hover
            if (itemRect.Contains(Event.current.mousePosition))
                GUI.DrawTexture(itemRect, hoverTex);
            else
                GUI.DrawTexture(itemRect, bgTex);

            // Icono del item
            Texture2D itemIcon = GetTexture(item.iconName);
            if (itemIcon != null) GUI.DrawTexture(new Rect(itemRect.x + 10, itemRect.y + 10, 60, 60), itemIcon);

            // Textos
            GUIStyle textStyle = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold };
            textStyle.normal.textColor = Color.white;
            GUI.Label(new Rect(itemRect.x + 85, itemRect.y + 10, 300, 30), item.name, textStyle);

            GUIStyle descStyle = new GUIStyle(GUI.skin.label) { fontSize = 14 };
            descStyle.normal.textColor = Color.gray;
            GUI.Label(new Rect(itemRect.x + 85, itemRect.y + 40, panelW - 250, 30), item.description, descStyle);

            // Botón de Construir
            Rect buildBtn = new Rect(itemRect.x + itemRect.width - 150, itemRect.y + 20, 130, 40);
            GUI.color = new Color(0.3f, 0.8f, 0.3f); // Verde

            if (GUI.Button(buildBtn, "CONSTRUIR"))
            {
                Debug.Log($"LJO_BuildMenu: El jugador quiere construir -> {item.id}");

                // Disparamos el evento para que los otros scripts hagan el trabajo pesado
                OnBuildRequested?.Invoke(item.id);

                ToggleMenu(); // Cerramos la interfaz
            }
            GUI.color = Color.white;

            itemY += 90f;
        }

        // Botón Volver
        if (GUI.Button(new Rect(panelX + 20, panelY + panelH - 50, 100, 30), "VOLVER"))
        {
            selectedCategory = null;
        }
    }
    private void DrawBeautifulButton(Rect rect, string text, string iconName)
    {
        bool isHover = rect.Contains(Event.current.mousePosition);

        // Fondo del botón
        GUI.DrawTexture(rect, isHover ? hoverTex : panelTex);

        // Borde fino
        GUI.color = isHover ? new Color(0.6f, 0.85f, 0.3f) : new Color(0.3f, 0.3f, 0.3f);
        GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, 2), bgTex); // Top
        GUI.DrawTexture(new Rect(rect.x, rect.y + rect.height - 2, rect.width, 2), bgTex); // Bottom
        GUI.color = Color.white;

        // Icono o Símbolo
        Texture2D icon = GetTexture(iconName);
        if (icon != null)
        {
            GUI.DrawTexture(new Rect(rect.x + (rect.width / 2) - 40, rect.y + 20, 80, 80), icon);
        }
        else
        {
            // --- NUEVO: SISTEMA DE SÍMBOLOS ---
            string symbol = "⚙️"; // Por defecto
            if (iconName.Contains("elec")) symbol = "⚡";
            else if (iconName.Contains("drain")) symbol = "☣️";
            else if (iconName.Contains("pipe")) symbol = "🚰";
            else if (iconName.Contains("shelter")) symbol = "⛺";

            GUIStyle symbolStyle = new GUIStyle(GUI.skin.label) { fontSize = 60, alignment = TextAnchor.MiddleCenter };
            GUI.Label(new Rect(rect.x, rect.y + 20, rect.width, 80), symbol, symbolStyle);
        }

        // Texto
        GUIStyle style = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        style.normal.textColor = isHover ? Color.white : Color.gray;
        GUI.Label(new Rect(rect.x, rect.y + 110, rect.width, 40), text.ToUpper(), style);
    }


    // =====================================================
    // MANEJO DE ARCHIVOS EXTERNOS (.JSON y .PNG)
    // =====================================================
    private MenuDatabase CreateDefaultDatabase()
    {
        MenuDatabase defaults = new MenuDatabase();

        defaults.categories.Add(new BuildCategory
        {
            id = "elec",
            title = "Electricidad",
            iconName = "elec.png",
            items = new List<BuildItem>
            {
                new BuildItem
                {
                    id = "pila_volta",
                    name = "Luminaria de Volta",
                    description = "Prototipo test21: cuatro latas vacias unidas. Sin costo.",
                    iconName = "pila.png",
                    costAmount = 1
                }
            }
        });

        defaults.categories.Add(new BuildCategory
        {
            id = "drain",
            title = "Drenajes",
            iconName = "drain.png",
            items = new List<BuildItem>()
        });

        defaults.categories.Add(new BuildCategory
        {
            id = "pipe",
            title = "Cañerías",
            iconName = "pipe.png",
            items = new List<BuildItem>
            {
                new BuildItem
                {
                    id = "bamboo_pipe",
                    name = "Acueducto de Bambú",
                    description = "Conecta una fuente de agua. Consumo: 1 Lanzador de Bambú por 10m.",
                    iconName = "pipe_item.png",
                    costAmount = 1
                }
            }
        });

        defaults.categories.Add(new BuildCategory
        {
            id = "shelter",
            title = "Refugios",
            iconName = "shelter.png",
            items = new List<BuildItem>()
        });

        return defaults;
    }

    private bool IsDatabaseValid(MenuDatabase value)
    {
        return value != null && value.categories != null && value.categories.Count > 0;
    }

    private void NormalizeDatabase(MenuDatabase value)
    {
        foreach (BuildCategory category in value.categories)
        {
            if (category.items == null) category.items = new List<BuildItem>();
            if (category.title == null) category.title = category.id ?? "Category";
            if (category.iconName == null) category.iconName = "";

            foreach (BuildItem item in category.items)
            {
                if (item.name == null) item.name = item.id ?? "Item";
                if (item.description == null) item.description = "";
                if (item.iconName == null) item.iconName = "";
            }
        }
    }

    private void LoadDatabase()
    {
        if (!Directory.Exists(MENU_FOLDER)) Directory.CreateDirectory(MENU_FOLDER);

        if (!File.Exists(JSON_PATH))
        {
            database = CreateDefaultDatabase();
            File.WriteAllText(JSON_PATH, JsonUtility.ToJson(database, true));
            Debug.Log("LJO_BuildMenu: JSON base creado con " + database.categories.Count + " categorías en " + JSON_PATH);
        }
        else
        {
            try
            {
                MenuDatabase loaded = JsonUtility.FromJson<MenuDatabase>(File.ReadAllText(JSON_PATH));
                if (IsDatabaseValid(loaded))
                {
                    NormalizeDatabase(loaded);
                    database = loaded;
                    Debug.Log($"LJO_BuildMenu: JSON cargado. {database.categories.Count} categorías encontradas.");
                }
                else
                {
                    database = CreateDefaultDatabase();
                    Debug.LogWarning("LJO_BuildMenu: JSON vacío o incompatível. Usando 4 categorias padrão em memória.");
                }
            }
            catch (Exception e)
            {
                database = CreateDefaultDatabase();
                Debug.LogWarning("LJO_BuildMenu: Error al leer JSON. Usando categorías padrão: " + e.Message);
            }
        }
    }

    private Texture2D GetTexture(string fileName)
    {
        if (string.IsNullOrEmpty(fileName)) return null;
        if (loadedTextures.ContainsKey(fileName)) return loadedTextures[fileName];

        string path = Path.Combine(MENU_FOLDER, fileName);
        if (File.Exists(path))
        {
            byte[] fileData = File.ReadAllBytes(path);
            Texture2D tex = new Texture2D(2, 2);
            tex.LoadImage(fileData);
            loadedTextures.Add(fileName, tex);
            return tex;
        }

        // pila.png era referenciado pelo menu original, mas nao acompanha o mod.
        // Geramos um icone em memoria para nao depender de arquivo externo.
        if (string.Equals(fileName, "pila.png", StringComparison.OrdinalIgnoreCase))
        {
            Texture2D generated = CreateVoltaLampIcon();
            loadedTextures.Add(fileName, generated);
            Debug.Log("LJO_BuildMenu: Icono pila.png generado por codigo (test21).");
            return generated;
        }
        return null;
    }

    private Texture2D CreateVoltaLampIcon()
    {
        const int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color transparent = new Color(0f, 0f, 0f, 0f);
        Color wood = new Color(0.31f, 0.16f, 0.07f, 1f);
        Color metal = new Color(0.23f, 0.55f, 0.67f, 1f);
        Color rim = new Color(0.72f, 0.78f, 0.76f, 1f);
        Color glow = new Color(1f, 0.53f, 0.08f, 1f);

        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                tex.SetPixel(x, y, transparent);

        FillIconRect(tex, 14, 5, 6, 51, wood);
        FillIconRect(tex, 44, 5, 6, 51, wood);

        for (int i = 0; i < 4; i++)
        {
            int y = 9 + (i * 9);
            FillIconRect(tex, 21, y, 22, 7, metal);
            FillIconRect(tex, 21, y + 6, 22, 1, rim);
        }

        FillIconRect(tex, 24, 47, 16, 6, new Color(0.08f, 0.09f, 0.08f, 1f));
        for (int y = 52; y < 62; y++)
            for (int x = 22; x < 42; x++)
            {
                float dx = x - 31.5f;
                float dy = y - 56f;
                if ((dx * dx) + (dy * dy) <= 37f)
                    tex.SetPixel(x, y, glow);
            }

        tex.Apply();
        return tex;
    }

    private void FillIconRect(Texture2D tex, int x, int y, int width, int height, Color color)
    {
        for (int py = y; py < y + height; py++)
            for (int px = x; px < x + width; px++)
                tex.SetPixel(px, py, color);
    }

    private void CreateTextures()
    {
        bgTex = new Texture2D(1, 1); bgTex.SetPixel(0, 0, new Color(0.05f, 0.05f, 0.05f, 0.95f)); bgTex.Apply();
        panelTex = new Texture2D(1, 1); panelTex.SetPixel(0, 0, new Color(0.12f, 0.12f, 0.12f, 1f)); panelTex.Apply();
        hoverTex = new Texture2D(1, 1); hoverTex.SetPixel(0, 0, new Color(0.2f, 0.2f, 0.2f, 1f)); hoverTex.Apply();
    }

    public static LJO_BuildMenu Initialize(GameObject go)
    {
        return go.AddComponent<LJO_BuildMenu>();
    }
}
