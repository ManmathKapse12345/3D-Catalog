using UnityEngine;

public class Interact : MonoBehaviour
{
    private float rotationSpeed = 200f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");
        if (Input.GetMouseButton(0))
        {
            transform.Rotate(Vector3.up,-mouseX*rotationSpeed*Time.deltaTime);
        }
    }
}
