// Propósito: Controlador avanzado del sistema de Cañerías (Aqueducts) para LJO.
// Dibuja tuberías, detecta agua, transporta líquidos, llena recipientes y permite beber.
// Autor: Leuan

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJO_WaterPiping : MonoBehaviour
{
    // Permite que otros sistemas del mod no capturen la misma tecla O
    // mientras el jugador está colocando una cañería.
    public static bool IsBuildingPipeMode = false;

    // =====================================================
    // ESTRUCTURA DE LA CAÑERÍA ACTIVA
    // =====================================================
    public class ActivePipeWrapper
    {
        public RealisticDifficulty.SaveData.AqueductData data;
        public GameObject pipeObj;
        public LineRenderer lr;
        public GameObject particlesObj;
        public ParticleSystem pSystem;
        public bool isPumpingWater = false;
        public Material bambooMaterial;
        public Material nodeMaterial;
        public Texture2D bambooTexture;
    }

    // =====================================================
    // ESTADO DE CONSTRUCCIÓN
    // =====================================================
    private bool isBuildingPipe = false;
    private bool hasStartPoint = false;
    private bool startPointWasInWater = false;
    private Vector3 startPoint = Vector3.zero;

    private GameObject previewLineObj;
    private LineRenderer previewLR;
    private bool canDrinkFromPipe = false;

    private List<ActivePipeWrapper> activePipesList = new List<ActivePipeWrapper>();

    public bool TryDestroyNearbyPipe()
    {
        if (Player.Get() == null || RealisticDifficulty.Instance == null) return false;

        Vector3 playerPos = GetPlayerFeetPos();
        ActivePipeWrapper target = null;
        float closestDistance = 3.0f;

        foreach (ActivePipeWrapper pipe in activePipesList)
        {
            if (pipe == null || pipe.data == null) continue;

            Vector3 start = new Vector3(pipe.data.sX, pipe.data.sY, pipe.data.sZ);
            Vector3 end = new Vector3(pipe.data.eX, pipe.data.eY, pipe.data.eZ);
            float distance = DistanceToSegment(playerPos, start, end);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                target = pipe;
            }
        }

        if (target == null) return false;

        if (target.pipeObj != null) Destroy(target.pipeObj);
        if (target.particlesObj != null) Destroy(target.particlesObj);
        if (target.bambooMaterial != null) Destroy(target.bambooMaterial);
        if (target.nodeMaterial != null) Destroy(target.nodeMaterial);
        if (target.bambooTexture != null) Destroy(target.bambooTexture);

        activePipesList.Remove(target);
        if (RealisticDifficulty.Instance.sessionData.activePipes != null)
        {
            RealisticDifficulty.Instance.sessionData.activePipes.Remove(target.data);
        }

        RealisticDifficulty.Instance.OnSave();
        Debug.Log($"LJO_WaterPiping: [DESTRUIDA] Cañería eliminada con I. Distancia={closestDistance:F2}m.");
        return true;
    }

    private float DistanceToSegment(Vector3 point, Vector3 start, Vector3 end)
    {
        Vector3 segment = end - start;
        if (segment.sqrMagnitude < 0.0001f) return Vector3.Distance(point, start);
        float t = Mathf.Clamp01(Vector3.Dot(point - start, segment) / segment.sqrMagnitude);
        return Vector3.Distance(point, start + t * segment);
    }

    // =====================================================
    // SUSCRIPCIÓN AL MENÚ
    // =====================================================
    void OnEnable()
    {
        LJO_BuildMenu.OnBuildRequested += HandleBuildRequest;
    }

    void OnDisable()
    {
        LJO_BuildMenu.OnBuildRequested -= HandleBuildRequest;
        IsBuildingPipeMode = false;
    }

    private void HandleBuildRequest(string buildId)
    {
        if (buildId == "bamboo_pipe")
        {
            int blowpipes = InventoryBackpack.Get().GetItemsCount(Enums.ItemID.Bamboo_Blowpipe);
            if (blowpipes > 0)
            {
                StartBuildingMode();
            }
            else
            {
                // PlayerAudioModule.Get().play(); // Sonido de error nativo
                Debug.Log("LJO_WaterPiping: [RECHAZADO] No tienes Lanzadores de Bambú.");
            }
        }
        else if (buildId == "pipe_camo")
        {
            TryCamouflagePipe();
        }
    }

    // =====================================================
    // LÓGICA DE DIBUJO Y CONSTRUCCIÓN
    // =====================================================
    void Update()
    {
        if (isBuildingPipe)
        {
            if (hasStartPoint && previewLR != null)
            {
                Vector3 currentPos = GetPlayerFeetPos() + Vector3.up * 0.2f;
                previewLR.SetPosition(0, startPoint + Vector3.up * 0.2f);
                previewLR.SetPosition(1, currentPos);
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CancelBuilding();
                return;
            }

            if (Input.GetKeyDown(KeyCode.O))
            {
                if (!hasStartPoint)
                {
                    startPoint = GetPlayerFeetPos();
                    startPointWasInWater = CheckIfInWater(startPoint);
                    hasStartPoint = true;
                    CreatePreviewLine();
                    Debug.Log($"LJO_WaterPiping: [PUNTO INICIAL] {startPoint} Agua={startPointWasInWater}");
                }
                else
                {
                    ConfirmPipePlacement();
                }
            }
        }

        // Bucle de interacción para beber agua (Fuera del modo construcción)
        if (!isBuildingPipe)
        {
            UpdateDrinkingInteraction();
        }
        else
        {
            canDrinkFromPipe = false;
        }
    }

    void OnGUI()
    {
        if (isBuildingPipe)
        {
            DrawBuildInstructions();
        }
        else if (canDrinkFromPipe)
        {
            DrawDrinkInteraction();
        }
    }

    // =====================================================
    // INTERACCIÓN DE BEBER AGUA EN EL PUNTO B
    // =====================================================
    private void UpdateDrinkingInteraction()
    {
        canDrinkFromPipe = false;

        Vector3 playerPos = GetPlayerFeetPos();
        ActivePipeWrapper closestPipe = null;
        float minDistance = 2.0f; // Radio para poder beber

        foreach (var pipe in activePipesList)
        {
            if (!pipe.isPumpingWater)
            {
                continue; // Solo si trae agua
            }

            Vector3 endPos = new Vector3(pipe.data.eX, pipe.data.eY, pipe.data.eZ);
            float dist = Vector3.Distance(playerPos, endPos);

            if (dist < minDistance)
            {
                minDistance = dist;
                closestPipe = pipe;
            }
        }

        if (closestPipe != null)
        {
            canDrinkFromPipe = true;

            if (Input.GetKeyDown(KeyCode.E))
            {
                DrinkFromPipe();
            }
        }
    }

    private void DrawDrinkInteraction()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 24;
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = new Color(0.2f, 0.7f, 0.9f);

        GUI.Label(new Rect(0, Screen.height / 2 + 100, Screen.width, 50),
            "💧 Presiona [E] para beber agua sucia", style);
    }

    private void DrinkFromPipe()
    {
        PlayerConditionModule condition = PlayerConditionModule.Get();

        if (condition != null)
        {
            // Efecto de Beber Agua Sucia
            condition.m_Hydration = condition.GetMaxHydration(); // Llena la sed

            // Efectos negativos
            condition.m_Dirtiness += 2f;

            PlayerAudioModule.Get().PlayWaterSpillSound(1f); // Sonido de salpicadura
            PlayerAudioModule.Get().PlayBreathingSound(); // El Bip solicitado
        }
    }

    // =====================================================
    // CONFIRMACIÓN Y CÁLCULO DE AGUA
    // =====================================================
    private void ConfirmPipePlacement()
    {
        try
        {
            InventoryBackpack backpack = InventoryBackpack.Get();
            if (backpack == null)
            {
                Debug.LogError("LJO_WaterPiping: [ERROR] No se encontró InventoryBackpack.");
                return;
            }

            Vector3 endPoint = GetPlayerFeetPos();
            float distance = Vector3.Distance(startPoint, endPoint);
            int cost = Mathf.Max(1, Mathf.CeilToInt(distance / 10f));
            int currentPipes = backpack.GetItemsCount(Enums.ItemID.Bamboo_Blowpipe);

            Debug.Log($"LJO_WaterPiping: [CONFIRMAR] Distancia={distance:F1}m Costo={cost} EnMochila={currentPipes}");

            if (currentPipes < cost)
            {
                Debug.Log($"LJO_WaterPiping: [RECHAZADO] Recursos insuficientes: {currentPipes}/{cost}.");
                PlayerAudioModule audio = PlayerAudioModule.Get();
                if (audio != null) audio.PlayBreathingSound();
                return;
            }

            // Reunir todos los objetos antes de retirar cualquiera. De este modo
            // evitamos un consumo parcial si la lista real no coincide con el contador.
            List<Item> itemsToConsume = new List<Item>();
            if (backpack.m_Items != null)
            {
                foreach (Item item in backpack.m_Items)
                {
                    if (item != null && item.m_Info != null &&
                        item.m_Info.m_ID == Enums.ItemID.Bamboo_Blowpipe)
                    {
                        itemsToConsume.Add(item);
                        if (itemsToConsume.Count >= cost) break;
                    }
                }
            }

            if (itemsToConsume.Count < cost)
            {
                Debug.LogError($"LJO_WaterPiping: [ERROR INVENTARIO] GetItemsCount encontró {currentPipes}, " +
                    $"pero m_Items sólo permitió localizar {itemsToConsume.Count}. No se consumió nada.");
                return;
            }

            RealisticDifficulty mod = RealisticDifficulty.Instance;
            if (mod == null)
            {
                Debug.LogError("LJO_WaterPiping: [ERROR] RealisticDifficulty.Instance es null.");
                return;
            }

            if (mod.sessionData == null) mod.sessionData = new RealisticDifficulty.SaveData();
            if (mod.sessionData.activePipes == null)
            {
                mod.sessionData.activePipes = new List<RealisticDifficulty.SaveData.AqueductData>();
                Debug.Log("LJO_WaterPiping: Lista activePipes antigua reparada en memoria.");
            }

            bool endPointWasInWater = CheckIfInWater(endPoint);
            bool hasDetectedWater = startPointWasInWater || endPointWasInWater;

            RealisticDifficulty.SaveData.AqueductData newPipeData = new RealisticDifficulty.SaveData.AqueductData
            {
                sX = startPoint.x,
                sY = startPoint.y,
                sZ = startPoint.z,
                eX = endPoint.x,
                eY = endPoint.y,
                eZ = endPoint.z,
                isHidden = false,
                hasWaterSource = hasDetectedWater,
                waterStateKnown = hasDetectedWater
            };

            if (!startPointWasInWater && endPointWasInWater)
            {
                SwapAqueductEnds(newPipeData);
                Debug.Log("LJO_WaterPiping: [AGUA] Fuente detectada en el segundo punto; extremos invertidos automáticamente.");
            }

            Debug.Log($"LJO_WaterPiping: [AGUA] Detectada={newPipeData.hasWaterSource} " +
                $"Inicio={startPointWasInWater} Final={endPointWasInWater}");

            // Construir Visual y Lógica
            BuildPipeObject(newPipeData);

            foreach (Item item in itemsToConsume)
            {
                backpack.RemoveItem(item);
                Destroy(item.gameObject);
            }

            mod.sessionData.activePipes.Add(newPipeData);
            mod.OnSave();

            CancelBuilding();
            Debug.Log($"LJO_WaterPiping: [CONSTRUIDA] Cañería creada. Consumidos={cost}.");
        }
        catch (Exception e)
        {
            Debug.LogError("LJO_WaterPiping: [ERROR CONFIRMACIÓN] " + e);
        }
    }

    // =====================================================
    // CONSTRUCCIÓN DEL OBJETO Y VERIFICACIÓN DE AGUA
    // =====================================================
    private void BuildPipeObject(RealisticDifficulty.SaveData.AqueductData data)
    {
        ActivePipeWrapper wrapper = new ActivePipeWrapper();
        wrapper.data = data;

        Vector3 start = new Vector3(data.sX, data.sY, data.sZ);
        Vector3 end = new Vector3(data.eX, data.eY, data.eZ);

        // 1. Usar el estado persistido o detectar ambos extremos en saves antiguos.
        if (data.waterStateKnown)
        {
            wrapper.isPumpingWater = data.hasWaterSource;
        }
        else
        {
            bool startHasWater = CheckIfInWater(start);
            bool endHasWater = CheckIfInWater(end);

            if (!startHasWater && endHasWater)
            {
                SwapAqueductEnds(data);
                Vector3 oldStart = start;
                start = end;
                end = oldStart;
                startHasWater = true;
                endHasWater = false;
                Debug.Log("LJO_WaterPiping: [AGUA] Save antiguo normalizado; fuente estaba en el segundo extremo.");
            }

            wrapper.isPumpingWater = startHasWater || endHasWater;
            if (wrapper.isPumpingWater)
            {
                data.hasWaterSource = true;
                data.waterStateKnown = true;
            }

            Debug.Log($"LJO_WaterPiping: [AGUA RECARGA] Detectada={wrapper.isPumpingWater} " +
                $"Inicio={startHasWater} Final={endHasWater}");
        }

        // 2. Crear visual procedural de bambú
        wrapper.pipeObj = new GameObject("LJO_PermanentPipe");
        Vector3 visualStart = start + Vector3.up * 0.2f;
        Vector3 visualEnd = end + Vector3.up * 0.4f;

        try
        {
            BuildProceduralBamboo(wrapper, visualStart, visualEnd);
            Debug.Log("LJO_WaterPiping: Visual procedural de bambú creado.");
        }
        catch (Exception e)
        {
            Debug.LogError("LJO_WaterPiping: [VISUAL] Falló el bambú procedural; usando línea de respaldo. " + e.Message);
            CreateFallbackLine(wrapper, visualStart, visualEnd);
        }

        // Ocultar si está camuflada
        wrapper.pipeObj.SetActive(!data.isHidden);

        // 3. Crear Partículas en Punto B (Solo si bombea agua)
        if (wrapper.isPumpingWater)
        {
            wrapper.particlesObj = CreateWaterParticles(end + Vector3.up * 0.4f);
            wrapper.pSystem = wrapper.particlesObj.GetComponent<ParticleSystem>();
        }

        activePipesList.Add(wrapper);
    }

    private bool CheckIfInWater(Vector3 pos)
    {
        // Revisar una esfera un poco más amplia: en orillas rasas el punto de
        // los pies puede quedar justo fuera del collider visual del río.
        Collider[] hits = Physics.OverlapSphere(pos, 2.0f);

        foreach (var hit in hits)
        {
            Transform current = hit.transform;
            for (int depth = 0; current != null && depth < 5; depth++)
            {
                string objectName = current.gameObject.name.ToLowerInvariant();
                if (current.gameObject.layer == 4 || objectName.Contains("water") ||
                    objectName.Contains("river") || objectName.Contains("stream") ||
                    objectName.Contains("lake"))
                {
                    return true;
                }

                current = current.parent;
            }
        }

        // Fallback apenas para o ponto em que o jogador realmente está. Isso
        // evita marcar tubulações distantes como molhadas durante um reload.
        if (Player.Get() != null &&
            Vector3.Distance(pos, Player.Get().transform.position) <= 2.5f &&
            Player.Get().IsInSwimWater())
        {
            return true;
        }

        return false;
    }

    private void SwapAqueductEnds(RealisticDifficulty.SaveData.AqueductData data)
    {
        float x = data.sX;
        float y = data.sY;
        float z = data.sZ;

        data.sX = data.eX;
        data.sY = data.eY;
        data.sZ = data.eZ;
        data.eX = x;
        data.eY = y;
        data.eZ = z;
    }

    // =====================================================
    // SISTEMA DE LLENADO DE RECIPIENTES (Rutina en 2do plano)
    // =====================================================
    void Start()
    {
        StartCoroutine(WaterDispenserRoutine());
    }

    private IEnumerator WaterDispenserRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(5f); // Revisa cada 5 segundos para no quemar la CPU

            foreach (var pipe in activePipesList)
            {
                if (pipe.isPumpingWater)
                {
                    Vector3 endPos = new Vector3(pipe.data.eX, pipe.data.eY, pipe.data.eZ);

                    // Buscar recipientes en un radio de 1.5 metros del punto de caída
                    Collider[] hits = Physics.OverlapSphere(endPos, 1.5f);

                    foreach (var hit in hits)
                    {
                        LiquidContainer lc = hit.GetComponent<LiquidContainer>();

                        if (lc != null)
                        {
                            // Solución al error de Fill() con 2 argumentos
                            // Si está vacío, seteamos manualmente que será agua sucia
                            if (lc.IsEmpty())
                            {
                                lc.m_LCInfo.m_LiquidType = Enums.LiquidType.DirtyWater;
                            }

                            // Si ya tiene agua sucia (o agua limpia, la cual contaminaremos), la rellenamos
                            if (lc.m_LCInfo.m_LiquidType == Enums.LiquidType.DirtyWater ||
                                lc.m_LCInfo.m_LiquidType == Enums.LiquidType.Water ||
                                lc.m_LCInfo.m_LiquidType == Enums.LiquidType.UnsafeWater)
                            {
                                // Nos aseguramos de contaminar la fuente si era agua limpia
                                lc.m_LCInfo.m_LiquidType = Enums.LiquidType.DirtyWater;

                                // Usamos el Fill nativo que solo pide el float (cantidad)
                                lc.Fill(5f);
                            }
                        }
                    }
                }
            }
        }
    }

    // =====================================================
    // SISTEMA DE CAMUFLAJE (PIPE CAMO)
    // =====================================================
    private void TryCamouflagePipe()
    {
        int leavesCost = 5;
        int currentLeaves = InventoryBackpack.Get().GetItemsCount(Enums.ItemID.Palm_Leaf);

        if (currentLeaves >= leavesCost)
        {
            Vector3 pPos = GetPlayerFeetPos();
            ActivePipeWrapper targetPipe = null;
            float closestDist = 4.0f; // Busca tuberías a máximo 4 metros

            foreach (var pipe in activePipesList)
            {
                if (!pipe.data.isHidden) // Solo tuberías visibles
                {
                    float distA = Vector3.Distance(pPos, new Vector3(pipe.data.sX, pipe.data.sY, pipe.data.sZ));
                    float distB = Vector3.Distance(pPos, new Vector3(pipe.data.eX, pipe.data.eY, pipe.data.eZ));
                    float min = Mathf.Min(distA, distB);

                    if (min < closestDist)
                    {
                        closestDist = min;
                        targetPipe = pipe;
                    }
                }
            }

            if (targetPipe != null)
            {
                // Cobrar hojas iterando la mochila (Solución al error GetItem)
                for (int i = 0; i < leavesCost; i++)
                {
                    Item leafToRemove = null;

                    foreach (Item item in InventoryBackpack.Get().m_Items)
                    {
                        if (item.m_Info.m_ID == Enums.ItemID.Palm_Leaf)
                        {
                            leafToRemove = item;
                            break;
                        }
                    }

                    if (leafToRemove != null)
                    {
                        InventoryBackpack.Get().RemoveItem(leafToRemove);
                        Destroy(leafToRemove.gameObject);
                    }
                }

                targetPipe.data.isHidden = true;
                if (targetPipe.pipeObj != null) targetPipe.pipeObj.SetActive(false);
                if (targetPipe.lr != null) targetPipe.lr.enabled = false;

                RealisticDifficulty.Instance.OnSave();

                PlayerAudioModule.Get().PlayBuildCompletedSound(); // Sonido de éxito
                Debug.Log("LJO_WaterPiping: Cañería camuflada con éxito.");
            }
            else
            {
                Debug.Log("LJO_WaterPiping: No hay cañerías cercanas para camuflar.");
            }
        }
        else
        {
            PlayerAudioModule.Get().PlayBreathingSound();
            Debug.Log($"LJO_WaterPiping: Faltan hojas de palmera. Tienes {currentLeaves}/{leavesCost}.");
        }
    }

    // =====================================================
    // VISUALES SECUNDARIOS (Partículas y Guía)
    // =====================================================
    private void BuildProceduralBamboo(ActivePipeWrapper wrapper, Vector3 start, Vector3 end)
    {
        Vector3 delta = end - start;
        float totalLength = delta.magnitude;
        if (totalLength < 0.05f) totalLength = 0.05f;

        Vector3 direction = delta.sqrMagnitude > 0.0001f ? delta.normalized : Vector3.forward;
        int segmentCount = Mathf.Max(1, Mathf.CeilToInt(totalLength / 1.25f));

        Shader shader = Shader.Find("Standard") ?? Shader.Find("Diffuse") ?? Shader.Find("Unlit/Texture");
        if (shader == null) throw new InvalidOperationException("No se encontró un shader compatible.");

        wrapper.bambooTexture = CreateBambooTexture();
        wrapper.bambooMaterial = new Material(shader);
        wrapper.bambooMaterial.name = "LJO_BambooMaterial";
        wrapper.bambooMaterial.color = Color.white;
        wrapper.bambooMaterial.mainTexture = wrapper.bambooTexture;
        ConfigureNaturalBambooMaterial(wrapper.bambooMaterial);

        wrapper.nodeMaterial = new Material(shader);
        wrapper.nodeMaterial.name = "LJO_BambooNodeMaterial";
        wrapper.nodeMaterial.color = new Color(0.78f, 0.68f, 0.46f, 1f);
        wrapper.nodeMaterial.mainTexture = wrapper.bambooTexture;
        ConfigureNaturalBambooMaterial(wrapper.nodeMaterial);

        for (int i = 0; i < segmentCount; i++)
        {
            Vector3 a = Vector3.Lerp(start, end, (float)i / segmentCount);
            Vector3 b = Vector3.Lerp(start, end, (float)(i + 1) / segmentCount);
            CreateCylinderBetween("LJO_BambooSegment_" + i, a, b, 0.03f,
                wrapper.bambooMaterial, wrapper.pipeObj.transform);
        }

        // Los nudos ligeramente más anchos hacen que el tubo se lea como bambú
        // incluso sin depender de un modelo o textura externa.
        for (int i = 0; i <= segmentCount; i++)
        {
            Vector3 center = Vector3.Lerp(start, end, (float)i / segmentCount);
            Vector3 halfNode = direction * 0.015f;
            CreateCylinderBetween("LJO_BambooNode_" + i, center - halfNode, center + halfNode,
                0.033f, wrapper.nodeMaterial, wrapper.pipeObj.transform);
        }

        BuildGroundSupports(wrapper, start, end);
    }

    private void ConfigureNaturalBambooMaterial(Material material)
    {
        if (material == null) return;

        // Standard shader defaults are glossy enough to resemble plastic.
        // Bamboo in the jungle should have only a very soft wet sheen.
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0f);
        if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", 0.08f);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.08f);
    }

    private void BuildGroundSupports(ActivePipeWrapper wrapper, Vector3 start, Vector3 end)
    {
        float totalLength = Vector3.Distance(start, end);
        int intervals = Mathf.Max(1, Mathf.CeilToInt(totalLength / 2.5f));
        Vector3 pipeDirection = (end - start).sqrMagnitude > 0.0001f
            ? (end - start).normalized
            : Vector3.forward;

        Vector3 lateral = Vector3.Cross(Vector3.up, pipeDirection).normalized;
        if (lateral.sqrMagnitude < 0.0001f) lateral = Vector3.right;

        int createdSupports = 0;
        for (int i = 0; i <= intervals; i++)
        {
            float t = (float)i / intervals;
            Vector3 pipePoint = Vector3.Lerp(start, end, t);
            Vector3 groundPoint;

            if (!TryFindGroundBelow(pipePoint, wrapper.pipeObj.transform, out groundPoint))
            {
                continue;
            }

            Vector3 supportTop = pipePoint - Vector3.up * 0.055f;
            Vector3 supportBottom = groundPoint + Vector3.up * 0.025f;
            float supportHeight = supportTop.y - supportBottom.y;

            // Evitar postes innecesarios cuando el tubo ya está casi apoyado.
            if (supportHeight < 0.12f) continue;

            CreateCylinderBetween("LJO_BambooSupport_" + i, supportBottom, supportTop,
                0.022f, wrapper.bambooMaterial, wrapper.pipeObj.transform);

            // Pequeña traviesa que funciona visualmente como cuna del conducto.
            Vector3 crossCenter = supportTop - Vector3.up * 0.005f;
            CreateCylinderBetween("LJO_BambooSupportCross_" + i,
                crossCenter - lateral * 0.09f,
                crossCenter + lateral * 0.09f,
                0.018f, wrapper.nodeMaterial, wrapper.pipeObj.transform);

            createdSupports++;
        }

        Debug.Log($"LJO_WaterPiping: Soportes de terreno creados={createdSupports}.");
    }

    private bool TryFindGroundBelow(Vector3 pipePoint, Transform pipeRoot, out Vector3 groundPoint)
    {
        groundPoint = Vector3.zero;
        Vector3 origin = pipePoint + Vector3.up * 0.5f;
        const float maxSupportHeight = 8.0f;

        // Excluir la capa 4 (agua) para que el rayo pueda alcanzar el lecho.
        int groundMask = ~(1 << 4);
        RaycastHit[] hits = Physics.RaycastAll(origin, Vector3.down,
            maxSupportHeight + 0.5f, groundMask, QueryTriggerInteraction.Ignore);

        Player player = Player.Get();
        float closestDistance = float.MaxValue;
        bool found = false;

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider == null) continue;

            Transform hitTransform = hit.collider.transform;
            if (pipeRoot != null && hitTransform.IsChildOf(pipeRoot)) continue;
            if (player != null &&
                (hitTransform == player.transform || hitTransform.IsChildOf(player.transform))) continue;
            if (hit.collider.GetComponentInParent<Item>() != null) continue;

            bool isWaterHierarchy = false;
            Transform current = hitTransform;
            for (int depth = 0; current != null && depth < 5; depth++)
            {
                string objectName = current.gameObject.name.ToLowerInvariant();
                if (current.gameObject.layer == 4 || objectName.Contains("water") ||
                    objectName.Contains("river") || objectName.Contains("stream") ||
                    objectName.Contains("lake"))
                {
                    isWaterHierarchy = true;
                    break;
                }

                current = current.parent;
            }

            if (isWaterHierarchy) continue;
            if (hit.distance >= closestDistance) continue;

            closestDistance = hit.distance;
            groundPoint = hit.point;
            found = true;
        }

        return found;
    }

    private void CreateCylinderBetween(string objectName, Vector3 a, Vector3 b, float radius,
        Material material, Transform parent)
    {
        Vector3 delta = b - a;
        float length = Mathf.Max(0.01f, delta.magnitude);

        GameObject cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cylinder.name = objectName;
        cylinder.transform.SetParent(parent, true);
        cylinder.transform.position = (a + b) * 0.5f;
        cylinder.transform.up = delta.sqrMagnitude > 0.0001f ? delta.normalized : Vector3.up;
        cylinder.transform.localScale = new Vector3(radius * 2f, length * 0.5f, radius * 2f);

        Collider collider = cylinder.GetComponent<Collider>();
        if (collider != null)
        {
            collider.enabled = false;
            Destroy(collider);
        }

        Renderer renderer = cylinder.GetComponent<Renderer>();
        if (renderer != null) renderer.sharedMaterial = material;
    }

    private Texture2D CreateBambooTexture()
    {
        const int width = 32;
        const int height = 64;
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGB24, false);
        texture.name = "LJO_ProceduralBambooTexture";
        texture.wrapMode = TextureWrapMode.Repeat;
        texture.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float grain = Mathf.PerlinNoise(x * 0.24f, y * 0.08f);
                float stripe = (Mathf.Sin(x * 1.7f) + 1f) * 0.025f;
                float variation = (grain - 0.5f) * 0.16f + stripe;

                Color baseColor = new Color(0.56f, 0.49f, 0.20f, 1f);
                texture.SetPixel(x, y, new Color(
                    Mathf.Clamp01(baseColor.r + variation),
                    Mathf.Clamp01(baseColor.g + variation * 0.8f),
                    Mathf.Clamp01(baseColor.b + variation * 0.3f),
                    1f));
            }
        }

        texture.Apply();
        return texture;
    }

    private void CreateFallbackLine(ActivePipeWrapper wrapper, Vector3 start, Vector3 end)
    {
        wrapper.lr = wrapper.pipeObj.AddComponent<LineRenderer>();
        wrapper.lr.startWidth = 0.06f;
        wrapper.lr.endWidth = 0.06f;
        wrapper.lr.positionCount = 2;
        wrapper.lr.SetPosition(0, start);
        wrapper.lr.SetPosition(1, end);

        Shader shader = Shader.Find("Standard") ?? Shader.Find("Diffuse");
        if (shader == null) throw new InvalidOperationException("No se encontró shader para la línea de respaldo.");

        wrapper.bambooMaterial = new Material(shader);
        wrapper.bambooMaterial.color = new Color(0.56f, 0.49f, 0.20f, 1f);
        wrapper.lr.material = wrapper.bambooMaterial;
    }

    private GameObject CreateWaterParticles(Vector3 pos)
    {
        GameObject go = new GameObject("LJO_WaterDrip");
        go.transform.position = pos;
        go.transform.rotation = Quaternion.Euler(90f, 0f, 0f); // Apuntando hacia abajo

        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        var rend = go.GetComponent<ParticleSystemRenderer>();

        // Material similar al pipí pero azul claro
        Shader shader = Shader.Find("Particles/Standard Unlit") ?? Shader.Find("Standard");
        Material mat = new Material(shader);
        mat.color = new Color(0.2f, 0.6f, 0.9f, 0.8f);
        rend.material = mat;
        rend.renderMode = ParticleSystemRenderMode.Billboard;

        var main = ps.main;
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.2f, 0.6f, 0.9f, 0.8f));
        main.startSize = new ParticleSystem.MinMaxCurve(0.01f, 0.02f); // Pequeñitas
        main.startSpeed = new ParticleSystem.MinMaxCurve(1.5f, 2.5f); // Caen rápido
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.6f, 1.0f);
        main.gravityModifier = 2.0f;
        main.loop = true;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = 40f; // Flujo constante

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 2f;
        shape.radius = 0.02f;

        ps.Play();

        return go;
    }

    // =====================================================
    // UTILIDADES
    // =====================================================
    private void StartBuildingMode()
    {
        isBuildingPipe = true;
        IsBuildingPipeMode = true;
        hasStartPoint = false;
        startPointWasInWater = false;
        Debug.Log("LJO_WaterPiping: [MODO CONSTRUCCIÓN] Activo. O=inicio/final, ESC=cancelar.");
    }

    private void CancelBuilding()
    {
        isBuildingPipe = false;
        IsBuildingPipeMode = false;
        hasStartPoint = false;
        startPointWasInWater = false;

        if (previewLineObj != null)
        {
            Destroy(previewLineObj);
        }

        previewLineObj = null;
        previewLR = null;
    }

    private void CreatePreviewLine()
    {
        previewLineObj = new GameObject("LJO_PipePreview");
        previewLR = previewLineObj.AddComponent<LineRenderer>();
        previewLR.startWidth = 0.08f;
        previewLR.endWidth = 0.08f;
        previewLR.positionCount = 2;

        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.2f, 0.8f, 1f, 0.5f);
        previewLR.material = mat;
    }

    public void LoadAllPipesFromSave()
    {
        foreach (var pipe in activePipesList)
        {
            if (pipe.pipeObj != null)
            {
                Destroy(pipe.pipeObj);
            }
            if (pipe.bambooMaterial != null)
            {
                Destroy(pipe.bambooMaterial);
            }
            if (pipe.nodeMaterial != null)
            {
                Destroy(pipe.nodeMaterial);
            }
            if (pipe.bambooTexture != null)
            {
                Destroy(pipe.bambooTexture);
            }
            if (pipe.particlesObj != null)
            {
                Destroy(pipe.particlesObj);
            }
        }

        activePipesList.Clear();

        if (RealisticDifficulty.Instance.sessionData.activePipes != null)
        {
            foreach (var data in RealisticDifficulty.Instance.sessionData.activePipes)
            {
                BuildPipeObject(data);
            }
        }
    }

    private void DrawBuildInstructions()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 20;
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = new Color(0.2f, 0.8f, 1f, 1f);

        string msg = hasStartPoint
            ? "Muévete. Presiona [O] para fijar FINAL | [ESC] Cancelar"
            : "LJO PIPING: Presiona [O] para fijar INICIO | [ESC] Cancelar";

        GUI.Label(new Rect(0, Screen.height - 100, Screen.width, 50), msg, style);

        if (hasStartPoint)
        {
            float dist = Vector3.Distance(startPoint, GetPlayerFeetPos());
            int cost = Mathf.CeilToInt(dist / 10f);
            int currentPipes = InventoryBackpack.Get().GetItemsCount(Enums.ItemID.Bamboo_Blowpipe);

            GUIStyle costStyle = new GUIStyle();
            costStyle.fontSize = 18;
            costStyle.fontStyle = FontStyle.Bold;
            costStyle.alignment = TextAnchor.MiddleCenter;

            if (currentPipes >= cost)
            {
                costStyle.normal.textColor = new Color(0.3f, 0.9f, 0.3f);
            }
            else
            {
                costStyle.normal.textColor = new Color(0.9f, 0.3f, 0.3f);
            }

            GUI.Label(new Rect(0, Screen.height - 70, Screen.width, 50),
                $"Distancia: {dist:F1}m | Costo: {cost} Lanzadores ({currentPipes} en mochila)", costStyle);
        }
    }

    private Vector3 GetPlayerFeetPos()
    {
        if (Player.Get() != null)
        {
            return Player.Get().transform.position;
        }
        else
        {
            return Vector3.zero;
        }
    }

    public static LJO_WaterPiping Initialize(GameObject go)
    {
        return go.AddComponent<LJO_WaterPiping>();
    }
}
