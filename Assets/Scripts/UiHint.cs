using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UiHint : MonoBehaviour
{
    public Image FadeEffect;
    public GameObject Player, Woman;

    public float TriggerDistance = 5f; // distance to start the effect
    public float BlinkDuration = 0.5f; // time for fade in/out

    private bool isBlinking = false;

    public PlayerMovement PM;

    void Update()
    {
        if (Player == null || Woman == null || FadeEffect == null) return;

        float distance = Vector3.Distance(Player.transform.position, Woman.transform.position);

        if (distance <= TriggerDistance && !isBlinking && PM.GameStarted)
        {
            StartCoroutine(BlinkCoroutine());
        }
    }

    private IEnumerator BlinkCoroutine()
    {
        isBlinking = true;

        Color color = FadeEffect.color;

        // Fade in (alpha 0 -> 1)
        float elapsed = 0f;
        while (elapsed < BlinkDuration)
        {
            elapsed += Time.deltaTime;
            
            color.a = Mathf.Lerp(0f, 0.08f, elapsed / BlinkDuration);
            
            FadeEffect.color = color;
            
            yield return null;
        }

        color.a = 1f;
        FadeEffect.color = color;

        // Fade out (alpha 1 -> 0)
        elapsed = 0f;
        while (elapsed < BlinkDuration)
        {
            elapsed += Time.deltaTime;
           
            color.a = Mathf.Lerp(0.08f, 0f, elapsed / BlinkDuration);
            
            FadeEffect.color = color;
            
            yield return null;
        }

        color.a = 0f;
        FadeEffect.color = color;

        isBlinking = false;
    }
}

