using UnityEngine;
using UnityEngine.SceneManagement;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] ParticleSystem crashVFX;
    [SerializeField] float loadDelay = 1f;
    [SerializeField] AudioClip crashSFX;
    [SerializeField] AudioSource hitSFX;  
    [SerializeField] int maxHealth = 20;
    int currentHealth;
    AudioSource audioSource;
    public HealthBar healthBar;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        currentHealth = maxHealth;
        healthBar.SetMaxHealth(maxHealth);
    }

    private void OnCollisionEnter(Collision collision)
    {
        currentHealth = 0;
        healthBar.SetHealth(currentHealth);
        StartCrashSequence();
    }

    private void OnParticleCollision(GameObject other)
    {
        if (other.CompareTag("EnemyLaser"))
        {
            Debug.Log("Hit by Enemy Laser!");
            TakeDamage();
        }
    }

    private void TakeDamage()
    {
        currentHealth--;
        healthBar.SetHealth(currentHealth);

        
        if (hitSFX != null)
        {
            hitSFX.Play();
        }

        if (currentHealth <= 0)
        {
            StartCrashSequence();
        }
    }


    private void StartCrashSequence()
    {
        crashVFX.Play();

        if (audioSource != null && crashSFX != null)
        {
            audioSource.PlayOneShot(crashSFX);
        }

        GetComponent<PlayerMovement>().enabled = false;
        Invoke("ReloadLevel", loadDelay);
    }

    private void ReloadLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }
}
