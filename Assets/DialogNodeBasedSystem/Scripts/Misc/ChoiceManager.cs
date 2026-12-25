using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

public static class ChoiceManager
{
    private static Dictionary<string, int> choice = new();
    private const string ChoicesDirectory = "Choices";
    private const string ChoicesFile = "SavedChoices.json";

    public static string GetSaveFilePath()
    {
        var dir = Path.Combine(Application.persistentDataPath, ChoicesDirectory);
        return Path.Combine(dir, ChoicesFile);
    }

    public static void Save()
    {
        try
        {
            var path = GetSaveFilePath();
            var dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            var json = JsonConvert.SerializeObject(choice, Formatting.Indented);
            File.WriteAllText(path, json);
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to save choices: {e.Message}");
        }
    }

    public static Dictionary<string, int> Load()
    {
        try
        {
            var path = GetSaveFilePath();
            if (!File.Exists(path))
            {
                return choice;
            }

            var json = File.ReadAllText(path);
            var loaded = JsonConvert.DeserializeObject<Dictionary<string, int>>(json);
            choice = loaded ?? new Dictionary<string, int>();
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to load choices: {e.Message}");
            choice = new Dictionary<string, int>();
        }

        return choice;
    }

    public static void SetChoiceValue(string nameOfChoice, int choiceValue)
    {
        choice ??= new Dictionary<string, int>();

        if (!choice.TryAdd(nameOfChoice, choiceValue))
        {
            choice[nameOfChoice] = choiceValue;
        }
    }

    public static void RemoveValue(string nameOfChoice)
    {
        if (choice.ContainsKey(nameOfChoice))
        {
            choice.Remove(nameOfChoice);
        }
    }

    public static void ClearAllValues()
    {
        choice.Clear();
    }

    public static int GetChoiceValue(string nameOfChoice)
    {
        return choice.GetValueOrDefault(nameOfChoice);
    }

    public static string GetChoiceDictionary()
    {
        var result = new System.Text.StringBuilder();

        foreach (var kvp in choice)
        {
            result.AppendLine($"{kvp.Key}: {kvp.Value}");
        }

        return result.ToString();
    }

    public static void SetChoiceDictionary(object load)
    {
        if (load == null)
        {
            choice = new Dictionary<string, int>();
            return;
        }

        if (load is Dictionary<string, int> loadedDictionary)
        {
            choice = loadedDictionary;
        }
        else
        {
            try
            {
                string jsonData = JsonConvert.SerializeObject(load);
                choice = JsonConvert.DeserializeObject<Dictionary<string, int>>(jsonData) ?? new Dictionary<string, int>();
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to convert object to Dictionary. Exception: {e.Message}");
                choice = new Dictionary<string, int>();
            }
        }
    }
}
