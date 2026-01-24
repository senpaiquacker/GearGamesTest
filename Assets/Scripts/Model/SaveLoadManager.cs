using System.IO;
using UnityEngine;


public class SaveLoadManager : IPlayerDataProvider
{
    public SaveLoadManager() { }

    public bool Save(PlayerDTO data) => Save(data, Path.Combine(Application.persistentDataPath, "save.json"));

    public bool Save(PlayerDTO data, string path)
    {
        try
        {
            System.IO.File.WriteAllText(path, JsonUtility.ToJson(data));
        }
        catch
        {
            return false;
        }
        return true;
    }

    public PlayerDTO Load()
        => Load(new FileInfo(
            Path.Combine(Application.persistentDataPath, "save.json")));

    public PlayerDTO Load(string json)
    {
        var obj = JsonUtility.FromJson<PlayerDTO>(json);
        return obj;
    }

    public PlayerDTO Load(FileInfo file)
    {
        if (File.Exists(file.FullName))
            return Load(System.IO.File.ReadAllText(file.FullName));
        else return null;
    }

    
}
