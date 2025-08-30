using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    [SerializeField] GameObject BigExplosion;
    [SerializeField] int hitPoints = 2;
    [SerializeField] int scorePerHit = 15;
    ScoreBoard scoreboard;
    private bool isDead = false;
    public AudioSource explosionSFX;
    private void Start()
    {
        scoreboard = FindObjectOfType<ScoreBoard>();
        
    }

    private void OnParticleCollision(GameObject other)
    {
        if (isDead) return; 
        if (other.CompareTag("PlayerLaser"))
        {
            ProcessHit();
            if (hitPoints <= 0)
            {
                ProcessKill();
            }
        }

    }

    private void ProcessHit()
    {
        hitPoints--;
        scoreboard.IncreaseScore(scorePerHit);
    }

    private void ProcessKill()
    {
        if (isDead) return;
        isDead = true;

        GameObject vfx = Instantiate(BigExplosion, transform.position, Quaternion.identity);
        explosionSFX.Play();
        EnemyShooting enemyShooting = GetComponent<EnemyShooting>();
        if (enemyShooting != null)
        {
            enemyShooting.StopShooting();
            enemyShooting.enabled = false;
        }

        ParticleSystem ps = vfx.GetComponent<ParticleSystem>();
        if (ps != null)
        {
            ps.Play();
        }
        Destroy(vfx, 2f);
        Destroy(gameObject);
    }
}
