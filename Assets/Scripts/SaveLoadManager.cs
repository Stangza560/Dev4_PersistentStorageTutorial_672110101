using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SaveLoadManager : MonoBehaviour
{
    [SerializeField] TMP_InputField _inputFieldPlayerName, _inputFieldScore;
    [SerializeField] Slider _sliderMusicVolume, _sliderSFXVolume;
    [SerializeField] Button _saveButton, _loadButton;
    [SerializeField] TMP_Dropdown _dropdownSaveType;   // 0 XML, 1 JSON, 2 Binary
    [SerializeField] TMP_InputField _inputFieldFileName;

    string _saveFolder;

    void Start()
    {
        _saveFolder = Path.Combine(Application.persistentDataPath, "Saves");
        Directory.CreateDirectory(_saveFolder);   // no error if it already exists
        _saveButton.onClick.AddListener(OnSaveClick);
        _loadButton.onClick.AddListener(OnLoadClick);
    }

    // pick the storage class and the file path from the dropdown
    (IPreferencesStorage storage, string path) Resolve()
    {
        string name = Path.GetFileName(_inputFieldFileName.text);  // strip folders
        return _dropdownSaveType.value switch
        {
            0 => (new XmlStorage(),    Path.Combine(_saveFolder, name + ".xml")),
            1 => (new JsonStorage(),   Path.Combine(_saveFolder, name + ".json")),
            _ => (new BinaryStorage(), Path.Combine(_saveFolder, name + ".bin")),
        };
    }

    void OnSaveClick()
    {
        var (storage, path) = Resolve();
        int.TryParse(_inputFieldScore.text, out int score);
        var data = new GamePreferencesData
        {
            playerName = _inputFieldPlayerName.text,
            score = score,
            musicVolume = _sliderMusicVolume.value,
            sfxVolume = _sliderSFXVolume.value
        };
        storage.Save(data, path);
        Debug.Log("Saved: " + path);
    }

    void OnLoadClick()
    {
        var (storage, path) = Resolve();
        if (!File.Exists(path))
        {
            Debug.LogWarning("No save file: " + path);
            return;
        }
        GamePreferencesData data = storage.Load(path);
        _inputFieldPlayerName.text = data.playerName;
        _inputFieldScore.text = data.score.ToString();
        _sliderMusicVolume.value = data.musicVolume;
        _sliderSFXVolume.value = data.sfxVolume;
        Debug.Log("Loaded: " + path);
    }
}
