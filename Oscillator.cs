using UnityEngine;

public class Oscillator : MonoBehaviour
{
    Vector3 startingPosition;
    [SerializeField] Vector3 objectMovement;
    [SerializeField] float movementDistance = 1f;
    [SerializeField] float oscillationSpeed = 1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startingPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float pingPong = Mathf.PingPong(Time.time * oscillationSpeed, movementDistance);
        Vector3 offset = pingPong * objectMovement;
        transform.position = startingPosition + offset;
    }
}
