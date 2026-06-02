using UnityEngine;

public class Interact : MonoBehaviour
{
    private float rotationSpeed = 500f;
    public Camera mainCamera;
    private Vector3 offset;
    private float minDistance = 1f;
    private float maxDistance = 5f;
    private float zoomSpeed = 2f;
    private float yaw = 0f;
    private float pitch = 0f;

    private Vector3 pos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // offset = transform.position - mainCamera.transform.position;
        offset = mainCamera.transform.position - transform.position;
        mainCamera.transform.LookAt(transform.position + Vector3.up);
    }

    // Update is called once per frame
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0f)
        {
            float distance = offset.magnitude;
            distance -= scroll * zoomSpeed;
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
            offset = offset.normalized * distance;
            mainCamera.transform.position = transform.position + offset;
        }
        if (Input.GetMouseButton(0))
        {
            yaw += mouseX * rotationSpeed * Time.deltaTime;
            pitch -= mouseY * rotationSpeed * Time.deltaTime;
            pitch = Mathf.Clamp(pitch, -80f,80f);
            float distance = offset.magnitude;;
            Quaternion rotation = Quaternion.Euler(pitch,yaw,0);
            offset = rotation*new Vector3(0,0,-distance);
            Debug.Log(rotation.eulerAngles);
            mainCamera.transform.position = transform.position + offset;
            mainCamera.transform.LookAt(transform.position + Vector3.up);
        }
    }
}
