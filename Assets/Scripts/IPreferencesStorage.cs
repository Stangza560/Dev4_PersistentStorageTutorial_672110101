public interface IPreferencesStorage
{
    void Save(GamePreferencesData data, string path);
    GamePreferencesData Load(string path);
}
