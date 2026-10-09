using UnityEngine;
using System.Collections;

public class CameraScript : MonoBehaviour
{
    public Transform target;
    public float lockedYrotation = 0f;

    void Update()
    {
        transform.position = new Vector3(target.position.x-0, 35, target.position.z-6);
        transform.rotation = Quaternion.Euler(lockedYrotation, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z);
    }
}