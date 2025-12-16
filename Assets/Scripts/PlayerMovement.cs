using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    //GOALS FOR PLAYERMOVEMENT:

    //1) GET INPUT 

    //2) TURN INPUT INTO DIRECTION

    //3) TURN DIRECTION INTO VELOCITY (UNITS)

    //4) MAKE REFERENCE TO CHARACTER CONTROLLER


    //REFERENCE TO CHARACTER CONTROLLER//

    public CharacterController CC;

    public ChooseObjtoHide COTH;

    public CamerMovement CM;


    //REFERENCE TO SPEED VARIABLE//

    public float speed;


    //VECTOR3 VARIABLES FOR MOVEMENT//

    private float InputX, InputZ;



    //VARIABLE FOR GRAVITY//

    public float gravity = -9.81f;


    private float VerticalVelocity;



    public bool IsGrounded, disappear = false, canMove = true, founded = false;



    //REFERENCE TO SPAWNING LOCATION SCRIPT

    public SpawnAtRandomLocations SAR;

    public TimerCountdown TC;

    public PlayBackgroundMusic PBM;

    public RayCast RC;

    public ChangeText CT;
    

    public UVGuideLight UVGuide;




    //REFERENCE TO COLLIDER//


    public Collider CD;



    //REFERENCE TO LIGHT COMPONENT//


    public Light Light;


    public float maxIntensity = 3f; // starting brightness
    public float minIntensity = 0.15f; // darkness at 0 seconds



    //REFERENCE TO BEGINNING COLLIDER//


    public GameObject BeginningCol;



    //REFERENCE TO THE FLASHLIGHT BAR//


    public Slider FlashlightBar;



    public int TimeFound;



    public bool GameStarted = false, FoundNight3Area = false, CanTurnOFFUVPath = false, canShowTutorial = false;



    //REFERENCE TO DOORS//


    public GameObject Night3Door1, Night3Door2;



    //REFERENCE TO TUTORIAL CANVAS//


    public GameObject Tutorial, PauseMenu;


    
    //TEMPORARILY DISABLE THE TUTORIAL BUTTON IN THE PAUSE MENU/
    public GameObject EnlightenButton;










    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

    }

    // Update is called once per frame
    void Update()
    {


        IsGrounded = CC.isGrounded;


        if (canMove)
        {



            //MOVEMENT CODE//

            //GET INPUT//

            InputX = Input.GetAxisRaw("Horizontal"); //RETURNS A VALUE BETWEEN -1 AND 1 FOR MOVING (LEFT AND RIGHT)

            InputZ = Input.GetAxisRaw("Vertical"); //RETURNS A VALUE BETWEEN -1 AND 1 FOR MOVING (FORWARD/BACKWARD)


            //CONVERT INPUT INTO A DIRECTION (RELATIVE TO THE PLAYER)//


            Vector3 direction = (transform.right * InputX) + (transform.forward * InputZ);



            //NORMALIZE DIRECTION TO NOT MAKE DIAGONAL MOVEMENT FASTER THAN REGULAR MOVEMENT//


            direction = direction.normalized;




            //NOW WE GOT DIRECTION MULTIPLY IT BY SPEED TO GET VELOCITY (HOW FAST YOUR GOING IN A DIRECTION)


            Vector3 Velocity = direction * speed;




            //APPLY GRAVITY
            if (!CC.isGrounded)
            {

                // Apply gravity when not grounded


                VerticalVelocity += gravity * Time.deltaTime;
            }


            Velocity.y = VerticalVelocity; // add Y (gravity) to velocity


            //FINAL MOVE (X, Z, and Y all together)
            CC.Move(Velocity * Time.deltaTime);



        }

        //END OF MOVEMENT CODE//





        // Get percentage of time left (1 = full, 0 = empty)
        float t = TC.timer / TC.StartTime;




        // Smoothly change intensity
        Light.intensity = Mathf.Lerp(minIntensity, maxIntensity, t);



        //UPDATE THE FLASHLIGHT BAR VALUE//


        FlashlightBar.value = t;


        ShowTutorial();




        //CHECK IF PLAYER PRESSES P//



        if (Input.GetKeyDown("p"))
        {
            
            PauseMenu.SetActive(true);

            Cursor.visible = true;

            Cursor.lockState = CursorLockMode.None;

            canMove = false;

            CM.canRotate = false;

            TC.countdown = false;
       
       
        }

    }










    public void OnTriggerEnter(Collider other)
    {

        //THIS IS FOR THE COLLIDER THAT TRIGGERS THE START OF NIGHT 1 (BEGINS THE GAME)
        if (other.CompareTag("Flee"))
        {

            disappear = true;

            CD.enabled = false;


            //THIS OPENS THE COLLIDER TO THE PATHWAY IN THE BEGINNING AREA ONCE THE GAME OFFICIALLY STARTS//

            BeginningCol.GetComponent<Collider>().enabled = false;

            BeginningCol.GetComponent<Collider>().isTrigger = true;


            //START THE COUNTDOWN OF THE TIMER FOR NIGHT 1//
           // TC.countdown = true;


            canMove = false;


            CM.canRotate = false;


            canShowTutorial = true;


            EnlightenButton.SetActive(true);

               




            //PLAY THE HEARTBEAT SOUND EFFECT//
            StartCoroutine(PlayHeartBeatSound());


            //THIS SPAWNS THE EVIL WOMAN AT A RANDOM LOCATION//
            SAR.SpawnAtRandomPosition();


            //THE GAME HAS OFFICIALLY STARTED//
            GameStarted = true;

            CT.ObjectiveText.text = "Find The Entity";








        }



        if (other.CompareTag("CanStartNight3") && COTH.Night3CanStart && !CanTurnOFFUVPath)
        {
            
            Night3Door1.GetComponent<Collider>().isTrigger = false;

            Night3Door2.GetComponent<Collider>().isTrigger = false;   

            TC.countdown = true;

            FoundNight3Area = true;

            CT.ObjectiveText.text = "An oddity lurks";

            CanTurnOFFUVPath = true;

            
            
            
        
        
        }




    }



    public void ShowTutorial()
    {


        if (canShowTutorial)
        {
            
        
          Tutorial.SetActive(true);

          Cursor.visible = true;

          Cursor.lockState = CursorLockMode.None;

          TC.countdown = false;
        
        }    
   
   
   
    }


    public IEnumerator PlayHeartBeatSound()
    {


        yield return new WaitForSeconds(2.4f);


        PBM.CanPlay = true;

        // Start normal heartbeat right away
        PBM.ASHeartbeat.Stop();
        PBM.ASHeartbeat.clip = PBM.HeartBeat;
        PBM.ASHeartbeat.loop = true;
        PBM.ASHeartbeat.Play();

        PBM.isFastPlaying = false; // reset so fast can trigger later


    }




}
