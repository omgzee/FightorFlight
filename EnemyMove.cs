
using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    [Header("General Setup Settings")]
    [Tooltip("how fast the ship moves up and down based upon player input")]
    [SerializeField] private float controlSpeed = 10f;
    [SerializeField] private float clampYRange = 5f;
    [SerializeField] private float clampXRange = 5f;
    [Header("---------------------------------------------------")]
    [Header("SCREEN POSITION TUNING")]

    [SerializeField] private float positionPitchFactor = 2f; // Adjust pitch based on position
    [SerializeField] private float controlPitchFactor = 5f; // Adjust pitch based on input
    [Header("---------------------------------------------------")]
    [Header("PLAYER INPUT TUNING")]
    [SerializeField] private float positionYawFactor = 2f; // Adjust yaw based on position
    [SerializeField] private float controlRollFactor = 5f; // Adjust roll based on input

    float xValue, yValue;
    [Header("---------------------------------------------------")]
    [Header("LASER GUN ARRAY")]
    public GameObject[] lasers;
    [SerializeField] AudioClip bulletSound;
    AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }


    void Update()
    {
        ProcessTranslation();
        ProcessRotation();
        ProcessFiring();
    }

    void ProcessTranslation()
    {
        xValue = Input.GetAxis("Horizontal");
        yValue = Input.GetAxis("Vertical");

        float xOffset = xValue * Time.deltaTime * controlSpeed;
        float rawXPos = transform.localPosition.x + xOffset;
        float clampedXPos = Mathf.Clamp(rawXPos, -clampXRange, clampXRange);

        float yOffset = yValue * Time.deltaTime * controlSpeed;
        float rawYPos = transform.localPosition.y + yOffset;
        float clampedYPos = Mathf.Clamp(rawYPos, -clampYRange, clampYRange);

        transform.localPosition = new Vector3(clampedXPos, clampedYPos, transform.localPosition.z);
    }

    void ProcessRotation()
    {
        float pitch = (transform.localPosition.y * positionPitchFactor) + (yValue * controlPitchFactor);
        float yaw = transform.localPosition.x * positionYawFactor;
        float roll = xValue * -controlRollFactor; // Negative to match expected flight controls

        transform.localRotation = Quaternion.Euler(pitch, yaw, roll);
    }

    void ProcessFiring()
    {
        if (Input.GetButton("Fire1"))
        {
            SetLasersActive(true);
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }
        else
        {

            SetLasersActive(false);
            audioSource.Stop();
        }
    }

    void SetLasersActive(bool isActive)
    {
        foreach (GameObject laser in lasers)
        {
            var emissionModule = laser.GetComponent<ParticleSystem>().emission;
            emissionModule.enabled = isActive;
        }
    }

}

