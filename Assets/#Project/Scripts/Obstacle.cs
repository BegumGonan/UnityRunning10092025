using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [SerializeField] private GameObject obstacle;
    [SerializeField] private GameObject fallPlane;
    private Vector3 startPotision;


    void Start()
    {
        startPotision = transform.position;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject == obstacle || collision.gameObject == fallPlane)
        {
            transform.position = startPotision;
        }
    }
}
