// Propósito: Gestión de guardado y carga de datos en Roaming.
using System;
using System.IO;
using UnityEngine;

public class SaveSystem
{
    private readonly string path;

    public SaveSystem()
    {
        path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RealisticMod");
        if (!Directory.Exists(path)) Directory.CreateDirectory(path);
    }

    public static string GetCurrentModePrefix()
    {
        return MainMenuChooseMode.s_DisplayMode == MainMenuChooseMode.MainMenuChooseModeType.Multiplayer ? "MP" : "SP";
    }

    public string GetSavePath(int slot, string modePrefix)
    {
        return Path.Combine(path, modePrefix + "_save_slot" + slot + ".json");
    }

    public void Save(int slot, string modePrefix, object data)
    {
        if (slot < 0) return;
        try
        {
            File.WriteAllText(GetSavePath(slot, modePrefix), JsonUtility.ToJson(data));
        }
        catch (Exception e) { Debug.LogError("RealisticMod: [SaveSystem] Error: " + e.Message); }
    }

    public T Load<T>(int slot, string modePrefix) where T : new()
    {
        string filePath = GetSavePath(slot, modePrefix);
        if (!File.Exists(filePath)) return new T();

        try
        {
            string json = File.ReadAllText(filePath);
            if (string.IsNullOrWhiteSpace(json)) throw new InvalidDataException("JSON vazio.");
            T loaded = JsonUtility.FromJson<T>(json);
            if (loaded == null) throw new InvalidDataException("JSON não produziu dados válidos.");
            return loaded;
        }
        catch (Exception e)
        {
            PreserveCorruptFile(filePath);
            Debug.LogError("RealisticMod: [SaveSystem] Falha ao carregar " + filePath + ": " + e.Message);
            return new T();
        }
    }

    public static void PreserveCorruptFile(string filePath)
    {
        try
        {
            if (!File.Exists(filePath)) return;
            string backup = filePath + ".corrupt-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".bak";
            File.Copy(filePath, backup, false);
        }
        catch (Exception e)
        {
            Debug.LogError("RealisticMod: não foi possível preservar o arquivo inválido: " + e.Message);
        }
    }

    public void SaveRealisticFlag(int slotIndex, bool isRealistic)
    {
        string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RealisticMod", "saves");
        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

        // Identificamos si es SinglePlayer o MultiPlayer (Green Hell usa prefijos)
        string prefix = GetCurrentModePrefix() + "Slot";
        string filePath = Path.Combine(folder, $"{prefix}{slotIndex}.ini");

        string content = $"[SaveInfo]\nisRealisticDifficulty = {isRealistic.ToString().ToLower()}";
        File.WriteAllText(filePath, content);
    }

    public bool IsRealisticSave(int slotIndex)
    {
        string prefix = GetCurrentModePrefix() + "Slot";
        string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RealisticMod", "saves", $"{prefix}{slotIndex}.ini");

        if (File.Exists(filePath))
        {
            string content = File.ReadAllText(filePath);
            return content.IndexOf("isrealisticdifficulty = true", StringComparison.OrdinalIgnoreCase) >= 0;
        }
        return false;
    }
}
