/*using UnityEngine;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class RealTimeMap : MonoBehaviour
{
    private static RealTimeMap Instance;
    private Texture2D mapTexture;
    private bool isMapOpen = false;

    [Header("Calibración de Anclaje (Anaconda Island: 35W 26S)")]
    // Ajusta estos para mover el punto de origen (Anaconda)
    private float anacondaX_Percent = 0.590f; // Sube para mover a la derecha
    private float anacondaY_Percent = 0.300f; // Baja para subir el punto

    [Header("Calibración de Escala (Sensibilidad)")]
    // Cuantos grados totales representa la imagen. 
    // Aumenta estos valores para que el punto se mueva MÁS LENTO al caminar.
    private float mapDegreesW = 45.0f;
    private float mapDegreesS = 30.0f;

    [Header("Suavizado")]
    // Velocidad de transición del punto (Lerp). Menor valor = más lento/suave.
    private float smoothSpeed = 2.0f;
    private float smoothW = 35f;
    private float smoothS = 26f;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        LoadMapTexture();
    }

    private void LoadMapTexture()
    {
        // Ruta en Roaming para consistencia con tu sistema de archivos
        string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RealisticMod", "assets");
        string path = Path.Combine(folder, "map.png");

        if (File.Exists(path))
        {
            try
            {
                byte[] fileData = File.ReadAllBytes(path);
                mapTexture = new Texture2D(2, 2);
                mapTexture.LoadImage(fileData);
            }
            catch (Exception e)
            {
                Debug.LogError("[RealTimeMap] Error al cargar map.png: " + e.Message);
            }
        }
    }

    void Update()
    {
        if (Player.Get() == null) return;

        // Abrir/Cerrar con la tecla "X"
        if (Input.GetKeyDown(KeyCode.X))
        {
            isMapOpen = !isMapOpen;
            if (CursorManager.Get() != null)
                CursorManager.Get().ShowCursor(isMapOpen);
        }

        // --- LÓGICA DE SUAVIZADO DE COORDENADAS ---
        int rawW, rawS;
        Player.Get().GetGPSCoordinates(out rawW, out rawS);

        // Interpolación lineal para evitar movimientos bruscos al cambiar de grado
        smoothW = Mathf.Lerp(smoothW, (float)rawW, Time.deltaTime * smoothSpeed);
        smoothS = Mathf.Lerp(smoothS, (float)rawS, Time.deltaTime * smoothSpeed);
    }

    public void ResetMap() => isMapOpen = false;

    void OnGUI()
    {
        if (!isMapOpen || mapTexture == null) return;

        // 1. Fondo negro translúcido para inmersión
        GUI.color = new Color(0, 0, 0, 0.85f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        // 2. Dibujar Mapa HD centrado (90% del alto de pantalla)
        float mapSize = Screen.height * 0.9f;
        Rect mapRect = new Rect((Screen.width - mapSize) / 2, (Screen.height - mapSize) / 2, mapSize, mapSize);
        GUI.DrawTexture(mapRect, mapTexture);

        // 3. CALCULAR DESPLAZAMIENTO BASADO EN ESCALA AJUSTABLE
        float pixelsPerDegreeW = mapRect.width / mapDegreesW;
        float pixelsPerDegreeS = mapRect.height / mapDegreesS;

        // Calculamos el offset respecto a Anaconda (35W 26S) usando los valores suaves
        float xOffset = (smoothW - 35f) * pixelsPerDegreeW;
        float yOffset = (26f - smoothS) * pixelsPerDegreeS;

        float drawX = mapRect.x + (mapRect.width * anacondaX_Percent) + xOffset;
        float drawY = mapRect.y + (mapRect.height * anacondaY_Percent) + yOffset;

        // 4. DIBUJAR ICONO DEL JUGADOR (Cuadrado Rojo Pequeño)
        GUI.color = Color.red;
        // Tamaño reducido a 6x6 para mayor precisión visual
        GUI.DrawTexture(new Rect(drawX - 3, drawY - 3, 6, 6), Texture2D.whiteTexture);
        GUI.color = Color.white;

        // 5. HUD DE INFORMACIÓN (Coordenadas con un decimal para ver el suavizado)
        GUIStyle labelStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 22,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };
        labelStyle.normal.textColor = Color.yellow;

        // Caja de fondo superior
        GUI.Box(new Rect(mapRect.x, mapRect.y - 45, mapRect.width, 40), "");
        GUI.Label(new Rect(mapRect.x, mapRect.y - 42, mapRect.width, 35), $"SURVIVOR GPS: {smoothW:F1}W {smoothS:F1}S", labelStyle);
    }
}*/