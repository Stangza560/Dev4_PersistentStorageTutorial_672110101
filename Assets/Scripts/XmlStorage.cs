using System.IO;
using System.Xml.Serialization;

public class XmlStorage : IPreferencesStorage
{
    static readonly XmlSerializer Serializer = new XmlSerializer(typeof(GamePreferencesData));

    public void Save(GamePreferencesData data, string path)
    {
        using var writer = new StreamWriter(path);
        Serializer.Serialize(writer, data);
    }

    public GamePreferencesData Load(string path)
    {
        using var reader = new StreamReader(path);
        return (GamePreferencesData)Serializer.Deserialize(reader);
    }
}
