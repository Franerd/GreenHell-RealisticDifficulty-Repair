/*using UnityEngine;
using UnityEngine.UI;
using HarmonyLib;
using System;
using System.IO;

public class RealisticDifficultyMenu : MonoBehaviour
{
    public static RealisticDifficultyMenu Instance;
    private GameObject realisticButtonObj = null;
    public static bool PendingRealisticFlag = false; // Flag para activar el modo al guardar
    private bool showMyDescription = false;

    private void Awake()
    {
        Instance = this;
    }

    public void Update()
    {
        // Verificamos si la pantalla actual es el menú de niveles de dificultad
        var manager = MainMenuManager.Get();
        if (manager != null && manager.GetActiveScreen() == typeof(MainMenuDifficultyLevel))
        {
            MainMenuDifficultyLevel screen = manager.GetScreen(typeof(MainMenuDifficultyLevel)) as MainMenuDifficultyLevel;

            // 1. Creamos el botón solo si no existe
            if (realisticButtonObj == null)
            {
                CrearBotonRealista(screen);
            }

            // 2. Control de la descripción personalizada (OnGUI)
            if (realisticButtonObj != null)
            {
                // Detectamos si el mouse está sobre nuestro botón
                showMyDescription = RectTransformUtility.RectangleContainsScreenPoint(
                    realisticButtonObj.GetComponent<RectTransform>(), Input.mousePosition);

                // Si estamos encima de nuestro botón, ocultamos la descripción nativa del juego
                if (showMyDescription) screen.m_DescCanvasGroup.alpha = 0f;
            }
        }
        else
        {
            // Reset al salir del menú
            realisticButtonObj = null;
            showMyDescription = false;
        }
    }

    private void CrearBotonRealista(MainMenuDifficultyLevel screen)
    {
        // Clonamos PermaDeath para heredar el estilo, pero lo ponemos en el contenedor de arriba
        realisticButtonObj = Instantiate(screen.m_PermaDeath.gameObject, screen.m_PermaDeath.transform.parent);
        realisticButtonObj.name = "RealisticButton";

        // POSICIONAMIENTO: Justo debajo de "Green Hell"
        RectTransform rect = realisticButtonObj.GetComponent<RectTransform>();
        RectTransform rectGH = screen.m_PermaDeath.GetComponent<RectTransform>();

        // Alineamos con Green Hell y bajamos la posición en Y
        rect.anchoredPosition = rectGH.anchoredPosition + new Vector2(0, -35f);

        // CONFIGURACIÓN VISUAL
        Button btn = realisticButtonObj.GetComponent<Button>();
        Color orangeColor = new Color(1f, 0.3f, 0f);

        ColorBlock cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(0.85f, 0.85f, 0.85f);
        cb.pressedColor = Color.red;
        cb.selectedColor = Color.white;
        btn.colors = cb;

        Text t = realisticButtonObj.GetComponentInChildren<Text>();
        if (t != null)
        {
            t.text = "REALISTIC DIFFICULTY";
            t.color = orangeColor;

            // Eliminamos el script nativo que cambia el color a blanco al pasar el mouse
            var textWrapper = realisticButtonObj.GetComponent("TextOptionHtmlWrapper");
            if (textWrapper != null) Destroy(textWrapper);
        }

        // Evento de clic
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() => {
            OnRealisticClicked();
        });

        Debug.Log("RealisticMod: Botón inyectado correctamente bajo Green Hell.");
    }

    // Dibujamos la descripción de forma manual para evitar errores de archivos de idioma
    void OnGUI()
    {
        if (showMyDescription)
        {
            GUIStyle titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold };
            titleStyle.normal.textColor = new Color(1f, 0.3f, 0f); // Naranja

            GUIStyle descStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, wordWrap = true };
            descStyle.normal.textColor = Color.white;

            // Detección de idioma para los textos fijos
            string lang = PlayerPrefs.GetString("Language", "English");
            string titulo = (lang == "Spanish") ? "DIFICULTAD REALISTA" : "REALISTIC DIFFICULTY";
            string desc = (lang == "Spanish")
                ? "La experiencia definitiva de supervivencia de Leuan. Emboscadas dinámicas, estrés geográfico y sistema de logros avanzado."
                : "Leuan's ultimate survival experience. Dynamic ambushes, geographic stress, and advanced achievement system.";

            // Dibujado en la zona lateral derecha
            GUI.Label(new Rect(Screen.width * 0.62f, Screen.height * 0.32f, 400, 50), titulo, titleStyle);
            GUI.Label(new Rect(Screen.width * 0.62f, Screen.height * 0.38f, 350, 200), desc, descStyle);
        }
    }

    private void OnRealisticClicked()
    {
        PendingRealisticFlag = true;
        DifficultySettings.SetActivePresetType(DifficultySettings.PresetType.Hard);
        MainMenuManager.Get().SetActiveScreen(typeof(SaveGameMenu), true);
    }
}

// Parche para marcar la partida como Realista al aceptar el slot
[HarmonyPatch(typeof(SaveGameMenu), "OnAccept")]
class Patch_SaveGameMenu_OnAccept
{
    static void Prefix()
    {
        if (RealisticDifficultyMenu.PendingRealisticFlag)
        {
            RealisticDifficulty.Instance.sessionData.isRealisticMode = true;
            RealisticDifficultyMenu.PendingRealisticFlag = false;
            Debug.Log("RealisticMod: Modo Realista inyectado en el nuevo guardado.");
        }
    }
}*/