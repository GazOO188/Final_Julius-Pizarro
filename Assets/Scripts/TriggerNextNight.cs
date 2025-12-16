using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class TriggerNextNight : MonoBehaviour
{
    //TRIGGER THE NEXT NIGHTS//

    public PlayerMovement PM;

    public TimerCountdown TC;

    public RayCast RC;

    public UvLIght UV;

    public ChooseObjtoHide COTH;

    public ChangeText CT;


    public AudioSource TriggerNextRoundSound;


    public AudioClip GrandFatherClockSound;



    private bool Hasplayed = false;

   
    public bool Night2Started = false;


    public bool roundwon = false, CanStartNextRound = true;



    //Text for Night 1, Night2//


    public TextMeshProUGUI Night1, Night2, DrainInstructions;


    public GameObject WomanGameObject;



    //REFERENCE TO PARTICLE SYSTEM//

    public ParticleSystem UVParticle;


    //REFERENCE TO SLIDERS//

    public GameObject LightBar, UVBAR, FleeTrigger;



    //REFERENCE TO THE UVLIGHT//

    public Light UVLight, regularlight;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Night1.enabled = false;


        Night2.enabled = false;


        DrainInstructions.enabled = false;



        //DISABLE THE PARTICLES AT THE START OF THE GAME//
        UVParticle.Stop();


        UVParticle.GetComponent<ParticleSystemRenderer>().enabled = false;



        UVBAR.SetActive(false);


    }

    // Update is called once per frame
    void Update()
    {

        TriggerNight2();


        if (roundwon && CanStartNextRound)
        {
            TC.countdown = false;
       
       
       
        }



      if (Night2Started)
      {
       
      
        
        if (Input.GetKeyDown(KeyCode.Space) && UV.InUVMode)
        {
       
        TC.countdown = true;            // start the countdown ONCE
       
        DrainInstructions.enabled = false; // hide text
        
        }

    }



    }



    public void TriggerNight2()
    {

        if (PM.TimeFound >= 5 && !Hasplayed)
        {

            Hasplayed = true; // prevent replay

            TriggerNextRoundSound.PlayOneShot(GrandFatherClockSound);


            StartCoroutine(ShowNightCompleteText());

            roundwon = true;

            RC.canreset = true;


            WomanGameObject.SetActive(false);

           


           

        }




    }


    //THIS COROUTINE TRIGGERS WHEN NIGHT 1 IS OVER SAYS "NIGHT 1 Complete"//

    //THIS COROUTINE TRIGGERS NIGHT 2//

    public IEnumerator ShowNightCompleteText()
    {


        yield return new WaitForSeconds(0f);


        FleeTrigger.GetComponent<Collider>().enabled = false;
        

        Night1.enabled = true;

        PM.GameStarted = false;


        UV.CanTriggerLight = false;



        TC.timer = TC.StartTime;






        yield return new WaitForSeconds(12f);


        Night1.enabled = false;
        
        Night2.enabled = true;
       
        CT.ObjectiveText.text = "Find the Hidden Object";



        yield return new WaitForSeconds(6f);


      
        Night2.enabled = false;

        TC.TimerText.enabled = true;

        TriggerNextRoundSound.Stop();

        Night2Started = true;

        TC.TimerText.enabled = true;

  
        DrainInstructions.enabled = true;


        CanStartNextRound = false;
        


        //ENABLE PARTICLES AT NIGHT 2//

        UVBAR.SetActive(true);

        LightBar.SetActive(false);

        COTH.CanSpawnHiddenObj = true;



        //INCREASE TIMER//


        TC.timer = 115;
















    }





}
