using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ChooseObjtoHide : MonoBehaviour
{
    // LIST OF GAMEOBJECTS THAT CAN BE CHOSEN TO HIDE
    public List<GameObject> ObjectsToHide = new List<GameObject>();

    // THE CURRENTLY CHOSEN GAMEOBJECT TO HIDE
    public GameObject chosenObj;

    // DURATION (IN SECONDS) FOR THE FADE EFFECT FROM TRANSPARENT TO OPAQUE
    public float FadeDuration = 1f;

    // REFERENCE TO THE CURRENTLY RUNNING FADE COROUTINE, SO IT CAN BE STOPPED IF NEEDED
    private Coroutine fadeCoroutine = null;

    // BOOLEAN TO TRACK IF THE OBJECT HAS BEEN REVEALED (TO PREVENT MULTIPLE FADES)
    public bool hasRevealed = false;

    // REFERENCE TO A RAYCAST SCRIPT 
    public RayCast RC;

    // COUNTER FOR HOW MANY TIMES THE PLAYER HAS FOUND/REVEALED HIDDEN OBJECTS TO TRIGGER NIGHT 3//
    public int HiddenFound = 0;

    //THIS BOOL DETECTS THE PLAYER SUCCESSFULLY LIT UP THR HIDDENGAMEOBJECT//
    public bool FoundHiddenGameObjecttrue = false, Night2Completed, Night2ObjectChosen = false, Night3Triggered = false, LastNight = false, round2Won = false, Night3CanStart = false;


    public bool CanSpawnHiddenObj = false;

    
    
    // THESE MATERIALS ARE USED TO MAKE THE OBJECT LOOK HIDDEN OR TRANSPARENT//
    public Material transparentMaterial;
    public Material opaqueMaterial;
    public Material OutlinerMaterial;



    public float OutlineSize;


    //REFERENCE TO TIMER SCRIPT//

    public TimerCountdown TC;

    public TriggerNextNight TNN;

    public ChangeText CT;



    //REFERENCE TO AUDIOSOURCE//

    public AudioSource AS;

    public AudioClip GrandFatherClockSound, FoundHiddenObj;



    //NIGHT3 TEXT COMPLETE//


    public TextMeshProUGUI Night2Complete, Night3Start;




    //BOOLEANS FOR NIGHT2//


    public bool CanSpawnNextHiddenObject = false;



    //REFERENCE TO ROOM COLLIDERS FOR NIGHT 3//


    public BoxCollider Room3Collider1, Room3Collider2;



    //REFERENCE TO SLIDER BAR//

    public GameObject LightBarSlider;






    // CALLED ONCE WHEN THE SCRIPT INSTANCE STARTS
    void Start()
    {
        

        Night2Complete.enabled = false;

        Night3Start.enabled = false;



    }

    // CALLED EVERY FRAME
    void Update()
    {
        // CHECK IF "SPACE" KEY IS PRESSED, RAYCAST DETECTS HIDDEN GAEOBJECT AND CAN REVEAL, AND OBJECT NOT YET REVEALED
        if (Input.GetKey(KeyCode.Space) && RC.canReveal && !hasRevealed)
        {
            // IF THERE IS A CHOSEN OBJECT OR IT EXISTS AND NO FADE COROUTINE IS CURRENTLY RUNNING
            if (chosenObj != null && fadeCoroutine == null)
            {
                // START THE FADE COROUTINE TO FADE THE OBJECT FROM TRANSPARENT TO OPAQUE
                fadeCoroutine = StartCoroutine(FadeToOpaque(chosenObj));
            }
        }
        else
        {
            // IF "2" KEY IS NOT PRESSED OR OTHER CONDITIONS NOT MET,
            // AND A FADE COROUTINE IS RUNNING, STOP IT EARLY
            if (fadeCoroutine != null)
            {
                StopCoroutine(fadeCoroutine);
                fadeCoroutine = null;
            }
        }

        


        if (CanSpawnHiddenObj)
        {
            
        

        //THIS IF STATEMENT STARTS NIGHT2 GAME LOGIC: HIDES THE HIDDEN GAMEOBJECT FOR THE NIGHT//
        if (TNN.Night2Started && !Night2ObjectChosen)
        {


            //START GAME LOGIC FOR NIGHT 2//
            HideRandomGameobject();

            Night2ObjectChosen = true;


        }

        }
        //STOP THE TIMER AFTER COMPLETING NIGHT2//
        if (round2Won)
        {
            
           TC.countdown = false;
        
        
        }
        
        



        StartNight3();

        


    
    
    
    }

    // SELECTS A RANDOM OBJECT FROM ObjectsToHide AND MAKES IT HIDDEN//
    public void HideRandomGameobject()
    {
        // IF THE LIST IS EMPTY, DO NOTHING/RETURN
        if (ObjectsToHide.Count == 0) return;

        // PICK A RANDOM INDEX BETWEEN 0 AND THE AMOUNT OF HIDDEN GAMEOBJECTS IN THE LIST
        int randomIndex = UnityEngine.Random.Range(0, ObjectsToHide.Count);

        // GET THE GAMEOBJECT AT THAT INDEX AND SAVE IT TO THIS EMPTY GAMEOBJECT TO USE LATER
        chosenObj = ObjectsToHide[randomIndex];

        // THIS ALLOWS THE PLAYER TO FIND ANOTHER HIDDEN GAMEOBJECT EACH TIME THE PLAYER FINDS A PREVIOUS HIDDEN ONE
        hasRevealed = false;

        // SET CHOSEN GAMEOBJECT'S TAG TO "Hidden"
        chosenObj.tag = "Hidden";

        // LOG THE CHOSEN OBJECT'S NAME FOR DEBUGGING
        Debug.Log("Chosen Object to Hide: " + chosenObj.name);

        // GET THE RENDERER COMPONENT OF THE CHOSEN OBJECT TO CHANGE ITS MATERIALS
        Renderer rend = chosenObj.GetComponent<Renderer>();
        if (rend != null)
        {
            // THIS IS A LIST THAT ADDS THE MATERIALS OF THE CHOSEN OBJECT INTO IT
            List<Material> newMats = new List<Material>();

            // First, fill the list with transparent materials (same number as original)
            for (int i = 0; i < rend.materials.Length; i++)
            {
                newMats.Add(transparentMaterial);
            }

            // THIS IF STATEMENT ADDS THE OUTLINE MATERIAL TO THE CHOSEN OBJECT//
            if (OutlinerMaterial != null)
            {
                Material outlineInstance = new Material(OutlinerMaterial);

                if (outlineInstance.HasProperty("_Scale"))
                    outlineInstance.SetFloat("_Scale", OutlineSize);



                newMats.Add(outlineInstance);

            }

            //Apply the materials to the renderer
            rend.materials = newMats.ToArray();

            // THIS FOREACH LOOP DOES THE MAIN GOAL: MAKES THE TRANSPARENT MATERIAL SEE-THROUGH
            foreach (Material mat in rend.materials)
            {
                // only change color of the transparent ones, not outline
                if (mat.shader.name.Contains("Universal Render Pipeline/Lit"))
                {
                    Color c = mat.color;
                    c.a = 0.1f;
                    mat.color = c;
                }
            }
        }
    }


    // THIS COROUTINE GRADUALLY MAKES THE OBJECT GO FROM TRANSPARENT TO FULLY OPAQUE OR VISIBLE//
    private IEnumerator FadeToOpaque(GameObject obj)
    {
        // GET THE RENDERER FROM THE OBJECT
        Renderer rend = obj.GetComponent<Renderer>();

        if (rend == null) yield break;  // IF THERE NO RENDERER, STOP COROUTINE


        
        float elapsed = 0f;              // TIME ELAPSED SINCE FADE STARTED
        float duration = FadeDuration;   // TOTAL FADE DURATION TO USE

        // LOOP UNTIL ELAPSED TIME REACHES THE DURATION
        while (elapsed < duration)
        {
            float t = elapsed / duration;  // DIVIDING ELASPED/DURATION KEEPS IT FROM 0 TO 1//

            // FOR EACH MATERIAL IN THE RENDERER, INTERPOLATE ALPHA FROM 0.1 TO 1 BASED ON t
            foreach (Material mat in rend.materials)
            {
                Color c = mat.color;                  // GET CURRENT COLOR
                c.a = Mathf.Lerp(0.1f, 1f, t);       //  LERP ALPHA BETWEEN 0.1 AND 1
                mat.color = c;                       //  APPLY UPDATED COLOR
            }

            elapsed += Time.deltaTime;  // INCREASE ELAPSED BY TIME SINCE LAST FRAME
            yield return null;          // WAIT FOR NEXT FRAME AND CONTINUE LOOP
        }

        // ENSURE THE ALPHA IS FULLY OPAQUE (1) AFTER FINISHING THE FADE
        foreach (Material mat in rend.materials)
        {
            Color c = mat.color;
            c.a = 1f;
            mat.color = c;
        }

        // CREATE A NEW MATERIAL ARRAY TO HOLD OPAQUE MATERIALS FOR ALL SLOTS
        Material[] opaqueMats = new Material[rend.materials.Length];

        // ASSIGN THE opaqueMaterial TO EACH MATERIAL SLOT
        for (int i = 0; i < opaqueMats.Length; i++)
        {
            opaqueMats[i] = opaqueMaterial;
        }

        // APPLY THE OPAQUE MATERIALS ARRAY TO THE RENDERER, MAKING THE OBJECT FULLY OPAQUE AND FIXING RENDER MODE
        rend.materials = opaqueMats;

        HiddenFound++;       // INCREMENT COUNT OF OBJECTS FOUND/REVEALED
        hasRevealed = true;  // MARK AS REVEALED SO THIS DOESN'T HAPPEN AGAIN


        if(HiddenFound < 4)
        {
            
        
        HideRandomGameobject();
        
        }
       
        TC.ResetTimer();

        PlayRevealSound();
        
        fadeCoroutine = null;  // RESET FADE COROUTINE REFERENCE TO NULL (NO COROUTINE RUNNING)
    }



    //TRIGGER NIGHT 3, AFTER FINDING THE HIDDEN GAMEOBJECT 4 TIMES//


    public void StartNight3()
    {

        if (HiddenFound >= 4 && !Night3Triggered)
        {
            CanSpawnNextHiddenObject = true;
           
            Night3Triggered = true;

            round2Won = true;

            AS.PlayOneShot(GrandFatherClockSound);


            StartCoroutine(ShowNight2CompleteText());

            CanSpawnHiddenObj = false;






        }




    }




    //OFFICIALLY START NIGHT3//


    public IEnumerator ShowNight2CompleteText()
    {

        yield return new WaitForSeconds(0f);

    
        Room3Collider1.isTrigger = false;

        Room3Collider2.isTrigger = false;
     

        Night2Complete.enabled = true;

        TNN.Night2Started = false;


        LightBarSlider.SetActive(false);



        TC.timer = TC.StartTime;


        //WAIT 12 SECONDS TO MATCH THE GRANDFATHER CLOCK SOUND 
        yield return new WaitForSeconds(12f);



        Night2Complete.enabled = false;


        Night3Start.enabled = true; 


        CT.ObjectiveText.text = "An Energy Manifests";
          
        
        
        yield return new WaitForSeconds(4f);

        Room3Collider1.isTrigger = true;

        Room3Collider2.isTrigger = true;
     
        Night3Start.enabled = false;

        
        AS.Stop();   


        LastNight = true;

        round2Won = false;

        Night3CanStart = true;

   
   
   
   
    }




private void PlayRevealSound()
{
    if (AS != null && FoundHiddenObj != null)
    {
        AS.PlayOneShot(FoundHiddenObj);
    }
}



}

