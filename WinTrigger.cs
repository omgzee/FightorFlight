using UnityEngine;

public class WinTrigger : MonoBehaviour
{
    [SerializeField] GameObject winPanel;
    [SerializeField] AudioClip victorySFX;
    AudioSource audioSource;


    private void Start()
    {
        if (winPanel != null)
        {
            winPanel.SetActive(false);
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void OnDestroy()
    {
        if (winPanel != null)
        {
            winPanel.SetActive(true);
            if (audioSource != null)
            {
                audioSource.enabled = true;
                audioSource.PlayOneShot(victorySFX);
            }
            

        }
    }
}
