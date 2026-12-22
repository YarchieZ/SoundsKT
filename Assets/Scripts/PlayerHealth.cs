using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private Image firstHeart;
    [SerializeField] private Image secondHeart;
    [SerializeField] private Image thirdHeart;
    public void DamagePlayer()
    {
        if (thirdHeart.isActiveAndEnabled)
        {
            thirdHeart.gameObject.SetActive(false);
        }
        else if (secondHeart.isActiveAndEnabled)
        {
            secondHeart.gameObject.SetActive(false);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
    
}
