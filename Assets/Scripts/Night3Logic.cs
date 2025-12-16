
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Night3Logic : MonoBehaviour
{
    // REFERENCE TO CHOOSEOBJECTOTHIDE SCRIPT TO KNOW WHEN NIGHT 3 STARTS
    public ChooseObjtoHide COTH;

    // REFERENCE TO THE RAYCAST SCRIPT THAT TELLS YOU WHICH CLONE YOU ARE LOOKING AT
    public RayCast RC;

    // REFERENCE TO THE TIMER SCRIPT SO YOU CAN RESET THE TIMER WHEN YOU FIND THE ODD WOMAN
    public TimerCountdown TC;

    public UvLIght UV;

    // A LIST OF ALL POSSIBLE LOCATIONS WHERE THE CLONES CAN SPAWN
    public List<Vector3> AllpossibleLocations = new List<Vector3>();

    // A LIST OF RANDOM ANIMATION CLIPS THAT THE CLONES CAN PLAY
    public List<AnimationClip> RandomPoses = new List<AnimationClip>();

    // A REFERENCE TO THE WOMAN PREFAB TO MAKE CLONES OUT OF
    public GameObject Woman;

    // A REFERENCE TO THE CURRENT ODD WOMAN IN THE ROUND
    public GameObject OddWoman;

    // A BOOLEAN TO MAKES SURE THE CLONES ARE ONLY SPAWNED ONCE
    public bool canSpawnClones = false;

    // A INT VARIABLE TO DETERMINE HOW MANY CLONES SHOULD BE SPAWNED
    public int MaximumNumberofCopies;

    // A LIST THAT HOLDS ALL SPAWNED CLONES WHEN THEY SPAWN
    public List<GameObject> SpawnedClones = new List<GameObject>();

    // A LIST HOLDING THE ANIMATION ASSIGNED TO EACH CLONE (INDEX MATCHES SpawnedClones)
    public List<AnimationClip> AssignedClips = new List<AnimationClip>();

    // A REFERENCE TO THE CRYING ANIMATIONCLIP ON THE WOMAN PREFAB 
    public AnimationClip CryingClip;

    // THIS INT COUNTS HOW MANY TIMES YOU FOUND THE ODD WOMAN IN NIGHT 3
    public int FoundOddWoman;

    // STORES THE ORIGINAL COLOR OF EACH CLONE SO IT CAN BE RESTORED AFTER FADING
    public List<Color> OriginalColors = new List<Color>();

    // A DICTIONARY THAT TRACKS WHICH CLONES ARE CURRENTLY FADING (GAMEOBJECT → COROUTINE)
    // THIS PREVENTS MULTIPLE FADES FROM STACKING ON THE SAME CLONE
    private Dictionary<GameObject, Coroutine> fadeCoroutinesByClone = new Dictionary<GameObject, Coroutine>();

    // HOW LONG THE FADE EFFECT TAKES
    public float fadeDuration = 5f;

    // THE DEFAULT ANIMATION STATE NAME THAT ALL CLONES RESET TO AFTER CHOOSING A NEW ODD ONE
    public string DefaultAnimationStateName = "Crying";


    //REFERENCE TO AUDIOSOURCE//


    public AudioSource AS;


    public AudioClip FoundTheOneSound;

    // UPDATE IS CALLED EVERY FRAME
    void Update()
    {
        // IF NIGHT 3 STARTS AND WE HAVEN’T SPAWNED CLONES YET
        if (COTH.Night3CanStart && !canSpawnClones)
        {
            // MARK THAT CLONES HAVE NOW BEEN SPAWNED ONCE
            canSpawnClones = true;

            // SPAWN ALL CLONES
            SpawnMultipleCopies();

            // CHOOSE THE FIRST ODD WOMAN AND ASSIGN ANIMATIONS
            ChooseNextOddOne();
        }

        // IF A CLONE IS DETECTED BY THE RAYCAST FROM THE FLASHLIGHT AND THE GAMEOBJECT IT HITS EXIST
        if (RC.DetectClone && RC.HitClone != null && UV.InUVMode)
        {
            // PLAY THE ANIMATION SPECIFIC TO THAT CLONE
            PlayCloneAnimation(RC.HitClone);
        }

        // IF PLAYER HOLDS "2" AND IS LOOKING AT A CLONE
        if (Input.GetKey(KeyCode.Space) && RC.DetectClone && RC.HitClone != null)
        {
            // IF THE CLONE IS NOT ALREADY FADING
            if (!fadeCoroutinesByClone.ContainsKey(RC.HitClone))
            {
                // START A NEW FADE COROUTINE AND SAVE IT IN THE DICTIONARY
                Coroutine newFade = StartCoroutine(FadeCloneGradually(RC.HitClone, fadeDuration));
                fadeCoroutinesByClone[RC.HitClone] = newFade;
            }
        }
        else
        {
            // PLAYER STOPPED HOLDING THE UV LIGHT → STOP ALL ACTIVE FADES
            foreach (var kvp in fadeCoroutinesByClone)
            {
                // STOP EACH FADE COROUTINE IF IT EXISTS
                if (kvp.Value != null)
                {
                    StopCoroutine(kvp.Value);
                }
            }

            // CLEAR THE DICTIONARY NOW THAT FADING STOPPED
            fadeCoroutinesByClone.Clear();
        }
        



    
    
    
    
    }

   
    // THIS METHOD CREATES ALL CLONE INSTANCES AND RECORDS THEIR ORIGINAL COLORS
    public void SpawnMultipleCopies()
    {
        // CLEAR PREVIOUS ROUNDS’ DATA SO EVERYTHING STARTS CLEAN
        SpawnedClones.Clear();
        AssignedClips.Clear();
        OriginalColors.Clear();

        // LOOP THROUGH THE NUMBER OF CLONES YOU WANT TO SPAWN
        for (int i = 0; i < MaximumNumberofCopies; i++)
        {
            // INSTANTIATE A NEW CLONE AT A SPECIFIC LOCATION
            GameObject clone = Instantiate(Woman, AllpossibleLocations[i], Quaternion.identity);

            // ADD THIS CLONE TO THE LIST
            SpawnedClones.Add(clone);

            // GET THE SKINNED MESH RENDERER TO ACCESS MATERIAL COLOR
            SkinnedMeshRenderer rend = clone.GetComponentInChildren<SkinnedMeshRenderer>();

            // IF A RENDERER EXISTS, SAVE ITS ORIGINAL COLOR
            if (rend != null)
            {
                OriginalColors.Add(rend.material.color);
            }
            else
            {
                // SAFETY: IF NO RENDERER FOUND, USE WHITE AS DEFAULT
                OriginalColors.Add(Color.white);
            }

            // REMOVE ANY TAGS FROM PREVIOUS ROUNDS
            clone.tag = "Untagged";
        }
    }

    // ----------------------------------------------------------
    //  CHOOSE NEW ODD WOMAN AND ASSIGN ANIMATIONS
    // ----------------------------------------------------------

    public void ChooseNextOddOne()
    {
        // IF NO CLONES EXIST, STOP
        if (SpawnedClones.Count == 0) return;

        // CLEAR TAG OF PREVIOUS ODD WOMAN IF EXISTS
        if (OddWoman != null)
        {
            OddWoman.tag = "Untagged";
        }

        // PICK A RANDOM INDEX FOR THE NEW ODD WOMAN
        int newOddIndex = Random.Range(0, SpawnedClones.Count);

        // PICK A RANDOM CLIP FOR THE ODD WOMAN
        AnimationClip oddClip = RandomPoses[Random.Range(0, RandomPoses.Count)];

        // PICK A RANDOM CLIP FOR ALL OTHER CLONES
        AnimationClip allClip = RandomPoses[Random.Range(0, RandomPoses.Count)];

        // PREVENT BOTH CLIPS FROM BEING THE SAME (IF POSSIBLE)
        while (allClip == oddClip && RandomPoses.Count > 1)
            allClip = RandomPoses[Random.Range(0, RandomPoses.Count)];

        // CLEAR ASSIGNED CLIPS FROM LAST ROUND
        AssignedClips.Clear();

        // ASSIGN ANIMATIONS TO EACH CLONE BASED ON WHETHER THEY ARE ODD OR NOT
        for (int i = 0; i < SpawnedClones.Count; i++)
        {
            if (i == newOddIndex)
            {
                // ASSIGN ODD CLIP
                AssignedClips.Add(oddClip);

                // SET THIS CLONE AS THE NEW ODD WOMAN
                OddWoman = SpawnedClones[i];

                // TAG FOR DETECTION PURPOSES
                OddWoman.tag = "OddOne";
            }
            else
            {
                // ASSIGN NORMAL CLIP FOR REST
                AssignedClips.Add(allClip);

                // ENSURE THEY ARE NOT TAGGED AS ODD
                SpawnedClones[i].tag = "Untagged";
            }
        }

        // RESET ALL CLONES TO THE DEFAULT ANIMATION
        ResetAllClonesToDefaultAnimation();
    }

    // ----------------------------------------------------------
    // RESET ALL CLONES TO DEFAULT ANIMATION STATE
    // ----------------------------------------------------------

    public void ResetAllClonesToDefaultAnimation()
    {
        // LOOP THROUGH EVERY CLONE
        foreach (GameObject clone in SpawnedClones)
        {
            // TRY TO GET ANIMATOR FROM CLONE
            Animator anim = clone.GetComponent<Animator>();

            // IF NOT ON ROOT, TRY PARENT
            if (anim == null)
                anim = clone.GetComponentInParent<Animator>();

            // IF ANIMATOR FOUND, PLAY THE DEFAULT ANIMATION
            if (anim != null)
            {
                anim.Play(DefaultAnimationStateName);
            }
        }
    }

    // ----------------------------------------------------------
    // RESTORE ORIGINAL COLOR OF A CLONE
    // ----------------------------------------------------------

    public void RestoreCloneOriginalColor(GameObject clone, int index)
    {
        // GET THE MAIN RENDERER
        SkinnedMeshRenderer rend = clone.transform.root.GetComponentInChildren<SkinnedMeshRenderer>();

        // IF RENDERER EXISTS AND INDEX IS VALID
        if (rend != null && index >= 0 && index < OriginalColors.Count)
        {
            // GET THE ORIGINAL COLOR AND SET MATERIAL BACK TO THAT EXACT COLOR
            Color originalColor = OriginalColors[index];
            rend.material.color = originalColor;
        }
    }

    // ----------------------------------------------------------
    // PLAY A CLONE’S ASSIGNED ANIMATION
    // ----------------------------------------------------------

    public void PlayCloneAnimation(GameObject clone)
    {
        // LOOP THROUGH EACH CLONE
        for (int i = 0; i < SpawnedClones.Count; i++)
        {
            // CHECK IF THIS CLONE OR ANY CHILD OF IT MATCHES THE TARGET
            if (SpawnedClones[i] == clone || clone.transform.IsChildOf(SpawnedClones[i].transform))
            {
                // TRY TO GET ANIMATOR
                Animator anim = clone.GetComponent<Animator>();

                // TRY PARENT IF NOT FOUND
                if (anim == null)
                    anim = clone.GetComponentInParent<Animator>();

                // IF ANIMATOR EXISTS, PLAY THE CLONE'S SPECIFIC CLIP
                if (anim != null)
                {
                    AnimationClip clipToPlay = AssignedClips[i];
                    anim.Play(clipToPlay.name, 0, 0f);
                }

                // STOP CHECKING
                return;
            }
        }
    }

    // ----------------------------------------------------------
    // FADE CLONE GRADUALLY (USED WHEN PLAYER USES UV)
    // ----------------------------------------------------------

    public IEnumerator FadeCloneGradually(GameObject clone, float duration)
    {
        // GET THE CLONE’S RENDERER
        SkinnedMeshRenderer rend = clone.transform.root.GetComponentInChildren<SkinnedMeshRenderer>();

        // IF NO RENDERER FOUND, STOP
        if (rend == null)
        {
            Debug.LogWarning("No SkinnedMeshRenderer found on clone!");
            yield break;
        }

        // GET THE MATERIAL
        Material mat = rend.material;

        // SAVE THE ORIGINAL COLOR
        Color originalColor = mat.color;

        // TIMER VALUE
        float elapsed = 0f;

        // LOOP UNTIL FADED
        while (elapsed < duration)
        {
            // LINEARLY LERP FROM ORIGINAL ALPHA TO 0 (TRANSPARENT)
            float alpha = Mathf.Lerp(originalColor.a, 0f, elapsed / duration);

            // APPLY NEW ALPHA
            Color c = originalColor;
            c.a = alpha;
            mat.color = c;

            // UPDATE TIME
            elapsed += Time.deltaTime;

            // WAIT A FRAME
            yield return null;
        }

        // ENSURE FULL TRANSPARENCY AT THE END
        Color finalColor = originalColor;
        finalColor.a = 0f;
        mat.color = finalColor;

        // GET THE ROOT OBJECT
        GameObject rootClone = clone.transform.root.gameObject;

        // CHECK IF THIS CLONE IS THE ODD ONE
        if (rootClone.CompareTag("OddOne"))
        {
            Debug.Log("OddOne found on root!");


            // PLAY FOUND SOUND
            PlayFoundOddOneSound();

            // INCREMENT SCORE
            FoundOddWoman++;

            // REMOVE TAG SO YOU DON'T COUNT IT AGAIN
            rootClone.tag = "Untagged";

            // GET THE INDEX OF THE CLONE
            int cloneIndex = SpawnedClones.IndexOf(rootClone);

            // RESTORE ORIGINAL COLOR IMMEDIATELY
            if (cloneIndex >= 0)
            {
                RestoreCloneOriginalColor(rootClone, cloneIndex);
            }

            // RESET TIMER
            TC.ResetTimer();

            // CHOOSE NEW ODD WOMAN FOR NEXT ROUND
            ChooseNextOddOne();
        }
        else
        {
            Debug.Log("Not OddOne on root");
        }

        // REMOVE THIS CLONE'S FADE COROUTINE FROM DICTIONARY
        if (fadeCoroutinesByClone.ContainsKey(clone))
        {
            fadeCoroutinesByClone.Remove(clone);
        }
    }


private void PlayFoundOddOneSound()
{
    if (AS != null && FoundTheOneSound != null)
    {
        AS.PlayOneShot(FoundTheOneSound);
    }
}


}
