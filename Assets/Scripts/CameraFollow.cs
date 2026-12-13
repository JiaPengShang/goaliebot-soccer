using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;        
    public Vector3 offset = new Vector3(0, 2.5f, -4f); 
    public float followSpeed = 8f;  
    public float rotationSpeed = 8f;

    void LateUpdate()
    {
        if (target == null) return;

      
        Vector3 desiredPosition = target.position + target.rotation * offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);


        Vector3 lookTarget = target.position + target.forward * 3f; 
        Quaternion desiredRotation = Quaternion.LookRotation(lookTarget - transform.position, Vector3.up);

        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationSpeed * Time.deltaTime);
    }
}
