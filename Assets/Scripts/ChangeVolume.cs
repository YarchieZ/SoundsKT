using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class ChangeVolume : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider _slider;
    
    public float SavedVolume {get; private set;}

    private void Start()
    {
        _slider.onValueChanged.AddListener(Change);
        SavedVolume = PlayerPrefs.GetFloat("Volume", 1f);
        _slider.value = SavedVolume;
        pausePanel.SetActive(false);
        
    }
    private void Change(float value)
    {
        audioMixer.SetFloat("Volume", Mathf.Log10(_slider.value) * 20);
        PlayerPrefs.SetFloat("Volume", value);
        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        _slider.onValueChanged.RemoveListener(Change);
    }
}
