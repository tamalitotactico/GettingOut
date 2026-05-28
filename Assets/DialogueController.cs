using System.Collections;
using TMPro;
using UnityEngine;

public class DialogueController : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI dialogueText;

    [Header("Typing Settings")]
    public float typingSpeed = 0.05f;
    public float commaPause = 0.25f;

    [Header("Audio (optional)")]
    public bool playTypingSound = true;
    public AudioClip typingSFX;

    [Header("Default")]
    [TextArea]
    public string defaultDialogue = "Haha it doesn't work.";

    [Header("Timing")]
    [Tooltip("Delay before starting typing. Set 0 for no delay.")]
    public float startDelay = 0f;

    [Tooltip("Time the text stays visible before disappearing. Set 0 or less to never disappear.")]
    public float visibleDuration = 0f;

    public CanvasGroup canvasGroup;

    public enum DisappearanceType
    {
        None,
        FadeOut,
        ReverseTyping,
    }

    [Header("Disappearance Settings")]
    public DisappearanceType disappearanceType = DisappearanceType.None;

    public float fadeDuration = 0.5f; // For fade out
    public float eraseSpeed = 0.03f; // For reverse typing

    private Coroutine typingCoroutine;
    private Coroutine disappearanceCoroutine;
    private Coroutine alphaGroupCoroutine;

    private void StopAllCoroutinesSafe()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);
        if (disappearanceCoroutine != null)
            StopCoroutine(disappearanceCoroutine);
        if (alphaGroupCoroutine != null)
            StopCoroutine(alphaGroupCoroutine);

        typingCoroutine = null;
        disappearanceCoroutine = null;
        alphaGroupCoroutine = null;
    }

    public void ShowDialogue(string text)
    {
        StopAllCoroutinesSafe();

        // Ahora sí resetear
        canvasGroup.alpha = 1f;
        dialogueText.text = "";
        dialogueText.color = Color.white;

        typingCoroutine = StartCoroutine(TypeSentence(text));
    }

    public void ShowDialoguePersistent(string text)
    {
        StopAllCoroutinesSafe();

        canvasGroup.alpha = 1f;
        dialogueText.text = "";
        dialogueText.color = Color.white;

        typingCoroutine = StartCoroutine(TypeSentencePersistent(text));
    }

    public void ShowDialogue()
    {
        ShowDialogue(defaultDialogue);
    }

    private IEnumerator TypeSentence(string sentence)
    {
        dialogueText.text = "";

        if (string.IsNullOrEmpty(sentence))
            yield break;

        // Primer carácter inmediato
        dialogueText.text += sentence[0];

        if (
            playTypingSound
            && typingSFX != null
            && AudioManager.Instance != null
            && sentence[0] != ' '
        )
            AudioManager.Instance.PlaySFX(typingSFX);

        // Ahora sí aplicar startDelay
        if (startDelay > 0f)
            yield return new WaitForSeconds(startDelay);

        // El resto normalmente
        for (int i = 1; i < sentence.Length; i++)
        {
            char letter = sentence[i];
            dialogueText.text += letter;

            if (
                playTypingSound
                && typingSFX != null
                && AudioManager.Instance != null
                && letter != ' '
            )
                AudioManager.Instance.PlaySFX(typingSFX);

            if (letter == ',')
                yield return new WaitForSeconds(commaPause);
            else
                yield return new WaitForSeconds(typingSpeed);
        }

        typingCoroutine = null;

        if (visibleDuration > 0 && disappearanceType != DisappearanceType.None)
            disappearanceCoroutine = StartCoroutine(HandleDisappearance());
    }

    private IEnumerator TypeSentencePersistent(string sentence)
    {
        dialogueText.text = "";

        // Espera opcional
        if (startDelay > 0f)
            yield return new WaitForSeconds(startDelay);

        foreach (char letter in sentence)
        {
            dialogueText.text += letter;

            if (
                playTypingSound
                && typingSFX != null
                && AudioManager.Instance != null
                && letter != ' '
            )
                AudioManager.Instance.PlaySFX(typingSFX);

            if (letter == ',')
                yield return new WaitForSeconds(commaPause);
            else
                yield return new WaitForSeconds(typingSpeed);
        }

        typingCoroutine = null;
    }

    private IEnumerator HandleDisappearance()
    {
        yield return new WaitForSeconds(visibleDuration);

        switch (disappearanceType)
        {
            case DisappearanceType.FadeOut:
                yield return StartCoroutine(FadeOutText());
                break;

            case DisappearanceType.ReverseTyping:
                yield return StartCoroutine(ReverseTypeText());
                break;
        }
    }

    private IEnumerator FadeOutText()
    {
        Color originalColor = dialogueText.color;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            dialogueText.color = new Color(
                originalColor.r,
                originalColor.g,
                originalColor.b,
                alpha
            );
            elapsed += Time.deltaTime;
            yield return null;
        }

        dialogueText.text = "";
        dialogueText.color = originalColor; // Reset color
    }

    private IEnumerator ReverseTypeText()
    {
        string text = dialogueText.text;

        for (int i = text.Length - 1; i >= 0; i--)
        {
            dialogueText.text = text.Substring(0, i);

            if (playTypingSound && typingSFX != null)
                AudioManager.Instance.PlaySFX(typingSFX);

            yield return new WaitForSeconds(eraseSpeed);
        }

        dialogueText.text = "";
    }

    public void ClearDialogue()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);
        if (disappearanceCoroutine != null)
            StopCoroutine(disappearanceCoroutine);

        dialogueText.text = "";
    }

    public bool IsTyping()
    {
        return typingCoroutine != null;
    }

    private IEnumerator FadeCanvasOut()
    {
        StopAllCoroutinesSafe();
        float startAlpha = canvasGroup.alpha;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, elapsed / fadeDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        canvasGroup.alpha = 0f;
        dialogueText.text = "";
    }

    // Nueva función pública para que otros scripts la llamen
    public void FadeOutCanvas()
    {
        alphaGroupCoroutine = StartCoroutine(FadeCanvasOut());
    }
}
