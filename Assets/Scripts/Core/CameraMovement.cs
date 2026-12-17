using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField]private Vector3 offset; // camera offset
    [SerializeField]private float damping;

    public Transform target; // what the camera is following

    private Vector3 vel = Vector3.zero;

    private void FixedUpdate()
    {
        Vector3 targetPosistion = target.position + offset;
        targetPosistion.z = transform.position.z;

        transform.position = Vector3.SmoothDamp(transform.position, targetPosistion, ref vel, damping);
    }
}
