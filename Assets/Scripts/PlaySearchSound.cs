using UnityEngine;

public class PlaySearchSound : MonoBehaviour
{

      public TriggerNextNight TNN;
    public ChooseObjtoHide COTH;

    public GameObject Player;

    public AudioSource UVRevealAudio;
    public AudioClip ISNear;

    public float detectionRange = 5f;

    void Update()
    {
        TriggerSoundWhenNear();

        UVRevealAudio = GameObject.Find("RevealSound").GetComponent<AudioSource>();
    }


    //THIS FUNCTION IS TO TRIGGER THE SOUND THAT THE PLAYER IS NEAR THE HIDDEN GAMEOBJECT//
    public void TriggerSoundWhenNear()
    {
        
        if (COTH.chosenObj == null) return;

        float distance = Vector3.Distance(Player.transform.position, COTH.chosenObj.transform.position);

        // If object was found -> stop immediately
        if (COTH.hasRevealed)
        {
            if (UVRevealAudio.isPlaying)
            {
                UVRevealAudio.Stop();
                UVRevealAudio.loop = false;
            }
            return; // don’t continue checking distance this frame
        }

        //  If near and sound not already playing -> start playing
        if (distance < detectionRange && !UVRevealAudio.isPlaying && ISNear != null)
        {
            UVRevealAudio.clip = ISNear;
            UVRevealAudio.loop = true;
            UVRevealAudio.Play();
        }
       // IF FAR, STOP PLAYING THE SOUND/
        else if (distance >= detectionRange && UVRevealAudio.isPlaying)
        {
            UVRevealAudio.Stop();
            UVRevealAudio.loop = false;
        }
    }
}




