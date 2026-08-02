// Luminaria de Volta - prototipo test20
// Versao de reparo: test21.
// Reutiliza solamente malhas e materiais nativos quando disponiveis.
// Nenhum script, collider ou comportamento de item e clonado.

using System;
using System.Collections.Generic;
using UnityEngine;

public class LJO_VoltaLamp : MonoBehaviour
{
    public static bool IsPlacingLampMode = false;
    private static int placementHandledFrame = -1;
    public static bool IsHandlingPlacementInput
    {
        get { return IsPlacingLampMode || placementHandledFrame == Time.frameCount; }
    }

    private const float DELETE_RADIUS = 3.0f;
    private const float LIGHT_RANGE = 13.0f;
    private const float LIGHT_INTENSITY = 1.65f;

    private class ActiveLamp
    {
        public RealisticDifficulty.SaveData.VoltaLampData data;
        public GameObject root;
        public Light lightSource;
        public Renderer glowRenderer;
        public Material glowMaterial;
    }

    private readonly List<ActiveLamp> activeLamps = new List<ActiveLamp>();
    private bool isPlacing = false;
    private string statusMessage = "";
    private float statusTimer = 0f;
    private bool metalArmorDiagnosticLogged = false;

    void OnEnable()
    {
        LJO_BuildMenu.OnBuildRequested += HandleBuildRequest;
    }

    void OnDisable()
    {
        LJO_BuildMenu.OnBuildRequested -= HandleBuildRequest;
        isPlacing = false;
        IsPlacingLampMode = false;
    }

    private void HandleBuildRequest(string buildId)
    {
        if (buildId != "pila_volta") return;
        isPlacing = true;
        IsPlacingLampMode = true;
        statusMessage = "LUMINARIA DE VOLTA: O=colocar | ESC=cancelar";
        statusTimer = 5f;
        Debug.Log("LJO_VoltaLamp: [MODO CONSTRUCAO] Ativo. Prototipo test21 sem custo.");
    }

    void Update()
    {
        if (statusTimer > 0f) statusTimer -= Time.deltaTime;

        if (isPlacing)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                isPlacing = false;
                IsPlacingLampMode = false;
                statusMessage = "Construcao cancelada.";
                statusTimer = 2f;
                return;
            }

            if (Input.GetKeyDown(KeyCode.O))
            {
                PlaceLamp();
                return;
            }
        }

        bool shouldBeOn = IsNight();
        foreach (ActiveLamp lamp in activeLamps)
        {
            if (lamp == null) continue;
            if (lamp.lightSource != null) lamp.lightSource.enabled = shouldBeOn;
            if (lamp.glowMaterial != null)
            {
                Color emission = shouldBeOn ? new Color(1.0f, 0.48f, 0.12f) * 2.2f : Color.black;
                lamp.glowMaterial.SetColor("_EmissionColor", emission);
            }
        }
    }

    void OnGUI()
    {
        if (!isPlacing && statusTimer <= 0f) return;

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 20;
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = new Color(1f, 0.72f, 0.30f);
        GUI.Label(new Rect(0, Screen.height - 120, Screen.width, 45), statusMessage, style);
    }

    private void PlaceLamp()
    {
        if (Player.Get() == null || RealisticDifficulty.Instance == null) return;

        Vector3 playerPos = Player.Get().transform.position;
        Vector3 forward = Player.Get().transform.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward;
        forward.Normalize();

        Vector3 position = playerPos + forward * 1.5f;
        position.y = MainLevel.GetTerrainY(position);
        float rotationY = Quaternion.LookRotation(forward).eulerAngles.y;

        RealisticDifficulty.SaveData.VoltaLampData data = new RealisticDifficulty.SaveData.VoltaLampData
        {
            x = position.x,
            y = position.y,
            z = position.z,
            rotationY = rotationY
        };

        BuildLamp(data);
        if (RealisticDifficulty.Instance.sessionData.activeVoltaLamps == null)
            RealisticDifficulty.Instance.sessionData.activeVoltaLamps = new List<RealisticDifficulty.SaveData.VoltaLampData>();
        RealisticDifficulty.Instance.sessionData.activeVoltaLamps.Add(data);
        RealisticDifficulty.Instance.OnSave();

        isPlacing = false;
        placementHandledFrame = Time.frameCount;
        IsPlacingLampMode = false;
        statusMessage = "Luminaria de Volta construida. I=remover";
        statusTimer = 3f;
        Debug.Log($"LJO_VoltaLamp: [CONSTRUIDA] Pos={position} RotY={rotationY:F1} Custo=0(test21).");
    }

    private void BuildLamp(RealisticDifficulty.SaveData.VoltaLampData data)
    {
        ActiveLamp lamp = new ActiveLamp();
        lamp.data = data;
        lamp.root = new GameObject("LJO_VoltaLamp");
        lamp.root.transform.position = new Vector3(data.x, data.y, data.z);
        lamp.root.transform.rotation = Quaternion.Euler(0f, data.rotationY, 0f);

        Transform root = lamp.root.transform;

        bool nativePostA = CreateNativeItemMeshPart(root, "NativePostA", Enums.ItemID.Long_Stick,
            new Vector3(-0.12f, 1.0f, 0f), Quaternion.identity, 2.0f);
        bool nativePostB = CreateNativeItemMeshPart(root, "NativePostB", Enums.ItemID.Long_Stick,
            new Vector3(0.12f, 1.0f, 0f), Quaternion.identity, 2.0f);
        if (!nativePostA)
            CreatePrimitivePart(root, "FallbackPostA", PrimitiveType.Cylinder,
                new Vector3(-0.12f, 1.0f, 0f), new Vector3(0.055f, 1.0f, 0.055f),
                new Color(0.28f, 0.16f, 0.07f));
        if (!nativePostB)
            CreatePrimitivePart(root, "FallbackPostB", PrimitiveType.Cylinder,
                new Vector3(0.12f, 1.0f, 0f), new Vector3(0.055f, 1.0f, 0.055f),
                new Color(0.28f, 0.16f, 0.07f));

        bool nativeCanA = CreateNativeItemMeshPart(root, "NativeCanA", Enums.ItemID.Can_small_open,
            new Vector3(0f, 0.82f, 0.02f), Quaternion.Euler(0f, 0f, 90f), 0.22f);
        bool nativeCanB = CreateNativeItemMeshPart(root, "NativeCanB", Enums.ItemID.Can_small_open,
            new Vector3(0f, 0.935f, 0.02f), Quaternion.Euler(0f, 0f, 90f), 0.22f);
        bool nativeCanC = CreateNativeItemMeshPart(root, "NativeCanC", Enums.ItemID.Can_small_open,
            new Vector3(0f, 1.05f, 0.02f), Quaternion.Euler(0f, 0f, 90f), 0.22f);
        bool nativeCanD = CreateNativeItemMeshPart(root, "NativeCanD", Enums.ItemID.Can_small_open,
            new Vector3(0f, 1.165f, 0.02f), Quaternion.Euler(0f, 0f, 90f), 0.22f);
        if (!nativeCanA)
            CreatePrimitivePart(root, "FallbackCanA", PrimitiveType.Cylinder,
                new Vector3(0f, 0.82f, 0.02f), new Vector3(0.075f, 0.11f, 0.075f),
                new Color(0.34f, 0.35f, 0.31f));
        if (!nativeCanB)
            CreatePrimitivePart(root, "FallbackCanB", PrimitiveType.Cylinder,
                new Vector3(0f, 0.935f, 0.02f), new Vector3(0.075f, 0.11f, 0.075f),
                new Color(0.42f, 0.32f, 0.18f));
        if (!nativeCanC)
            CreatePrimitivePart(root, "FallbackCanC", PrimitiveType.Cylinder,
                new Vector3(0f, 1.05f, 0.02f), new Vector3(0.075f, 0.11f, 0.075f),
                new Color(0.34f, 0.35f, 0.31f));
        if (!nativeCanD)
            CreatePrimitivePart(root, "FallbackCanD", PrimitiveType.Cylinder,
                new Vector3(0f, 1.165f, 0.02f), new Vector3(0.075f, 0.11f, 0.075f),
                new Color(0.42f, 0.32f, 0.18f));

        LogMetalArmorCandidates();

        bool nativeBladeA = CreateNativeItemMeshPart(root, "NativeMetalBladeA", Enums.ItemID.metal_blade,
            new Vector3(0f, 0.8775f, 0.07f), Quaternion.Euler(0f, 0f, 90f), 0.28f);
        bool nativeBladeB = CreateNativeItemMeshPart(root, "NativeMetalBladeB", Enums.ItemID.metal_blade,
            new Vector3(0f, 0.9925f, 0.07f), Quaternion.Euler(0f, 0f, 90f), 0.28f);
        bool nativeBladeC = CreateNativeItemMeshPart(root, "NativeMetalBladeC", Enums.ItemID.metal_blade,
            new Vector3(0f, 1.1075f, 0.07f), Quaternion.Euler(0f, 0f, 90f), 0.28f);

        GameObject hood = CreatePrimitivePart(root, "LampHood", PrimitiveType.Cylinder,
            new Vector3(0f, 1.68f, 0f), new Vector3(0.18f, 0.06f, 0.18f),
            new Color(0.22f, 0.23f, 0.20f));
        hood.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);

        GameObject glow = CreatePrimitivePart(root, "LampGlow", PrimitiveType.Sphere,
            new Vector3(0f, 1.56f, 0f), new Vector3(0.085f, 0.105f, 0.085f),
            new Color(1f, 0.52f, 0.16f));
        lamp.glowRenderer = glow.GetComponent<Renderer>();
        if (lamp.glowRenderer != null)
        {
            lamp.glowMaterial = lamp.glowRenderer.material;
            lamp.glowMaterial.EnableKeyword("_EMISSION");
        }

        GameObject lightObject = new GameObject("VoltaLight");
        lightObject.transform.SetParent(root, false);
        lightObject.transform.localPosition = new Vector3(0f, 1.58f, 0f);
        lamp.lightSource = lightObject.AddComponent<Light>();
        lamp.lightSource.type = LightType.Point;
        lamp.lightSource.color = new Color(1f, 0.55f, 0.25f);
        lamp.lightSource.range = LIGHT_RANGE;
        lamp.lightSource.intensity = LIGHT_INTENSITY;
        lamp.lightSource.shadows = LightShadows.Soft;
        lamp.lightSource.enabled = IsNight();

        activeLamps.Add(lamp);
        Debug.Log($"LJO_VoltaLamp: [VISUAL] PosteA={nativePostA} PosteB={nativePostB} " +
            $"Latas={nativeCanA}/{nativeCanB}/{nativeCanC}/{nativeCanD} " +
            $"MetalBlade={nativeBladeA}/{nativeBladeB}/{nativeBladeC} " +
            $"MetalArmorCast=diagnostico_pendente Rope=removida " +
            $"Lampada=test16_preservada.");
    }

    private void LogMetalArmorCandidates()
    {
        if (metalArmorDiagnosticLogged) return;
        metalArmorDiagnosticLogged = true;
        int matches = 0;

        try
        {
            Array enumValues = Enum.GetValues(typeof(Enums.ItemID));
            foreach (object enumValue in enumValues)
            {
                string enumName = enumValue.ToString();
                string enumLower = enumName.ToLowerInvariant();
                if (!enumLower.Contains("metal") || !enumLower.Contains("armor")) continue;
                Debug.Log("LJO_VoltaLamp: [METAL ARMOR ENUM] ItemID=" + enumName);
                matches++;
            }

            Item[] items = Resources.FindObjectsOfTypeAll<Item>();
            foreach (Item item in items)
            {
                if (item == null || item.m_Info == null) continue;
                string id = item.m_Info.m_ID.ToString();
                string lower = id.ToLowerInvariant();
                if (!lower.Contains("metal") || !lower.Contains("armor")) continue;

                MeshFilter[] filters = item.GetComponentsInChildren<MeshFilter>(true);
                if (filters.Length == 0)
                {
                    Debug.Log($"LJO_VoltaLamp: [METAL ARMOR CANDIDATO] ItemID={id} Objeto={item.gameObject.name} Malha=<nenhuma>.");
                    matches++;
                    continue;
                }

                foreach (MeshFilter filter in filters)
                {
                    if (filter == null || filter.sharedMesh == null) continue;
                    Debug.Log($"LJO_VoltaLamp: [METAL ARMOR CANDIDATO] ItemID={id} " +
                        $"Objeto={item.gameObject.name} Malha={filter.sharedMesh.name}.");
                    matches++;
                }
            }

            MeshFilter[] allMeshes = Resources.FindObjectsOfTypeAll<MeshFilter>();
            foreach (MeshFilter filter in allMeshes)
            {
                if (filter == null || filter.sharedMesh == null) continue;
                string combined = (filter.gameObject.name + " " + filter.sharedMesh.name).ToLowerInvariant();
                if (!combined.Contains("metal") || !combined.Contains("armor")) continue;
                Debug.Log($"LJO_VoltaLamp: [METAL ARMOR MALHA GLOBAL] Objeto={filter.gameObject.name} Malha={filter.sharedMesh.name}.");
                matches++;
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("LJO_VoltaLamp: [METAL ARMOR DIAGNOSTICO] Falha: " + e.Message);
        }

        Debug.Log("LJO_VoltaLamp: [METAL ARMOR DIAGNOSTICO] Resultados=" + matches);
    }

    private bool CreateNativeItemMeshPart(Transform parent, string objectName, Enums.ItemID itemID,
        Vector3 localPosition, Quaternion localRotation, float targetLength)
    {
        try
        {
            Item[] items = Resources.FindObjectsOfTypeAll<Item>();
            foreach (Item item in items)
            {
                if (item == null || item.m_Info == null || item.m_Info.m_ID != itemID) continue;

                MeshFilter[] filters = item.GetComponentsInChildren<MeshFilter>(true);
                MeshFilter source = null;
                MeshRenderer sourceRenderer = null;
                float largestMesh = 0f;
                int bestPriority = -1;

                foreach (MeshFilter candidate in filters)
                {
                    if (candidate == null || candidate.sharedMesh == null) continue;
                    MeshRenderer candidateRenderer = candidate.GetComponent<MeshRenderer>();
                    if (candidateRenderer == null) continue;

                    string meshName = candidate.sharedMesh.name.ToLowerInvariant();
                    string objectNameLower = candidate.gameObject.name.ToLowerInvariant();
                    if (meshName.Contains("shadow") || objectNameLower.Contains("shadow") ||
                        meshName.Contains("caster") || objectNameLower.Contains("caster") ||
                        meshName.Contains("collider") || objectNameLower.Contains("collider") ||
                        meshName.Contains("collision") || objectNameLower.Contains("collision"))
                    {
                        continue;
                    }

                    bool isLod0 = meshName.Contains("lod0") || objectNameLower.Contains("lod0");
                    bool isLowerLod = meshName.Contains("lod1") || objectNameLower.Contains("lod1") ||
                                      meshName.Contains("lod2") || objectNameLower.Contains("lod2");
                    if (isLowerLod) continue;

                    // LOD0 e a malha visível de maior qualidade. Malhas sem
                    // marcador LOD continuam válidas para itens como Can_small.
                    int priority = isLod0 ? 2 : 1;

                    Vector3 candidateSize = candidate.sharedMesh.bounds.size;
                    float candidateLargest = Mathf.Max(candidateSize.x, Mathf.Max(candidateSize.y, candidateSize.z));
                    if (priority > bestPriority || (priority == bestPriority && candidateLargest > largestMesh))
                    {
                        bestPriority = priority;
                        largestMesh = candidateLargest;
                        source = candidate;
                        sourceRenderer = candidateRenderer;
                    }
                }

                if (source == null || sourceRenderer == null) continue;


                GameObject part = new GameObject(objectName);
                part.transform.SetParent(parent, false);
                Vector3 size = source.sharedMesh.bounds.size;
                Vector3 longestAxis = Vector3.up;
                float longest = size.y;
                if (size.x > longest) { longest = size.x; longestAxis = Vector3.right; }
                if (size.z > longest) { longest = size.z; longestAxis = Vector3.forward; }
                if (longest < 0.0001f) { Destroy(part); continue; }

                Quaternion finalRotation = localRotation * Quaternion.FromToRotation(longestAxis, Vector3.up);
                float uniformScale = targetLength / longest;
                part.transform.localRotation = finalRotation;
                part.transform.localScale = Vector3.one * uniformScale;

                // A origem interna dos meshes nativos raramente coincide com
                // o centro visual. Compensar bounds.center mantém cada peça
                // exatamente na posição projetada da luminária.
                Vector3 centerOffset = finalRotation * (source.sharedMesh.bounds.center * uniformScale);
                part.transform.localPosition = localPosition - centerOffset;

                MeshFilter targetFilter = part.AddComponent<MeshFilter>();
                targetFilter.sharedMesh = source.sharedMesh;
                MeshRenderer targetRenderer = part.AddComponent<MeshRenderer>();
                targetRenderer.sharedMaterials = sourceRenderer.sharedMaterials;
                Debug.Log($"LJO_VoltaLamp: [MALHA EXATA] ItemID={itemID} Objeto={item.gameObject.name} " +
                    $"Malha={source.sharedMesh.name} Centro={source.sharedMesh.bounds.center} Escala={uniformScale:F3}.");
                return true;
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning($"LJO_VoltaLamp: Falha ao buscar ItemID={itemID}: " + e.Message);
        }
        Debug.LogWarning($"LJO_VoltaLamp: ItemID={itemID} sem malha carregada; usando fallback.");
        return false;
    }

    private GameObject CreatePrimitivePart(Transform parent, string objectName, PrimitiveType type,
        Vector3 localPosition, Vector3 localScale, Color color)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = objectName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Destroy(collider);

        Renderer renderer = part.GetComponent<Renderer>();
        if (renderer != null)
        {
            Shader shader = Shader.Find("Standard");
            if (shader != null)
            {
                Material material = new Material(shader);
                material.color = color;
                material.SetFloat("_Glossiness", 0.12f);
                renderer.material = material;
            }
        }
        return part;
    }

    public bool TryDestroyNearbyLamp()
    {
        if (Player.Get() == null || RealisticDifficulty.Instance == null) return false;
        Vector3 playerPos = Player.Get().transform.position;
        ActiveLamp target = null;
        float closest = DELETE_RADIUS;

        foreach (ActiveLamp lamp in activeLamps)
        {
            if (lamp == null || lamp.root == null) continue;
            float distance = Vector3.Distance(playerPos, lamp.root.transform.position);
            if (distance < closest)
            {
                closest = distance;
                target = lamp;
            }
        }

        if (target == null) return false;
        DestroyLampVisual(target);
        activeLamps.Remove(target);
        if (RealisticDifficulty.Instance.sessionData.activeVoltaLamps != null)
            RealisticDifficulty.Instance.sessionData.activeVoltaLamps.Remove(target.data);
        RealisticDifficulty.Instance.OnSave();
        Debug.Log($"LJO_VoltaLamp: [DESTRUIDA] Luminaria removida com I. Distancia={closest:F2}m.");
        return true;
    }

    private void DestroyLampVisual(ActiveLamp lamp)
    {
        if (lamp == null) return;
        if (lamp.glowMaterial != null) Destroy(lamp.glowMaterial);
        if (lamp.root != null) Destroy(lamp.root);
    }

    public void LoadAllLampsFromSave()
    {
        foreach (ActiveLamp lamp in activeLamps) DestroyLampVisual(lamp);
        activeLamps.Clear();

        if (RealisticDifficulty.Instance == null || RealisticDifficulty.Instance.sessionData == null) return;
        if (RealisticDifficulty.Instance.sessionData.activeVoltaLamps == null)
            RealisticDifficulty.Instance.sessionData.activeVoltaLamps = new List<RealisticDifficulty.SaveData.VoltaLampData>();

        foreach (RealisticDifficulty.SaveData.VoltaLampData data in RealisticDifficulty.Instance.sessionData.activeVoltaLamps)
        {
            if (data != null) BuildLamp(data);
        }
        Debug.Log("LJO_VoltaLamp: [RECARGA] Luminarias=" + activeLamps.Count);
    }

    private bool IsNight()
    {
        if (MainLevel.Instance != null && MainLevel.Instance.m_TODSky != null)
        {
            float hour = MainLevel.Instance.m_TODSky.Cycle.Hour;
            return hour >= 18f || hour < 6f;
        }
        return true;
    }

    public static LJO_VoltaLamp Initialize(GameObject go)
    {
        return go.AddComponent<LJO_VoltaLamp>();
    }
}
