// Propósito: Rastrear estrés geográfico y parchar el spawn de fauna pacífica.
using System.Collections.Generic;
using UnityEngine;
using HarmonyLib;
using AIs;

public class DecaySpawn
{
    public Dictionary<string, float> CellStress = new Dictionary<string, float>();

    public void UpdateStress(Vector3 pos)
    {
        int lat, lon; Player.Get().GetGPSCoordinates(pos, out lat, out lon);
        string key = lat + "W_" + lon + "S";
        if (!CellStress.ContainsKey(key)) CellStress[key] = 0f;
        CellStress[key] += Time.deltaTime;
    }

    public float Get(Vector3 pos)
    {
        int lat, lon; Player.Get().GetGPSCoordinates(pos, out lat, out lon);
        string key = lat + "W_" + lon + "S";
        return CellStress.ContainsKey(key) ? CellStress[key] : 0f;
    }
}

// Parche de Harmony para interceptar spawns de animales
[HarmonyPatch(typeof(AISpawner), "CanSpawn")]
class Patch_AISpawner_CanSpawn
{
    static void Postfix(AISpawner __instance, ref bool __result)
    {
        if (__result && RealisticDifficulty.Instance != null)
        {
            // Bloqueo si el estrés supera los 15 minutos (900s)
            if (RealisticDifficulty.Instance.decayFeature.Get(__instance.transform.position) > 900f)
            {
                __result = false;
            }
        }
    }
}