using System.IO;
using UnityEngine;

public class JsonStorage : IPreferencesStorage
{
    public void Save(GamePreferencesData data, string path)
    {
        string json = JsonUtility.ToJson(data, true);   // true = pretty print
        File.WriteAllText(path, json);
    }

    public GamePreferencesData Load(string path)
    {
        string json = File.ReadAllText(path);
        return JsonUtility.FromJson<GamePreferencesData>(json);
    }
}
