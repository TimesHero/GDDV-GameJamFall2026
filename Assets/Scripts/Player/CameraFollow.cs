using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] Camera cam;
    /* if we want it to follow the y somewhat
    [Header("Camera Bounds")]
    [SerializeField] float minY;
    [SerializeField] float maxY;
    */
    private void LateUpdate()
    {
        float y = 0;
        /* if we want it to follow the y somewhat
        float y = transform.position.y;
        if (y < minY)
        {
            y = minY;
        }
        else if (y > maxY)
        {
            y = maxY;
        }
        */
        Vector3 vec3 = new Vector3(transform.position.x, y, -10f);
        cam.transform.position = vec3;
    }
}
