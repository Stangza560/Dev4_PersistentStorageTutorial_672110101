using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerPrefsManager : MonoBehaviour
{
    [SerializeField] TMP_InputField _inputFieldPlayerName, _inputFieldScore;
    [SerializeField] Slider _sliderMusicVolume, _sliderSFXVolume;
    [SerializeField] Button _saveButton, _loadButton, _clearButton;

    void Start()
    {
        _saveButton.onClick.AddListener(OnSaveClick);
        _loadButton.onClick.AddListener(OnLoadClick);
        _clearButton.onClick.AddListener(OnClearClick);
    }

    void OnSaveClick()
    {
        PlayerPrefs.SetString("PlayerName", _inputFieldPlayerName.text);
        int.TryParse(_inputFieldScore.text, out int score);  // empty text -> 0
        PlayerPrefs.SetInt("Score", score);
        PlayerPrefs.SetFloat("MusicVolume", _sliderMusicVolume.value);
        PlayerPrefs.SetFloat("SFXVolume", _sliderSFXVolume.value);
        PlayerPrefs.Save();
        Debug.Log("PlayerPrefs saved");
    }

    void OnLoadClick()
    {
        if (PlayerPrefs.HasKey("PlayerName"))
            _inputFieldPlayerName.text = PlayerPrefs.GetString("PlayerName");
        if (PlayerPrefs.HasKey("Score"))
            _inputFieldScore.text = PlayerPrefs.GetInt("Score").ToString();
        if (PlayerPrefs.HasKey("MusicVolume"))
            _sliderMusicVolume.value = PlayerPrefs.GetFloat("MusicVolume");
        if (PlayerPrefs.HasKey("SFXVolume"))
            _sliderSFXVolume.value = PlayerPrefs.GetFloat("SFXVolume");
    }

    void OnClearClick()
    {
        // removes ALL keys of this game; use DeleteKey for one key
        PlayerPrefs.DeleteAll();
        Debug.Log("PlayerPrefs cleared");
    }
}