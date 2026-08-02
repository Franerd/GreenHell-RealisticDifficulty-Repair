// Propósito: Gestión de guardado y carga de datos en Roaming.
using System;
using System.IO;
using UnityEngine;

public class SaveSystem
{
    private string path;

    public SaveSystem()
    {
        path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RealisticMod");
        if (!Directory.Exists(path)) Directory.CreateDirectory(path);
    }

    public void Save(int slot, object data)
    {
        if (slot < 0) return;
        try
        {
            File.WriteAllText(Path.Combine(path, "save_slot" + slot + ".json"), JsonUtility.ToJson(data));
        }
        catch (Exception e) { Debug.LogError("RealisticMod: [SaveSystem] Error: " + e.Message); }
    }

    public T Load<T>(int slot) where T : new()
    {
        string f = Path.Combine(path, "save_slot" + slot + ".json");
        return File.Exists(f) ? JsonUtility.FromJson<T>(File.ReadAllText(f)) : new T();
    }

    public void SaveRealisticFlag(int slotIndex, bool isRealistic)
    {
        string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RealisticMod", "saves");
        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

        // Identificamos si es SinglePlayer o MultiPlayer (Green Hell usa prefijos)
        string prefix = MainMenuChooseMode.s_DisplayMode == MainMenuChooseMode.MainMenuChooseModeType.Multiplayer ? "MPSlot" : "SPSlot";
        string filePath = Path.Combine(folder, $"{prefix}{slotIndex}.ini");

        string content = $"[SaveInfo]\nisRealisticDifficulty = {isRealistic.ToString().ToLower()}";
        File.WriteAllText(filePath, content);
    }

    public bool IsRealisticSave(int slotIndex)
    {
        string prefix = MainMenuChooseMode.s_DisplayMode == MainMenuChooseMode.MainMenuChooseModeType.Multiplayer ? "MPSlot" : "SPSlot";
        string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RealisticMod", "saves", $"{prefix}{slotIndex}.ini");

        if (File.Exists(filePath))
        {
            string content = File.ReadAllText(filePath);
            return content.Contains("isrealisticdifficulty = true");
        }
        return false;
    }
}