using System.Collections;
using UnityEngine;

public class PlayBackgroundMusic : MonoBehaviour
{

    //REFERENCE TO AUDIOSOURCE//

   [Header("Audio Sources")]
    public AudioSource AS;           // Background music
    public AudioSource ASHeartbeat;  // Heartbeat

    [Header("Audio Clips")]
    public AudioClip HeartBeat;
    public AudioClip FastHeartBeat;
    public AudioClip JumpScare;
    public AudioClip BackgroundMusic;

    [Header("References")]
    public TimerCountdown TCD;
    public PlayerMovement PM;

    [Header("Settings")]
    public bool CanPlay = true;      // Enables music logic

    public bool isFastPlaying = false;
    private bool jumpScareStarted = false;

    void Start()
    {
        // Play background music on start if not already playing
        if (!AS.isPlaying)
        {
            AS.clip = BackgroundMusic;
            AS.loop = true;
            AS.Play();
        }
    }

    void Update()
    {
        if (!CanPlay) return;

        if (TCD.timer <= 0f && !jumpScareStarted)
        {
            // Stop heartbeat
            if (ASHeartbeat.isPlaying) ASHeartbeat.Stop();

            // Start jump scare coroutine
            //StartCoroutine(PlayJumpScare());
           // jumpScareStarted = true;
        }
        else if (TCD.timer > 0f)
        {
            // Normal heartbeat switching
            if (TCD.timer <= 20f && !isFastPlaying)
            {
                PlayHeartbeat(FastHeartBeat);
                isFastPlaying = true;
            }
            else if (TCD.timer > 20f && isFastPlaying)
            {
                PlayHeartbeat(HeartBeat);
                isFastPlaying = false;
            }
        }
    }

    private void PlayHeartbeat(AudioClip clip)
    {
        if (ASHeartbeat.isPlaying) ASHeartbeat.Stop();
        ASHeartbeat.clip = clip;
        ASHeartbeat.loop = true;
        ASHeartbeat.Play();
    }

    public IEnumerator PlayJumpScare()
    {   
     // Short suspense delay
     yield return new WaitForSeconds(0f);

    // Stop background music and heartbeat
    if (AS.isPlaying) AS.Stop();
    if (ASHeartbeat.isPlaying) ASHeartbeat.Stop();

    // Assign jump scare clip BEFORE playing
    AS.clip = JumpScare;
    AS.volume = 1f;
    AS.loop = false;
    AS.Play(); // Play after assignment
    }

}