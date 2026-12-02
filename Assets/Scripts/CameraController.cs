using UnityEngine;

public class CameraController : MonoBehaviour
{
    // Sets rotation speed
    private float rotationSpeed = 500.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // If middle mouse button is pressed, call CameraOrbit
        if(Input.GetKey(KeyCode.Mouse2))
        {
            CameraOrbit();
        }
    }

    private void CameraOrbit()
    {
        // If Mouse Y or Mouse X do not equal zero, move camera
        if(Input.GetAxis("Mouse Y")!= 0 || Input.GetAxis("Mouse X") != 0)
        {
            // Moves camera up and down
            float verticalInput = Input.GetAxis("Mouse Y") * rotationSpeed * Time.deltaTime;

            // Moves camera left and right
            float horizontalInput = Input.GetAxis("Mouse X") * rotationSpeed * Time.deltaTime;

            // Applies rotation for verticalInput
            transform.Rotate(Vector3.right, verticalInput);

            // Applies rotation for horizontalInput
            transform.Rotate(Vector3.up, horizontalInput, Space.World);
        }
    }
}
