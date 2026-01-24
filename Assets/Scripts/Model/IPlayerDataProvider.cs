using System.IO;

public interface IPlayerDataProvider
{
    bool Save(PlayerDTO data);
    bool Save(PlayerDTO data, string path);
    PlayerDTO Load();
    PlayerDTO Load(string json);
    PlayerDTO Load(FileInfo file);



}
