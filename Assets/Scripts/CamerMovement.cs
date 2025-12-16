using UnityEngine;

public class CamerMovement : MonoBehaviour
{
    
    //REFERENCE TO PLAYER CAPSULE//

    public Transform Player;



    //MOUSE SENSITIVITY//


    public float mouseSensitivity;



    //VERTICAL MOUSE ROTATION//


    public float XRotation;


    public bool canRotate = true;
   
   
   
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //LOCK THE CURSOR//
        //Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {




        if (canRotate)
        {


            //CAMERA MOVEMENT//



            //GET MOUSE INPUT//


            float MouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;

            float MouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;





            //VERTICAL CAMERA MOVEMENT//


            XRotation -= MouseY;

            XRotation = Mathf.Clamp(XRotation, -90f, 90f);

            transform.localRotation = Quaternion.Euler(XRotation, 0f, 0f);





            //ROTATE THE PLAYER BODY//


            Player.Rotate(Vector3.up * MouseX);



        }

    






    }
}
