using System.Threading;
using UnityEngine;

public class RayCast : MonoBehaviour
{
    // RAYCAST VARIABLES
    public Transform RayOrigin;
    public float RayDistance;

    // REFERENCES TO OTHER SCRIPTS
    public PlayerMovement PM;
    public TimerCountdown TC;
    public SpawnAtRandomLocations SAR;
    public TriggerNextNight TNN;
    public UvLIght UV;
    public Night3Logic N3L;


    // BOOLEAN FLAGS
    public bool CanCAST = false, CanDamage = false, wasHittingWoman = false, canreset = false, wasHittingHiddenObject = false, canReveal = false, DetectClone = false;


    public bool didHit;


    public GameObject HitClone;



    public AudioSource AS;


    public AudioClip FoundSoundEffect;


    void Update()
    {
        if (!CanCAST)
        {
            wasHittingWoman = false;
            wasHittingHiddenObject = false;
            canReveal = false;
            return;
        }

        Ray ray = new Ray(RayOrigin.position, RayOrigin.forward);
        RaycastHit hit;

        Debug.DrawRay(RayOrigin.position, RayOrigin.forward * RayDistance, Color.red);

        didHit = Physics.Raycast(ray, out hit, RayDistance);

        if (didHit)
        {
        
        
            string hitTag = hit.collider.tag;
         
    
            if (hit.collider != null && hit.collider.CompareTag("Clone"))
            {
                // Only set DetectClone true ONCE
                if (!DetectClone)
                {
                    HitClone = hit.collider.gameObject;
                    DetectClone = true;
                    
                }
            }
            else
            {
                // Reset when not hitting a clone
                DetectClone = false;
                HitClone = null;
            }


            //  NORMAL GAME LOGIC //

            // "Found" woman logic
            if (hitTag == "Found" && !wasHittingWoman && PM.TimeFound < 9)
            {
                SAR.SpawnAtRandomPosition();

                if (TNN.roundwon == false && !canreset)
                {
                    TC.ResetTimer();
                }

                if (PM.GameStarted)
                {
                    PM.TimeFound++;
                    Debug.Log("Woman found! Total: " + PM.TimeFound);

                   
                   //PLAY FOUND SOUND EFFECT//
                   if (AS != null && FoundSoundEffect != null)
                   {
                     AS.PlayOneShot(FoundSoundEffect);
                   }
                
                
                }
            }

            wasHittingWoman = (hitTag == "Found");



            // Hidden object logic
            if (hitTag == "Hidden" && !wasHittingHiddenObject)
            {
                Debug.Log("Hidden object detected by UV light: " + hit.collider.gameObject.name);
                canReveal = true;
            }
            else if (hitTag != "Hidden")
            {
                canReveal = false;
            }

            wasHittingHiddenObject = (hitTag == "Hidden");
        }
        else
        {
            // No hit
            wasHittingWoman = false;
            wasHittingHiddenObject = false;
            canReveal = false;
            DetectClone = false;
            HitClone = null;
        }
    }
}