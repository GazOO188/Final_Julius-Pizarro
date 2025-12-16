using System.Collections;
using UnityEngine;


public class GameOver : MonoBehaviour
{
    //GAMEOVER LOGIC FOR NOT FINDING THE WOMAN//


    public TimerCountdown TC;

    public PlayerMovement PM;

    public CamerMovement CM;

    public PlayBackgroundMusic PBM;


    public Animator anim;

    public GameObject JumpScare, realWoman, restartButton, GameOverButton, cam, player, timerText, letsplaytext, FadeEffect, objectiveCanvas, UVBAR, LightBar, UVParticle;

    public GameObject AimCursor;

    public Light PlayerLight;


    public bool gameOverTriggered = false;

    public AudioSource WarningSound;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        anim.enabled = false;

        JumpScare.SetActive(false);

        restartButton.SetActive(false);

        GameOverButton.SetActive(false);


        timerText = GameObject.Find("Timer");





    }

    // Update is called once per frame
    void Update()
    {


        // Only trigger once when timer hits 0
        if (!gameOverTriggered && TC.timer <= 0)
        {
            gameOverTriggered = true;
            StartCoroutine(StartGameOverAnimation());


        }

    }


    //THIS COROUTINE TRIGGERS THE GAMEOVER ANIMATION//

    // THIS COROUTINE TRIGGERS THE GAMEOVER ANIMATION //
public IEnumerator StartGameOverAnimation()
{
    letsplaytext.SetActive(false);
    timerText.SetActive(false);
    FadeEffect.SetActive(false);
    objectiveCanvas.SetActive(false);
    UVBAR.SetActive(false);
    LightBar.SetActive(false);
    UVParticle.SetActive(false);
    AimCursor.SetActive(false);
    WarningSound.Stop();

    // Disable player controls
    PM.canMove = false;
    CM.canRotate = false;

    // IMPORTANT:
    // Wait 1 frame so rotation scripts stop updating the camera.
    yield return null;

    // FIX: FORCE the camera look rotation (FPS cameras rotate locally)
    cam.transform.localRotation = Quaternion.Euler(0f, 5.32f, 0f);

    // FIX: Also force the player's body rotation (yaw only)
    player.transform.rotation = Quaternion.Euler(0f, 0f, 0f);

    // Teleport the player after rotation is locked
    player.transform.position = new Vector3(-321.28f, 0.456963f, -32.11f);

    // Small suspense delay
    yield return new WaitForSeconds(0.5f);

    realWoman.SetActive(false);
    JumpScare.SetActive(true);

    // Play jumpscare animation
    anim.enabled = true;
    anim.Play("Prepare");

    yield return new WaitForSeconds(10f);

    // Stop Prepare Animation 
    anim.enabled = false;
    JumpScare.SetActive(false);

    yield return new WaitForSeconds(3f);

    // Activate jumpscare
    JumpScare.SetActive(true);
    StartCoroutine(PBM.PlayJumpScare());

    // Turn off player light
    PlayerLight.intensity = 0;

    // Play jumpscare animation
    anim.enabled = true;
    anim.Play("JumpScare");

    if (PBM != null)
    {
        PBM.CanPlay = false;
        PBM.ASHeartbeat.Stop();
    }

    yield return new WaitForSeconds(1f);

     WarningSound.Stop();
    
    
    // Show game over UI
    restartButton.SetActive(true);
    GameOverButton.SetActive(true);

    // Unlock cursor
    Cursor.lockState = CursorLockMode.None;
    Cursor.visible = true;
}

}