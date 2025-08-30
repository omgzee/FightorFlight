using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    public ParticleSystem Laser1;
    public ParticleSystem Laser2;
    public ParticleSystem Laser3;
    

    public Transform player;
    public float fireRate = 2f;
    private float nextFireTime;

  
    void Update()
    {
        if (player == null) return;

        transform.LookAt(player);
        if (Time.time >=nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        Debug.Log("Enemy Shooting!");
        if (Laser1 != null)
        {
            Laser1.Play();
           
        }
            if (Laser2 != null) Laser2.Play();
        if (Laser3 != null) Laser3.Play();
        
    }
    public void StopShooting()
    {
        if (Laser1 != null) Laser1.Stop();
        if (Laser2 != null) Laser2.Stop();
        if (Laser3 != null) Laser3.Stop();
    }


}
