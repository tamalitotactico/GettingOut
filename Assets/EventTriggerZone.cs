using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

public class EventTriggerZone : MonoBehaviour
{
    [Header("Trigger Settings")]
    public bool triggerOnce = true;
    private bool alreadyTriggered = false;

    [Header("Activate Objects")]
    public GameObject[] objectsToActivate;

    [Header("Deactivate Objects")]
    public GameObject[] objectsToDeactivate;

    [Header("Audio Sources to Play")]
    public AudioSource[] audios;

    [Header("Animator to Play")]
    public Animator animator;
    public string animationName;

    [Header("Custom Events")]
    public UnityEvent extraEvents;

    [Header("Dialogue")]
    public DialogueController dialogueToActivate;

    [Header("Renderer Color Change")]
    public Renderer targetRenderer;
    public Color targetColor = Color.white;
    public bool changeImmediate = true;
    public float lerpDuration = 1f;
    private Coroutine colorCoroutine;

    [Header("Volume to Change")]
    public Volume volume;
    [Range(0f, 1f)] public float targetWeight = 1f;
    public bool changeVolumeImmediate = false;
    public float volumeLerpDuration = 1f;
    private Coroutine volumeCoroutine;

    [Header("Particle Systems")]
    public ParticleSystem[] particleSystems;
    public float particleDelay = 0f; // segundos de espera antes de reproducirlos todos

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || (triggerOnce && alreadyTriggered))
            return;

        ExecuteEvents();
        alreadyTriggered = true;
    }

    public void ExecuteEvents()
    {
        // Activate objects
        foreach (var go in objectsToActivate)
            if (go != null)
                go.SetActive(true);

        // Deactivate objects
        foreach (var go in objectsToDeactivate)
            if (go != null)
                go.SetActive(false);

        // Play audios
        foreach (var audio in audios)
            if (audio != null)
                audio.Play();

        // Show dialogue if assigned
        if (dialogueToActivate != null)
            dialogueToActivate.ShowDialogue();

        // Play animator
        if (animator != null)
            animator.SetTrigger(animationName);

        // Change renderer color
        if (targetRenderer != null)
        {
            if (changeImmediate)
            {
                targetRenderer.material.color = targetColor;
            }
            else
            {
                if (colorCoroutine != null)
                    StopCoroutine(colorCoroutine);
                colorCoroutine = StartCoroutine(
                    LerpColorCoroutine(targetRenderer, targetColor, lerpDuration)
                );
            }
        }

        // Change volume weight
        if (volume != null)
        {
            if (changeVolumeImmediate)
            {
                volume.weight = targetWeight;
            }
            else
            {
                if (volumeCoroutine != null)
                    StopCoroutine(volumeCoroutine);
                volumeCoroutine = StartCoroutine(
                    LerpVolumeCoroutine(volume, targetWeight, volumeLerpDuration)
                );
            }
        }

        // Play particles (with delay)
        if (particleSystems != null && particleSystems.Length > 0)
        {
            StartCoroutine(PlayParticlesWithDelay(particleDelay));
        }

        // Invoke extra UnityEvents
        extraEvents?.Invoke();
    }

    private System.Collections.IEnumerator LerpColorCoroutine(Renderer rend, Color newColor, float duration)
    {
        Color startColor = rend.material.color;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            rend.material.color = Color.Lerp(startColor, newColor, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        rend.material.color = newColor;
    }

    private System.Collections.IEnumerator LerpVolumeCoroutine(Volume vol, float newWeight, float duration)
    {
        float startWeight = vol.weight;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            vol.weight = Mathf.Lerp(startWeight, newWeight, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        vol.weight = newWeight;
    }

    private System.Collections.IEnumerator PlayParticlesWithDelay(float delay)
    {
        if (delay > 0f)
            yield return new WaitForSeconds(delay);

        foreach (var ps in particleSystems)
        {
            if (ps != null)
                ps.Play();
        }
    }
}
