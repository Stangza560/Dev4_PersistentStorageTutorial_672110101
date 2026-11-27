using System.IO;

public class BinaryStorage : IPreferencesStorage
{
    public void Save(GamePreferencesData data, string path)
    {
        using var w = new BinaryWriter(File.Create(path));
        w.Write(data.playerName);   // length-prefixed UTF-8 string
        w.Write(data.score);        // 4 bytes
        w.Write(data.musicVolume);  // 4 bytes
        w.Write(data.sfxVolume);    // 4 bytes
    }

    public GamePreferencesData Load(string path)
    {
        using var r = new BinaryReader(File.OpenRead(path));
        return new GamePreferencesData
        {
            // read in exactly the same order as written
            playerName = r.ReadString(),
            score = r.ReadInt32(),
            musicVolume = r.ReadSingle(),
            sfxVolume = r.ReadSingle()
        };
    }
}
