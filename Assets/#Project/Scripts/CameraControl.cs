using UnityEngine;

public class CameraControl : MonoBehaviour
{
    [SerializeField] private Transform cube;
    [SerializeField] private float ZAxis = -6f;

    void Update()
    {
        Vector3 newPosition = transform.position;
        newPosition.z = cube.position.z + ZAxis;
        transform.position = newPosition;
    }
}
