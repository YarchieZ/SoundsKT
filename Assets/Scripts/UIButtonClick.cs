using UnityEngine;
using UnityEngine.UI;

public class UIButtonClick : MonoBehaviour
{
    [SerializeField] private AudioSource UIAudioSource;
    private Button button;
    

    private void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(() => UIAudioSource.Play());
    }
}
