using UnityEngine;
using UnityEngine.UI;

public class TriggerHowToPlay : MonoBehaviour
{
    // REFERENCE TO PLAYERMOVEMENT SCRIPT//

    public PlayerMovement PM;

    public CamerMovement CM;

    public TimerCountdown TC;


    public Canvas HowTOPlayMenu;

    public GameObject Slide1, Slide2, Slide3, FlashLightSlide;


    //FLASHLIGHT BUTTONS//

    public GameObject FlashlightTextBox, UVRay, UVTextBox, StemToBox, StemtoUVBox, FlashLightRay, UVText, RegularText;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }



    public void ExitMenu()
    {
        
    
        HowTOPlayMenu.enabled = false;

        Cursor.lockState = CursorLockMode.Locked;

        PM.canMove = true;

        CM.canRotate = true;

        TC.countdown = true;

        PM.canShowTutorial = false;

        Cursor.lockState = CursorLockMode.Locked;
        
        Cursor.visible = false;




    
    
    }


    public void GoToPage2()
    {
        
        Slide1.SetActive(false);

        Slide2.SetActive(true);
  
  
  
    }

    
    
    public void GoToPage3()
    {
        
        Slide2.SetActive(false);

        Slide3.SetActive(true);
  
  
  
    }



    public void GoBackToPage1()
    {
        
    
        Slide2.SetActive(false);

        Slide1.SetActive(true);

        Slide3.SetActive(false);

        FlashLightSlide.SetActive(false);
    
    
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
