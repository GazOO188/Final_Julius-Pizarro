using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuOptions : MonoBehaviour
{
    //REFERENCE TO PAUSE MENU GAMEOBJECT//
    public GameObject PauseMenu, TutorialMenu;


     public GameObject Slide1, Slide2, Slide3, FlashLightSlide;


    //FLASHLIGHT BUTTONS//

    public GameObject FlashlightTextBox, UVRay, UVTextBox, StemToBox, StemtoUVBox, FlashLightRay, UVText, RegularText;



    //REFERENCE TO PLAYERMOVEMENT SO I CAN MAKE THE PLAYER MOVE AND LOOK AROUND AGAIN//


    public PlayerMovement PM;


    public CamerMovement CM;


    public TimerCountdown TC;


    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }



    public void ResumeGame()
    {
        
        
        PauseMenu.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;


        CM.canRotate = true;


        PM.canMove = true;


        if (PM.GameStarted)
        {
            
        
        TC.countdown = true;
       
       
        }

        
   
   
    }


 



    public void ShowHowToPlayMenu()
    {
        
        Cursor.lockState = CursorLockMode.None;
        
        Cursor.visible = true;

        TutorialMenu.SetActive(true);

        Slide1.SetActive(true);



        //SET ALL OTHER SLIDES FALSE//


        Slide2.SetActive(false);

        Slide3.SetActive(false);

        FlashLightSlide.SetActive(false);
    
  
  
    }


    public void BackOutofMenu()
    {
        
        TutorialMenu.SetActive(false);
    
    
    }



    public void GoBackToMainMenu()
    {
        
   
        SceneManager.LoadScene("Main Menu");
   
   
    }



    public void GoToPage2()
    {
        
        Slide1.SetActive(false);

        Slide2.SetActive(true);

        Slide3.SetActive(false);
  
  
  
    }


    
    public void GoToPage3()
    {
        
        Slide2.SetActive(false);

      
        Slide3.SetActive(true);
  
  
  
    }


    
    public void GoBackToPage1()
    {
        
    
        Slide2.SetActive(false);

        Slide3.SetActive(false);

        FlashLightSlide.SetActive(false);

       
       
        //SET SLIDE 1 TO APPEAR WHILE THE OTHERS STAY HIDDEN//

       
        Slide1.SetActive(true);
    
    
    }


    public void GoBackToPage2()
    {
        
    
        Slide3.SetActive(false);

        Slide2.SetActive(true);
    
    
    }



    public void SummonFlashlightText()
    {
        
        FlashlightTextBox.SetActive(true);

        StemToBox.SetActive(true);

        FlashLightRay.SetActive(true);

        RegularText.SetActive(true);



        //MAKE UV TEXT DISAPPEAR//


        UVTextBox.SetActive(false);

        UVRay.SetActive(false);

        StemtoUVBox.SetActive(false);

        UVText.SetActive(false);
   
   
   
   
    }



      public void MakeUVTextAppear()
    {
        
        //MAKE LIGHT TEXT DISAPPEAR, WHILE CLICKING UV BUTTON//
       
        FlashlightTextBox.SetActive(false);

        StemToBox.SetActive(false);

        FlashLightRay.SetActive(false);

        RegularText.SetActive(false);



        //MAKE UV TEXT APPEAR//


        UVTextBox.SetActive(true);

        UVRay.SetActive(true);

        StemtoUVBox.SetActive(true);

        UVText.SetActive(true);
   
   
   
   
    }


    public void GotoFlashlightSlide()
    {
        
        
        FlashLightSlide.SetActive(true);

        RegularText.SetActive(true);

       
        Slide2.SetActive(false);

        
        Slide3.SetActive(false);

        
        Slide1.SetActive(false);





        //ENSURE OTHER GAMEOBJECTS STAY INACTIVE//

        FlashlightTextBox.SetActive(false);
        
        UVRay.SetActive(false);
       
        UVTextBox.SetActive(false);
        
        StemToBox.SetActive(false);
        
        StemtoUVBox.SetActive(false);
        
        FlashLightRay.SetActive(false);
        
        UVText.SetActive(false);
        
   
    
    
    
    
    
    
    
    }

















}
