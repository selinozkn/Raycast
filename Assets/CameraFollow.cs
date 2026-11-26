using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 5f, -7f);

    private void LateUpdate()
    {
        if (target == null) return;

        transform.position = target.position + offset;
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
