using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UvLIght : MonoBehaviour
{
   [Header("Lights")]
    public Light UVLight;
    public Light NormalLight;
    public bool InUVMode = false;
    public ParticleSystem UVParticles;

    [Header("References")]
    public RayCast RC;
    public TriggerNextNight TNN;
    public ChooseObjtoHide COTH;
    public UVGuideLight UVGuide;
    public TimerCountdown TC;
    public PlayerMovement PM;

    [Header("UV Energy System")]
    public Slider UvBar;
    public float MaxUV = 100f;
    public float CurrentUV = 100f;
    public float DrainRate = 20f;
    public float RechargeRate = 10f;
    public bool IsRecharging = false;

    public float MaxIntensity = 56.95f;

    [Header("Audio")]
    public AudioSource AS;
    public AudioClip Drain;

    public GameObject Player;
    public GameObject NormalLightBar;
    public float ParticleSpeed;

    public bool CanTriggerLight = true;

    public TextMeshProUGUI Instructions, Instructions2;

    // NEW FLAG ADDED (Prevents UV script from controlling particles during timer warning)
    [HideInInspector]
    public bool TimerParticleWarningActive = false;
    


    void Start()
    {
        NormalLight.enabled = false;
        UVLight.enabled = false;
        CurrentUV = MaxUV;

        if (UvBar != null)
        {
            UvBar.maxValue = MaxUV;
            UvBar.value = CurrentUV;
        }

        UVLight.intensity = MaxIntensity;
        NormalLightBar.SetActive(false);
    }

    void Update()
    {
        // ---------------------------------------
        // DISABLE ALL LIGHTS WHEN TIMER HITS 0
        // ---------------------------------------
        if (TC.timer <= 0)
        {
            InUVMode = false;
            UVLight.enabled = false;
            NormalLight.enabled = false;
            return;   // prevents ToggleModes() from running
        }

        ToggleModes();
        DrainUV();
        RechargeSystem();
        UpdateIntensity();
        IncreaseUVLightRadius();
        UpdateParticleEffect();
    }

    // ------------------------
    // TOGGLE LIGHT MODES (Key 1 / 2)
    // ------------------------
    void ToggleModes()
    {
        // Normal Light (Key: 1)
        if (Input.GetKeyDown("1"))
        {
            NormalLight.enabled = true;
            UVLight.enabled = false;

            InUVMode = false;
            RC.CanCAST = true;

            Instructions.enabled = false;
            Instructions2.enabled = false;
        }

       
       
        // UV Light (Key: 2)
      if (Input.GetKeyDown("2") && !IsRecharging)
      {
            InUVMode = true;
            UVLight.enabled = true;
            NormalLight.enabled = false;

          // DISABLE RAYCAST ONLY FOR NIGHT 1
           if (PM.GameStarted)  
             RC.CanCAST = false;   // SET RAYCAST FALSE ONLY FOR NIGHT 1 IN UV MODE//
           else
             RC.CanCAST = true;    //ELSE IN NIGHT 2 AND ON ACTIVATE RAYCAST
    
      }




        // Normal Light (Key: 1)
        if (Input.GetKeyDown("1") && CanTriggerLight)
        {
    

            NormalLightBar.SetActive(true);
       
            CanTriggerLight = false;
        }


        
    
    
    
    
    
    }

    // ------------------------
    // DRAIN UV (Key: Space)
    // ------------------------
    void DrainUV()
    {
        bool spaceHeld = Input.GetKey(KeyCode.Space);
        bool canDrain = (TNN.Night2Started || COTH.Night3CanStart);

        if (spaceHeld && InUVMode && CurrentUV > 0f && !IsRecharging && canDrain)
        {
            CurrentUV = Mathf.MoveTowards(CurrentUV, 0f, DrainRate * Time.deltaTime);

            if (UvBar != null) UvBar.value = CurrentUV;

            if (CurrentUV <= 0f)
            {
                CurrentUV = 0f;
                UVLight.intensity = 0f;
                UVLight.enabled = false;

                InUVMode = false;
                RC.didHit = false;
                IsRecharging = true;
                AS.Stop();
            }

            if (!AS.isPlaying && Drain != null)
            {
                AS.clip = Drain;
                AS.loop = true;
                AS.Play();
            }
        }
        else
        {
            if (AS.isPlaying) AS.Stop();
        }
    }

    // ------------------------
    // UPDATE LIGHT INTENSITY
    // ------------------------
    void UpdateIntensity()
    {
        if (CurrentUV > 0f && UVLight.enabled)
        {
            float percent = CurrentUV / MaxUV;
            UVLight.intensity = percent * MaxIntensity;

            if (UVLight.intensity < 0.01f)
                UVLight.intensity = 0f;
        }
        else
        {
            UVLight.intensity = 0f;
        }
    }

    // ------------------------
    // RECHARGE SYSTEM
    // ------------------------
    void RechargeSystem()
    {
        if (!InUVMode && CurrentUV < MaxUV)
        {
            CurrentUV = Mathf.MoveTowards(CurrentUV, MaxUV, RechargeRate * Time.deltaTime);

            if (UvBar != null) UvBar.value = CurrentUV;

            if (CurrentUV >= MaxUV)
            {
                IsRecharging = false;
                UVLight.enabled = true;
                InUVMode = true;
                RC.CanCAST = true;
                NormalLight.enabled = false;
            }
        }
    }

    // ------------------------
    // PARTICLE RADIUS EFFECT WHEN NEAR HIDDEN OBJECT
    // ------------------------
    void IncreaseUVLightRadius()
    {
        if (COTH.chosenObj == null || !UVLight.enabled)
            return;

        float distance = Vector3.Distance(Player.transform.position, COTH.chosenObj.transform.position);

        var velocity = UVParticles.velocityOverLifetime;
        velocity.enabled = true;

        float minDistance = 0f;
        float maxDistance = 5f;

        float minSpeed = 1.41f;
        float maxSpeed = 0.9f;

        float t = Mathf.InverseLerp(minDistance, maxDistance, distance);
        velocity.speedModifier = Mathf.Lerp(minSpeed, maxSpeed, t);

        var trails = UVParticles.trails;
        trails.enabled = true;

        float minWidth = 0.26f;
        float maxWidth = 1.24f;

        trails.widthOverTrail = Mathf.Lerp(maxWidth, minWidth, t);
    }


    // ------------------------
    // PARTICLE PLAY/STOP CONTROL
    // ------------------------
    void UpdateParticleEffect()
    {
       
        if (TimerParticleWarningActive)
            return;

        // UV particles only in UV mode
        if (InUVMode && !UVParticles.isPlaying)
        {
            UVParticles.GetComponent<ParticleSystemRenderer>().enabled = true;
            UVParticles.Play();
        }
        else if (!UVLight.enabled && UVParticles.isPlaying)
        {
            UVParticles.Stop();
        }
    }
}