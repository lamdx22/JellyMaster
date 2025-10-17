using System.Collections.Generic;
using UnityEngine;

public class RotateByAccelerometer : MonoBehaviour
{
    [SerializeField] List<Transform> _objs;
    public float rotationSpeed = 100f;

    void Update()
    {
        Vector3 acceleration = Input.acceleration;

        float zRotation = -acceleration.x * rotationSpeed;

        _objs.ForEach(obj =>
        {
            obj.rotation = Quaternion.Euler(0f, 0f, zRotation);
        });
    }
}
