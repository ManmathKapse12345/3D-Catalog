using UnityEngine;

public class Interact : MonoBehaviour
{
    private float rotationSpeed = 200f;
    public Camera mainCamera;
    private Vector3 offset;
    private float minDistance = 1f;
    private float maxDistance = 5f;
    private float zoomSpeed = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // offset = transform.position - mainCamera.transform.position;
        offset = mainCamera.transform.position - transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if(scroll != 0f)
        {
            float distance = offset.magnitude;
            distance -= scroll * zoomSpeed;
            distance = Mathf.Clamp(distance,minDistance,maxDistance);
            offset = offset.normalized * distance;
            mainCamera.transform.position = transform.position + offset;
        }
        if (Input.GetMouseButton(0))
        {
            transform.Rotate(Vector3.up,-mouseX*rotationSpeed*Time.deltaTime);
            Quaternion rotation = Quaternion.AngleAxis(-mouseY * rotationSpeed * Time.deltaTime, Vector3.right);
            Debug.Log(rotation);
            offset = rotation * offset;
            mainCamera.transform.position = transform.position + offset;
            mainCamera.transform.LookAt(transform.position);
        }
    }
}
