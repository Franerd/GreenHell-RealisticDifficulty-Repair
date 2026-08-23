// Propósito: Sistema de necesidades fisiológicas
// - X: Orinar (partículas amarillas)
// - K: Defecar (eventos aleatorios si no hay drenaje cercano)
// - O: Modo drenaje (invisible en mundo, zona segura)
// - I: Destruir drenaje cercano
// Autor: Leuan - RealisticMod para Green Hell
//
// SONIDOS en: GreenHell_Data/StreamingAssets/Sounds/
//   pee.wav, poop.wav

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using AIs;
using HarmonyLib;
using UnityEngine;

public class BodilyNeedsSystem : MonoBehaviour
{
    // =====================================================
    // CONFIGURACIÓN
    // =====================================================
    private const string PEE_SOUND_FILENAME = "pee.wav";
    private const string POOP_SOUND_FILENAME = "poop.wav";


    private const float POOP_BLACKOUT_DURATION = 7f;
    private const float FADE_SPEED = 2.5f;
    private const float CAM_ANIM_SPEED = 3f;
    private const float PEE_LOOK_DOWN_ANGLE = 35f;
    private const float POOP_LOOK_DOWN_ANGLE = 70f;
    private const float PEE_LOOK_CENTER_ANGLE = 0f;

    private const float EVENT_CHANCE_NIGHT = 0.05f;
    private const float EVENT_CHANCE_DAY = 0.01f;
    private const float DRAIN_USE_RADIUS = 3f;
    private const float JAGUAR_SPAWN_DISTANCE = 15f;
    private const float JAGUAR_INITIAL_DAMAGE = 5f;

    private float peeUrge = 0f; // 0-100
    private float poopUrge = 0f; // 0-100
    private const float PEE_FILL_TIME = 1500f; // 1500 segundos para llegar a 100
    private const float POOP_FILL_TIME = 3000f; // 3000 segundos para llegar a 100
    private const float PEE_PRODUCTION_DURATION = 1800f;
    private const float POOP_PRODUCTION_DURATION = 3600f;
    private const float PEE_MIN_TO_USE = 30f;
    private const float POOP_MIN_TO_USE = 10f;

    private static readonly string SAVE_FOLDER = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "RealisticMod", "necessities");

    private static readonly Vector3[] KIDNAP_LOCATIONS = new Vector3[]
    {
        new Vector3(345.36f, 111.26f, 960.45f),
        new Vector3(345.36f, 111.26f, 960.45f),
        new Vector3(345.36f, 111.26f, 960.45f),
        new Vector3(345.36f, 111.26f, 960.45f),
        new Vector3(345.36f, 111.26f, 960.45f),
    };

    // =====================================================
    // DATOS SERIALIZABLES
    // =====================================================

    [Serializable]
    public class DrainData
    {
        public float startX, startY, startZ;
        public float endX, endY, endZ;
    }

    [Serializable]
    public class NecessitiesSave
    {
        public float peeUrge = 0f;
        public float poopUrge = 0f;
        public float peeProductionSeconds = 0f;
        public float poopProductionSeconds = 0f;
        public List<DrainData> drains = new List<DrainData>();
    }

    private NecessitiesSave saveData = new NecessitiesSave();
    private string currentSavePath = null;

    // =====================================================
    // ESTADO RUNTIME
    // =====================================================
    private bool isBusy = false;
    private float blackoutAlpha = 0f;
    private Texture2D blackTex;
    private GUIStyle needBarStyle;
    private GUIStyle needPercentageStyle;

    private AudioClip peeSoundClip;
    private AudioClip poopSoundClip;

    private Camera playerCamera;

    private ParticleSystem peeParticles;
    private Coroutine peeCoroutine;
    private Coroutine poopCoroutine;
    private float peeOriginalPitch;
    private float poopOriginalPitch;
    private bool playerLockedByNeeds;
    private bool isGameplaySessionActive;

    // Mensaje en pantalla
    private string kidnapMessage = "";
    private float kidnapMessageTimer = 0f;

    // Drenaje en construcción
    private bool isDrainingMode = false;
    private bool hasStartPoint = false;
    private Vector3 drainStart = Vector3.zero;
    private GameObject blueprintLine = null;
    private LineRenderer blueprintLR = null;

    // Partículas de olor en salidas de drenaje (invisibles en modo normal,
    // solo se muestran como pequeñas partículas sutiles de olor)
    private List<GameObject> drainSmellObjects = new List<GameObject>();

    // =====================================================
    // UNITY LIFECYCLE
    // =====================================================

    void Start()
    {
        blackTex = new Texture2D(1, 1);
        blackTex.SetPixel(0, 0, Color.black);
        blackTex.Apply();

        playerCamera = Camera.main != null ? Camera.main : FindObjectOfType<Camera>();

        StartCoroutine(LoadSounds());
        // Os dados são carregados somente quando o jogo informa SP/MP e slot.
    }

    void Update()
    {
        if (Player.Get() == null)
        {
            isGameplaySessionActive = false;
            return;
        }

        if (kidnapMessageTimer > 0f)
            kidnapMessageTimer -= Time.deltaTime;

        // Actualizar blueprint
        if (isDrainingMode && hasStartPoint && blueprintLR != null)
        {
            blueprintLR.SetPosition(0, drainStart + Vector3.up * 0.05f);
            blueprintLR.SetPosition(1, GetPlayerFeetPos() + Vector3.up * 0.05f);
        }

        if (isDrainingMode && Input.GetKeyDown(KeyCode.Escape))
        {
            CancelDrainMode();
            return;
        }

        if (saveData.peeProductionSeconds > 0f)
        {
            peeUrge = Mathf.Min(100f, peeUrge + (100f / PEE_FILL_TIME) * Time.deltaTime);
            saveData.peeProductionSeconds = Mathf.Max(0f, saveData.peeProductionSeconds - Time.deltaTime);
        }
        if (saveData.poopProductionSeconds > 0f)
        {
            poopUrge = Mathf.Min(100f, poopUrge + (100f / POOP_FILL_TIME) * Time.deltaTime);
            saveData.poopProductionSeconds = Mathf.Max(0f, saveData.poopProductionSeconds - Time.deltaTime);
        }

        // O cancelamento precisa ser processado antes de bloquear novas ações.
        if (peeCoroutine != null && Input.GetKeyDown(KeyCode.X))
        {
            CancelPee("cancelada pelo jogador");
            return;
        }

        if (isBusy || IsGameplayInputBlocked()) return;

        if (Input.GetKeyDown(KeyCode.X))
        {
            if (peeUrge < PEE_MIN_TO_USE) return;
            peeCoroutine = StartCoroutine(DoPee());
            return;
        }

        if (Input.GetKeyDown(KeyCode.K))
        {
            if (poopUrge < POOP_MIN_TO_USE) return;
            poopCoroutine = StartCoroutine(DoPoop());
            return;
        }

        if (Input.GetKeyDown(KeyCode.O))
        {
            // La cañería también utiliza O para marcar inicio y final. Cuando
            // ese modo está activo, no debemos crear un drenaje al mismo tiempo.
            // La luminaria conserva la supresión durante todo el frame de colocación.
            if (LJO_WaterPiping.IsBuildingPipeMode || LJO_VoltaLamp.IsHandlingPlacementInput) return;

            HandleDrainInput();
            return;
        }

        if (Input.GetKeyDown(KeyCode.I))
        {
            LJO_VoltaLamp lamps = FindObjectOfType<LJO_VoltaLamp>();
            if (lamps != null && lamps.TryDestroyNearbyLamp()) return;

            // La misma tecla elimina una cañería cercana. La búsqueda se
            // hace contra todo el segmento, no solamente sus extremos.
            LJO_WaterPiping piping = FindObjectOfType<LJO_WaterPiping>();
            if (piping != null && piping.TryDestroyNearbyPipe()) return;

            TryDestroyNearbyDrain();
            return;
        }
    }

    void OnGUI()
    {
        if (blackoutAlpha > 0f)
        {
            GUI.color = new Color(0f, 0f, 0f, blackoutAlpha);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), blackTex);
            GUI.color = Color.white;
        }

        if (kidnapMessageTimer > 0f && !string.IsNullOrEmpty(kidnapMessage))
        {
            GUIStyle style = new GUIStyle(GUI.skin.label)
            {
                fontSize = 20,
                fontStyle = FontStyle.BoldAndItalic,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true
            };
            style.normal.textColor = new Color(1f, 0.85f, 0.3f, 1f);
            float w = Screen.width * 0.7f;
            GUI.Label(new Rect((Screen.width - w) / 2f, Screen.height * 0.35f, w, 80f),
                      kidnapMessage, style);
        }

        if (isDrainingMode)
        {
            GUIStyle style = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            style.normal.textColor = new Color(0.3f, 0.8f, 1f, 1f);
            string msg = hasStartPoint
                ? "DRAIN MODE — Press [O] to set END POINT  |  [ESC] cancel"
                : "DRAIN MODE — Press [O] to set START POINT  |  [ESC] cancel";
            GUI.Label(new Rect(0, 40, Screen.width, 30), msg, style);
        }

        // Indicadores permanentes e discretos durante o jogo normal.
        if (IsGameplayHudVisible())
        {
            DrawNeedBar("URINA", peeUrge, 22f);
            DrawNeedBar("FEZES", poopUrge, 46f);
        }
    }

    private void DrawNeedBar(string label, float value, float y)
    {
        float barW = 180f;
        float barH = 16f;
        float x = Screen.width - barW - 20f;
        float normalized = Mathf.Clamp01(value / 100f);
        Color fillColor = new Color(1f, 1f, 1f, 0.42f);
        if (value >= 85f) fillColor = new Color(0.82f, 0.04f, 0.035f, 0.68f);
        else if (value >= 60f) fillColor = new Color(0.95f, 0.18f, 0.14f, 0.55f);

        // Contorno e trilho inspirados nas barras nativas de condição.
        GUI.color = new Color(0f, 0f, 0f, 0.42f);
        GUI.DrawTexture(new Rect(x, y, barW, barH), Texture2D.whiteTexture);
        GUI.color = new Color(0.08f, 0.08f, 0.08f, 0.24f);
        GUI.DrawTexture(new Rect(x + 1f, y + 1f, barW - 2f, barH - 2f), Texture2D.whiteTexture);
        if (normalized > 0f)
        {
            GUI.color = fillColor;
            GUI.DrawTexture(new Rect(x + 2f, y + 2f, (barW - 4f) * normalized, barH - 4f), Texture2D.whiteTexture);
        }

        GUI.color = Color.white;
        if (needBarStyle == null)
        {
            needBarStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 10,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft
            };
            needBarStyle.normal.textColor = Color.white;
            needPercentageStyle = new GUIStyle(needBarStyle) { alignment = TextAnchor.MiddleRight };
        }
        string percentage = Mathf.RoundToInt(value) + "%";
        GUI.color = new Color(0f, 0f, 0f, 0.62f);
        GUI.Label(new Rect(x + 6f, y + 1f, barW - 10f, barH), label, needBarStyle);
        GUI.Label(new Rect(x + 6f, y + 1f, barW - 10f, barH), percentage, needPercentageStyle);
        GUI.color = new Color(1f, 1f, 1f, 0.78f);
        GUI.Label(new Rect(x + 5f, y, barW - 10f, barH), label, needBarStyle);
        GUI.Label(new Rect(x + 5f, y, barW - 10f, barH), percentage, needPercentageStyle);
    }

    // =====================================================
    // CARGA DE SONIDOS
    // =====================================================

    private IEnumerator LoadSounds()
    {
        string soundsPath = Path.Combine(Application.streamingAssetsPath, "Sounds");

        string peePath = Path.Combine(soundsPath, PEE_SOUND_FILENAME);
        if (File.Exists(peePath))
        {
            string peeUri = "file://" + peePath.Replace("\\", "/");
            WWW wwwPee = new WWW(peeUri);
            yield return wwwPee;
            if (string.IsNullOrEmpty(wwwPee.error))
                peeSoundClip = wwwPee.GetAudioClip(false, false, AudioType.WAV);
            else
                Debug.LogWarning("BodilyNeedsSystem: falha ao carregar pee.wav existente: " + wwwPee.error);
        }

        string poopPath = Path.Combine(soundsPath, POOP_SOUND_FILENAME);
        if (File.Exists(poopPath))
        {
            string poopUri = "file://" + poopPath.Replace("\\", "/");
            WWW wwwPoop = new WWW(poopUri);
            yield return wwwPoop;
            if (string.IsNullOrEmpty(wwwPoop.error))
                poopSoundClip = wwwPoop.GetAudioClip(false, false, AudioType.WAV);
            else
                Debug.LogWarning("BodilyNeedsSystem: falha ao carregar poop.wav existente: " + wwwPoop.error);
        }

        Debug.Log("BodilyNeedsSystem: Sonidos listos. Pee=" + (peeSoundClip != null) +
                  " Poop=" + (poopSoundClip != null));
    }

    // =====================================================
    // BLOQUEO DE JUGADOR
    // =====================================================

    private void LockPlayer(bool locked)
    {
        try
        {
            Player p = Player.Get();
            if (p == null) return;
            if (locked) { p.BlockMoves(); playerLockedByNeeds = true; }
            else { p.UnblockMoves(); p.UnblockRotation(); playerLockedByNeeds = false; }
        }
        catch (Exception e) { Debug.LogWarning("BodilyNeedsSystem: LockPlayer: " + e.Message); }
    }

    // =====================================================
    // CÁMARA - PITCH (arriba/abajo)
    // =====================================================

    private IEnumerator RotateCameraTo(float targetPitch, float speed)
    {
        if (playerCamera == null) yield break;
        float current = playerCamera.transform.localEulerAngles.x;
        if (current > 180f) current -= 360f;
        float duration = Mathf.Max(Mathf.Abs(targetPitch - current) / (speed * 30f), 0.3f);
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            float np = Mathf.Lerp(current, targetPitch, t);
            Vector3 e = playerCamera.transform.localEulerAngles;
            e.x = np < 0f ? np + 360f : np;
            playerCamera.transform.localEulerAngles = e;
            yield return null;
        }
    }

    // =====================================================
    // CÁMARA - YAW (izquierda/derecha)
    // =====================================================

    private IEnumerator RotateCameraYawTo(float targetYaw, float speed)
    {
        if (playerCamera == null) yield break;
        float current = playerCamera.transform.eulerAngles.y;
        float duration = Mathf.Max(Mathf.Abs(Mathf.DeltaAngle(current, targetYaw)) / (speed * 30f), 0.4f);
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            float ny = Mathf.LerpAngle(current, targetYaw, t);
            Vector3 e = playerCamera.transform.eulerAngles;
            e.y = ny;
            playerCamera.transform.eulerAngles = e;
            yield return null;
        }
    }

    // =====================================================
    // FADE
    // =====================================================

    private IEnumerator FadeBlack(float from, float to)
    {
        float duration = Mathf.Max(Mathf.Abs(to - from) / FADE_SPEED, 0.1f);
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            blackoutAlpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }
        blackoutAlpha = to;
    }

    // =====================================================
    // MATERIAL PARTÍCULAS
    // =====================================================

    private Material GetParticleMaterial(Color color)
    {
        Material vomitMat = Resources.Load<Material>("Vomit");
        if (vomitMat != null)
        {
            Material mat = new Material(vomitMat);
            mat.color = color;
            return mat;
        }

        Shader shader = Shader.Find("Unlit/Color");
        if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
        if (shader == null) shader = Shader.Find("Mobile/Particles/Additive");
        if (shader == null) shader = Shader.Find("Legacy Shaders/Particles/Additive");
        if (shader == null) shader = Shader.Find("Standard");

        Material mat2 = new Material(shader);
        mat2.color = color;
        if (mat2.HasProperty("_TintColor"))
            mat2.SetColor("_TintColor", new Color(color.r, color.g, color.b, 0.5f));
        if (mat2.HasProperty("_EmissionColor"))
            mat2.SetColor("_EmissionColor", color);
        return mat2;
    }

    // =====================================================
    // PARTÍCULAS PIS (amarillo)
    // =====================================================

    private void StartPeeParticles()
    {
        if (Player.Get() == null) return;

        GameObject go = new GameObject("PeeEffect");
        go.transform.SetParent(Player.Get().transform);
        go.transform.localPosition = new Vector3(0f, 0.6f, 0.1f); // más abajo de la cintura
        go.transform.localRotation = Quaternion.Euler(80f, 0f, 0f);

        peeParticles = go.AddComponent<ParticleSystem>();

        var rend = go.GetComponent<ParticleSystemRenderer>();
        rend.material = GetParticleMaterial(new Color(0.95f, 0.88f, 0.05f, 1f));
        rend.renderMode = ParticleSystemRenderMode.Billboard;

        var main = peeParticles.main;
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.95f, 0.88f, 0.05f, 1f));
        main.startSize = new ParticleSystem.MinMaxCurve(0.015f, 0.03f); // más pequeño
        main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 3.5f);
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.4f, 0.7f);
        main.gravityModifier = 2.5f;
        main.loop = true;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = peeParticles.emission;
        emission.rateOverTime = 120f;

        var shape = peeParticles.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 5f;
        shape.radius = 0.01f;

        peeParticles.Play();
    }

    private void StopPeeParticles()
    {
        if (peeParticles != null)
        {
            peeParticles.Stop();
            Destroy(peeParticles.gameObject, 1.5f);
            peeParticles = null;
        }
    }

    // =====================================================
    // PARTÍCULAS OLOR DRENAJE (café sutil, en punto final)
    // =====================================================

    private GameObject CreateDrainSmellParticles(Vector3 position)
    {
        GameObject go = new GameObject("DrainSmell");
        go.transform.position = position + Vector3.up * 0.05f;

        ParticleSystem ps = go.AddComponent<ParticleSystem>();

        var rend = go.GetComponent<ParticleSystemRenderer>();
        rend.material = GetParticleMaterial(new Color(0.35f, 0.18f, 0.05f, 0.4f));
        rend.renderMode = ParticleSystemRenderMode.Billboard;

        var main = ps.main;
        main.startColor = new ParticleSystem.MinMaxGradient(
                                   new Color(0.35f, 0.18f, 0.05f, 0.5f),
                                   new Color(0.25f, 0.12f, 0.03f, 0.2f));
        main.startSize = new ParticleSystem.MinMaxCurve(0.02f, 0.05f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.02f, 0.06f); // casi no sube
        main.startLifetime = new ParticleSystem.MinMaxCurve(2f, 4f);
        main.gravityModifier = -0.02f; // sube muy suavemente (olor)
        main.loop = true;
        main.playOnAwake = true;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = 3f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.1f;

        ps.Play();
        return go;
    }

    // =====================================================
    // ACCIÓN: ORINAR (X)
    // =====================================================

    private IEnumerator DoPee()
    {
        if (peeUrge < PEE_MIN_TO_USE) { isBusy = false; peeCoroutine = null; yield break; }
        isBusy = true;
        peeOriginalPitch = GetCameraPitch();

        LockPlayer(true);

        yield return StartCoroutine(RotateCameraTo(peeOriginalPitch, CAM_ANIM_SPEED));
        yield return new WaitForSeconds(0.15f);
        yield return StartCoroutine(RotateCameraTo(PEE_LOOK_DOWN_ANGLE, CAM_ANIM_SPEED));
        yield return new WaitForSeconds(0.2f);

        StartPeeParticles();


        float waitTime = 10f;
        if (peeSoundClip != null)
        {
            AudioSource.PlayClipAtPoint(peeSoundClip, Player.Get().transform.position, 3f);
            waitTime = peeSoundClip.length;
        }


        yield return new WaitForSeconds(waitTime);

        StopPeeParticles();
        yield return StartCoroutine(RotateCameraTo(peeOriginalPitch, CAM_ANIM_SPEED));

        LockPlayer(false);
        peeUrge = 0f;
        SaveToDisk();
        isBusy = false;
        peeCoroutine = null;
        Debug.Log("BodilyNeedsSystem: urina concluída; necessidade zerada.");
    }

    // =====================================================
    // ACCIÓN: DEFECAR (K)
    // =====================================================

    private IEnumerator DoPoop()
    {
        if (poopUrge < POOP_MIN_TO_USE) { isBusy = false; poopCoroutine = null; yield break; }
        isBusy = true;
        poopOriginalPitch = GetCameraPitch();
        LockPlayer(true);

        yield return StartCoroutine(RotateCameraTo(POOP_LOOK_DOWN_ANGLE, CAM_ANIM_SPEED));
        yield return new WaitForSeconds(0.3f);

        // Fade a negro
        yield return StartCoroutine(FadeBlack(0f, 1f));

        if (poopSoundClip != null)
            AudioSource.PlayClipAtPoint(poopSoundClip, Player.Get().transform.position, 3f);

        yield return new WaitForSeconds(POOP_BLACKOUT_DURATION);

        // ¿Drenaje cercano? → zona segura, fade normal y listo
        if (IsNearDrain(GetPlayerFeetPos()))
        {
            Debug.Log("BodilyNeedsSystem: Drenaje cercano. Zona segura.");
            yield return StartCoroutine(FadeBlack(1f, 0f));
            yield return StartCoroutine(RotateCameraTo(poopOriginalPitch, CAM_ANIM_SPEED * 0.5f));
            LockPlayer(false);
            poopUrge = 0f;
            SaveToDisk();
            isBusy = false;
            poopCoroutine = null;
            Debug.Log("BodilyNeedsSystem: defecação segura concluída; necessidade zerada.");
            yield break;
        }

        // Calcular probabilidad de evento
        float chance = IsNightTime() ? EVENT_CHANCE_NIGHT : EVENT_CHANCE_DAY;
        bool doEvent = UnityEngine.Random.value < chance;

        if (doEvent)
        {
            bool isKidnap = UnityEngine.Random.value < 0.5f;
            if (isKidnap)
                yield return StartCoroutine(DoKidnap());
            else
                yield return StartCoroutine(DoJaguarAttack());
        }
        else
        {
            yield return StartCoroutine(FadeBlack(1f, 0f));
        }

        yield return StartCoroutine(RotateCameraTo(poopOriginalPitch, CAM_ANIM_SPEED * 0.5f));
        LockPlayer(false);
        poopUrge = 0f;
        SaveToDisk();

        isBusy = false;
        poopCoroutine = null;
        Debug.Log("BodilyNeedsSystem: defecação concluída; necessidade zerada.");
    }

    // =====================================================
    // EVENTO 1: SECUESTRO
    // =====================================================

    private IEnumerator DoKidnap()
    {
        yield return new WaitForSeconds(3f);
        yield return StartCoroutine(FadeBlack(1f, 0f));

        try
        {
            // Spawn del jaguar a 15m a la derecha usando el mismo método que Ambushes
            Vector3 rightDir = Player.Get().transform.right;
            Vector3 spawnPos = Player.Get().transform.position + rightDir * JAGUAR_SPAWN_DISTANCE;
            spawnPos.y = MainLevel.GetTerrainY(spawnPos);

            GameObject prefab = GreenHellGame.Instance.GetPrefab(AI.AIID.Jaguar.ToString());
            if (prefab != null)
            {
                GameObject enemy = UnityEngine.Object.Instantiate(prefab, spawnPos, Quaternion.identity);
                AI ai = enemy.GetComponent<AI>();
                if (ai != null)
                {
                    // Mismo truco que usas en SpawnEnPoint: daño mínimo para activar aggro
                    DamageInfo info = new DamageInfo
                    {
                        m_Damage = 0.01f,
                        m_Damager = Player.Get().gameObject,
                        m_Position = spawnPos
                    };
                    ai.TakeDamage(info);
                }
            }

            // Dañar al jugador levemente
            PlayerConditionModule cond = PlayerConditionModule.Get();
            if (cond != null)
                cond.m_HP = Mathf.Max(1f, cond.m_HP - JAGUAR_INITIAL_DAMAGE);
        }
        catch (Exception e)
        {
            Debug.LogWarning("BodilyNeedsSystem: Error spawneando jaguar: " + e.Message);
        }

        // Rotar cámara 90° a la derecha
        float currentYaw = playerCamera != null ? playerCamera.transform.eulerAngles.y : 0f;
        yield return StartCoroutine(RotateCameraYawTo(currentYaw + 90f, CAM_ANIM_SPEED));


        yield return new WaitForSeconds(1f);
    }

    // =====================================================
    // EVENTO 2: ATAQUE DE JAGUAR
    // Secuencia: 3s negro → quitar negro → spawn jaguar → mirar derecha → 1s → devolver control
    // =====================================================

    private IEnumerator DoJaguarAttack()
    {
        yield return new WaitForSeconds(3f);
        yield return StartCoroutine(FadeBlack(1f, 0f));

        try
        {
            // Spawn del jaguar a 15m a la derecha usando el mismo método que Ambushes
            Vector3 rightDir = Player.Get().transform.right;
            Vector3 spawnPos = Player.Get().transform.position + rightDir * JAGUAR_SPAWN_DISTANCE;
            spawnPos.y = MainLevel.GetTerrainY(spawnPos);

            GameObject prefab = GreenHellGame.Instance.GetPrefab(AI.AIID.Jaguar.ToString());
            if (prefab != null)
            {
                GameObject enemy = UnityEngine.Object.Instantiate(prefab, spawnPos, Quaternion.identity);
                AI ai = enemy.GetComponent<AI>();
                if (ai != null)
                {
                    // Mismo truco que usas en SpawnEnPoint: daño mínimo para activar aggro
                    DamageInfo info = new DamageInfo
                    {
                        m_Damage = 0.01f,
                        m_Damager = Player.Get().gameObject,
                        m_Position = spawnPos
                    };
                    ai.TakeDamage(info);
                }
            }

            // Dañar al jugador levemente
            PlayerConditionModule cond = PlayerConditionModule.Get();
            if (cond != null)
                cond.m_HP = Mathf.Max(1f, cond.m_HP - JAGUAR_INITIAL_DAMAGE);
        }
        catch (Exception e)
        {
            Debug.LogWarning("BodilyNeedsSystem: Error spawneando jaguar: " + e.Message);
        }

        // Rotar cámara 90° a la derecha
        float currentYaw = playerCamera != null ? playerCamera.transform.eulerAngles.y : 0f;
        yield return StartCoroutine(RotateCameraYawTo(currentYaw + 90f, CAM_ANIM_SPEED));


        yield return new WaitForSeconds(1f);
    }

    // =====================================================
    // SISTEMA DE DRENAJE (O + O)
    // Invisible en mundo, con partículas de olor en punto final
    // =====================================================

    private void HandleDrainInput()
    {
        if (!isDrainingMode)
        {
            isDrainingMode = true;
            hasStartPoint = false;

            // Blueprint temporal azul solo durante construcción
            GameObject bpGo = new GameObject("DrainBlueprint");
            blueprintLR = bpGo.AddComponent<LineRenderer>();
            blueprintLR.startWidth = 0.06f;
            blueprintLR.endWidth = 0.06f;
            blueprintLR.positionCount = 2;

            Shader bpShader = Shader.Find("Unlit/Color") ?? Shader.Find("Standard");
            Material bpMat = new Material(bpShader);
            bpMat.color = new Color(0.2f, 0.75f, 1f, 0.9f);
            blueprintLR.material = bpMat;

            Vector3 p = GetPlayerFeetPos() + Vector3.up * 0.05f;
            blueprintLR.SetPosition(0, p);
            blueprintLR.SetPosition(1, p);
            blueprintLine = bpGo;
            return;
        }

        if (!hasStartPoint)
        {
            drainStart = GetPlayerFeetPos();
            hasStartPoint = true;
            blueprintLR.SetPosition(0, drainStart + Vector3.up * 0.05f);
            return;
        }

        // Confirmar drenaje
        Vector3 drainEnd = GetPlayerFeetPos();
        DrainData drain = new DrainData
        {
            startX = drainStart.x,
            startY = drainStart.y,
            startZ = drainStart.z,
            endX = drainEnd.x,
            endY = drainEnd.y,
            endZ = drainEnd.z
        };
        saveData.drains.Add(drain);
        SaveToDisk();

        // Crear partículas de olor en el punto FINAL del drenaje
        GameObject smell = CreateDrainSmellParticles(drainEnd);
        drainSmellObjects.Add(smell);

        GameObject smellStart = CreateDrainSmellParticles(drainStart);
        drainSmellObjects.Add(smellStart);

        // Destruir blueprint
        CancelDrainMode();

        Debug.Log("BodilyNeedsSystem: Drenaje creado. Olor en punto final.");
    }

    private void CancelDrainMode()
    {
        if (blueprintLine != null) Destroy(blueprintLine);
        blueprintLine = null;
        blueprintLR = null;
        isDrainingMode = false;
        hasStartPoint = false;
    }

    private void TryDestroyNearbyDrain()
    {
        Vector3 pos = GetPlayerFeetPos();
        for (int i = saveData.drains.Count - 1; i >= 0; i--)
        {
            DrainData d = saveData.drains[i];
            if (DistanceToSegment(pos,
                new Vector3(d.startX, d.startY, d.startZ),
                new Vector3(d.endX, d.endY, d.endZ)) <= DRAIN_USE_RADIUS)
            {
                Vector3 start = new Vector3(d.startX, d.startY, d.startZ);
                Vector3 end = new Vector3(d.endX, d.endY, d.endZ);

                // No depender de índices: la versión antigua agregaba los
                // emisores en orden final/inicio, mientras la recarga usaba
                // inicio/final. Eliminar por la posición real de ambas pontas.
                for (int smellIndex = drainSmellObjects.Count - 1; smellIndex >= 0; smellIndex--)
                {
                    GameObject smell = drainSmellObjects[smellIndex];
                    if (smell == null ||
                        Vector3.Distance(smell.transform.position, start) < 0.25f ||
                        Vector3.Distance(smell.transform.position, end) < 0.25f)
                    {
                        if (smell != null) Destroy(smell);
                        drainSmellObjects.RemoveAt(smellIndex);
                    }
                }

                // Limpia también emisores huérfanos creados por versiones
                // anteriores y que ya no estén registrados en la lista.
                ParticleSystem[] particles = FindObjectsOfType<ParticleSystem>();
                foreach (ParticleSystem particle in particles)
                {
                    if (particle == null || particle.gameObject.name != "DrainSmell") continue;
                    Vector3 smellPos = particle.transform.position;
                    if (Vector3.Distance(smellPos, start) < 0.25f ||
                        Vector3.Distance(smellPos, end) < 0.25f)
                    {
                        Destroy(particle.gameObject);
                    }
                }
                saveData.drains.RemoveAt(i);
                SaveToDisk();
                Debug.Log("BodilyNeedsSystem: Drenaje destruido.");
                return;
            }
        }
        Debug.Log("BodilyNeedsSystem: No hay drenaje cercano.");
    }

    private bool IsNearDrain(Vector3 pos)
    {
        foreach (DrainData d in saveData.drains)
        {
            if (DistanceToSegment(pos,
                new Vector3(d.startX, d.startY, d.startZ),
                new Vector3(d.endX, d.endY, d.endZ)) <= DRAIN_USE_RADIUS)
                return true;
        }
        return false;
    }

    private float DistanceToSegment(Vector3 point, Vector3 a, Vector3 b)
    {
        Vector3 ab = b - a;
        if (ab.sqrMagnitude < 0.0001f) return Vector3.Distance(point, a);
        float t = Mathf.Clamp01(Vector3.Dot(point - a, ab) / ab.sqrMagnitude);
        return Vector3.Distance(point, a + t * ab);
    }

    // =====================================================
    // RECREAR OBJETOS AL CARGAR
    // =====================================================

    public void RespawnDrainSmells()
    {
        foreach (var go in drainSmellObjects)
            if (go != null) Destroy(go);
        drainSmellObjects.Clear();

        foreach (DrainData d in saveData.drains)
        {
            Vector3 startPos = new Vector3(d.startX, d.startY, d.startZ);
            drainSmellObjects.Add(CreateDrainSmellParticles(startPos));

            Vector3 endPos = new Vector3(d.endX, d.endY, d.endZ);
            drainSmellObjects.Add(CreateDrainSmellParticles(endPos));

        }
    }

    // =====================================================
    // PERSISTENCIA
    // =====================================================

    private void SaveToDisk()
    {
        if (string.IsNullOrEmpty(currentSavePath)) return;
        try
        {
            saveData.peeUrge = peeUrge;
            saveData.poopUrge = poopUrge;
            string dir = Path.GetDirectoryName(currentSavePath);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(currentSavePath, JsonUtility.ToJson(saveData, true));
        }
        catch (Exception e) { Debug.LogError("BodilyNeedsSystem: SaveToDisk: " + e.Message); }
    }

    private void LoadFromDisk()
    {
        try
        {
            if (string.IsNullOrEmpty(currentSavePath) || !File.Exists(currentSavePath))
            {
                saveData = new NecessitiesSave();
                peeUrge = 0f;
                poopUrge = 0f;
                return;
            }
            string json = File.ReadAllText(currentSavePath);
            if (string.IsNullOrWhiteSpace(json)) throw new InvalidDataException("JSON vazio.");
            saveData = JsonUtility.FromJson<NecessitiesSave>(json);
            if (saveData == null) throw new InvalidDataException("JSON não produziu dados válidos.");
            if (saveData.drains == null) saveData.drains = new List<DrainData>();
            peeUrge = Mathf.Clamp(saveData.peeUrge, 0f, 100f);
            poopUrge = Mathf.Clamp(saveData.poopUrge, 0f, 100f);
            saveData.peeProductionSeconds = Mathf.Max(0f, saveData.peeProductionSeconds);
            saveData.poopProductionSeconds = Mathf.Max(0f, saveData.poopProductionSeconds);
            Debug.Log("BodilyNeedsSystem: Drenajes cargados: " + saveData.drains.Count);
        }
        catch (Exception e)
        {
            SaveSystem.PreserveCorruptFile(currentSavePath);
            Debug.LogError("BodilyNeedsSystem: LoadFromDisk: " + e.Message);
            saveData = new NecessitiesSave();
            peeUrge = 0f;
            poopUrge = 0f;
        }
    }

    private bool IsGameplayInputBlocked()
    {
        return LJO_BuildMenu.IsMenuOpen || Cursor.visible;
    }

    private bool IsGameplayHudVisible()
    {
        if (!isGameplaySessionActive || Player.Get() == null || MainLevel.Instance == null) return false;
        if (string.IsNullOrEmpty(SaveGame.s_MainSaveName)) return false;
        if (blackoutAlpha > 0.01f || IsGameplayInputBlocked()) return false;
        MainMenuManager menu = MainMenuManager.Get();
        return menu == null || menu.GetActiveScreen() == null;
    }

    private float GetCameraPitch()
    {
        if (playerCamera == null) return 0f;
        float pitch = playerCamera.transform.localEulerAngles.x;
        return pitch > 180f ? pitch - 360f : pitch;
    }

    private void RestoreCameraPitch(float pitch)
    {
        if (playerCamera == null) return;
        Vector3 e = playerCamera.transform.localEulerAngles;
        e.x = pitch < 0f ? pitch + 360f : pitch;
        playerCamera.transform.localEulerAngles = e;
    }

    private void CancelPee(string reason)
    {
        if (peeCoroutine != null) StopCoroutine(peeCoroutine);
        StopPeeParticles();
        RestoreCameraPitch(peeOriginalPitch);
        LockPlayer(false);
        blackoutAlpha = 0f;
        isBusy = false;
        peeCoroutine = null;
        Debug.Log("BodilyNeedsSystem: urina " + reason + "; câmera e controles restaurados.");
    }

    private void ResetActiveAction()
    {
        bool wasPeeing = peeCoroutine != null;
        bool wasPooping = poopCoroutine != null;
        if (peeCoroutine != null) StopCoroutine(peeCoroutine);
        if (poopCoroutine != null) StopCoroutine(poopCoroutine);
        StopPeeParticles();
        if (wasPeeing) RestoreCameraPitch(peeOriginalPitch);
        else if (wasPooping) RestoreCameraPitch(poopOriginalPitch);
        blackoutAlpha = 0f;
        if (playerLockedByNeeds) LockPlayer(false);
        peeCoroutine = null;
        poopCoroutine = null;
        isBusy = false;
    }

    void OnDisable()
    {
        isGameplaySessionActive = false;
        ResetActiveAction();
    }

    public void OnSave() => SaveToDisk();

    public void ConfigureSaveSlot(int slot, string modePrefix)
    {
        currentSavePath = Path.Combine(SAVE_FOLDER, modePrefix + "_slot" + slot + ".json");
        LoadFromDisk();
        RespawnDrainSmells();
        isGameplaySessionActive = true;
        Debug.Log("BodilyNeedsSystem: save isolado configurado para " + modePrefix + " slot " + slot + ".");
    }

    private void ActivateUrineProduction()
    {
        saveData.peeProductionSeconds = Mathf.Max(saveData.peeProductionSeconds, PEE_PRODUCTION_DURATION);
        SaveToDisk();
        Debug.Log("BodilyNeedsSystem: bebida confirmada; produção de urina ativada por 30 minutos.");
    }

    private void ActivateDefecationProduction()
    {
        saveData.poopProductionSeconds = Mathf.Max(saveData.poopProductionSeconds, POOP_PRODUCTION_DURATION);
        SaveToDisk();
        Debug.Log("BodilyNeedsSystem: refeição confirmada; produção de fezes ativada por 60 minutos.");
    }

    [HarmonyPatch(typeof(EatingController), "OnDrink")]
    private static class Patch_EatingController_OnDrink
    {
        private static void Postfix()
        {
            BodilyNeedsSystem system = UnityEngine.Object.FindObjectOfType<BodilyNeedsSystem>();
            if (system != null) system.ActivateUrineProduction();
        }
    }

    [HarmonyPatch(typeof(EatingController), "OnEat")]
    private static class Patch_EatingController_OnEat
    {
        private static void Postfix()
        {
            BodilyNeedsSystem system = UnityEngine.Object.FindObjectOfType<BodilyNeedsSystem>();
            if (system != null) system.ActivateDefecationProduction();
        }
    }

    // =====================================================
    // UTILIDADES
    // =====================================================

    private bool IsNightTime()
    {
        try
        {
            TOD_Sky sky = FindObjectOfType<TOD_Sky>();
            if (sky != null)
            {
                float h = sky.Cycle.Hour;
                return h >= 20f || h < 5f;
            }
        }
        catch { }
        int hour = DateTime.Now.Hour;
        return hour >= 20 || hour < 5;
    }

    private Vector3 GetPlayerFeetPos()
    {
        return Player.Get() != null ? Player.Get().transform.position : Vector3.zero;
    }

    // =====================================================
    // INICIALIZACIÓN EXTERNA
    // En tu clase principal: BodilyNeedsSystem.Initialize(this.gameObject);
    // =====================================================

    public static BodilyNeedsSystem Initialize(GameObject go)
    {
        var sys = go.AddComponent<BodilyNeedsSystem>();
        Debug.Log("BodilyNeedsSystem: Inicializado.");
        Debug.Log("  X   = Orinar (X otra vez = cancelar)");
        Debug.Log("  K   = Defecar (noche 5% / día 1% → secuestro o jaguar)");
        Debug.Log("  O→O = Crear drenaje (zona segura, olor en punto final)");
        Debug.Log("  I   = Destruir drenaje cercano");
        return sys;
    }
}
