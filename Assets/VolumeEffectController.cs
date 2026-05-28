using UnityEngine;
using UnityEngine.Rendering;
using System.Collections;

public class VolumeEffectController : MonoBehaviour
{
    [Header("Asignar el Volume a controlar")]
    public Volume targetVolume;

    [Header("Duraciones (segundos)")]
    public float fadeInDuration = 1.0f;
    public float fadeOutDuration = 1.0f;

    [Header("Valores de weight")]
    public float startWeight = 0f;
    public float endWeight = 1f;

    private Coroutine currentRoutine;

    /// <summary>
    /// Activa el efecto interpolando hacia endWeight.
    /// </summary>
    public void FadeIn()
    {
        if (currentRoutine != null) StopCoroutine(currentRoutine);
        currentRoutine = StartCoroutine(FadeRoutine(targetVolume.weight, endWeight, fadeInDuration));
    }

    /// <summary>
    /// Desactiva el efecto interpolando hacia startWeight.
    /// </summary>
    public void FadeOut()
    {
        if (currentRoutine != null) StopCoroutine(currentRoutine);
        currentRoutine = StartCoroutine(FadeRoutine(targetVolume.weight, startWeight, fadeOutDuration));
    }

    private IEnumerator FadeRoutine(float from, float to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            targetVolume.weight = Mathf.Lerp(from, to, t);
            yield return null;
        }
        targetVolume.weight = to;
    }
}
