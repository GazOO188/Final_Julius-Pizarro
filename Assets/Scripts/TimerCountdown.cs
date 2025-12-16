using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class TimerCountdown : MonoBehaviour
{
    // --- TIMER SETTINGS ---
    public float timer = 90f;
    public float StartTime;

    public bool countdown = false;

    public TextMeshProUGUI TimerText;

    public PlayBackgroundMusic PBM;
    public TriggerNextNight TNN;
    public Light PlayerLight;
    public PlayerMovement PM;
    public UvLIght UV;
    public ChooseObjtoHide COTH;

    public float UVDrainMultiplier = 1.5f;

    // --- PARTICLE WARNING SYSTEM ---
    public ParticleSystem UVLightParticles;
    private bool uvParticlesActive = false;

    // --- WARNING SOUND ---
    public AudioSource WarningAudioSource;     // Add this in Inspector
    public AudioClip WarningBeep;              // Assign sound file
    private bool warningSoundPlaying = false;


    void Start()
    {
        StartTime = timer;
        TimerText.enabled = false;
    }


    void Update()
    {
        HandleTimer();
        HandleParticles();
        HandleWarningSound();
        UpdateTimerDisplay();
    }


    // ======================================================
    //                       TIMER LOGIC
    // ======================================================
    void HandleTimer()
    {
        if (countdown && timer > 0)
        {
            TimerText.enabled = true;

            float drainSpeed = (UV.InUVMode && PM.GameStarted) ? UVDrainMultiplier : 1f;

            timer -= Time.deltaTime * drainSpeed;

            if (timer <= 0)
            {
                timer = 0;
            }
        }
    }


    // ======================================================
    //                 PARTICLE WARNING LOGIC
    // ======================================================
    void HandleParticles()
{
    bool lowTimerWarning = timer <= 35f && !UV.InUVMode && PM.GameStarted;
    bool night3Warning = COTH.Night3CanStart && !UV.InUVMode && !PM.CanTurnOFFUVPath && UV.NormalLight.enabled;

    // --- PLAY PARTICLES ---
    if (!uvParticlesActive && (lowTimerWarning || night3Warning))
    {
        UV.TimerParticleWarningActive = true;
        UVLightParticles.Play();
        uvParticlesActive = true;
    }

    // --- STOP PARTICLES ---
    if (uvParticlesActive && timer > 35f && !COTH.Night3CanStart)
    {
        UV.TimerParticleWarningActive = false;
        UVLightParticles.Stop();
        uvParticlesActive = false;
    }
}


    // ======================================================
    //                 WARNING SOUND LOGIC
    // ======================================================
    void HandleWarningSound()
{
    // Should warning sound be playing?
    bool shouldPlayWarning =
        ((timer <= 35f && !UV.InUVMode && PM.GameStarted)   // Low timer warning
        || !PM.CanTurnOFFUVPath && COTH.Night3CanStart);                            // Night 3 trigger warning

    // --- START SOUND ---
    if (shouldPlayWarning && !warningSoundPlaying)
    {
        if (WarningAudioSource != null && WarningBeep != null)
        {
            WarningAudioSource.clip = WarningBeep;
            WarningAudioSource.loop = true;
            WarningAudioSource.Play();
        }

        warningSoundPlaying = true;
    }

    // --- STOP SOUND ---
    if ((!shouldPlayWarning || UV.InUVMode) && warningSoundPlaying)
    {
        if (WarningAudioSource != null)
            WarningAudioSource.Stop();

        warningSoundPlaying = false;
    }
}



    // ======================================================
    //                 TIMER DISPLAY UPDATE
    // ======================================================
    void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(timer / 60);
        int seconds = Mathf.FloorToInt(timer % 60);

        TimerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }


    // ======================================================
    //                 RESET TIMER LOGIC
    // ======================================================
    public void ResetTimer()
    {
        StartCoroutine(ResetAndWait());
    }

    private IEnumerator ResetAndWait()
    {
        countdown = false;

        timer = StartTime;

        if (TNN.Night2Started)
        {
            
        timer = 115;
        
        
        }
        UpdateTimerDisplay();

        // Reset particle warning
        UV.TimerParticleWarningActive = false;
        UVLightParticles.Stop();
        uvParticlesActive = false;

        // Stop warning sound
        if (WarningAudioSource != null)
            WarningAudioSource.Stop();

        warningSoundPlaying = false;

        yield return new WaitForSeconds(1f);

        countdown = true;
        PlayerLight.intensity = 2f;
    }
}
