using System.Collections;
using UnityEngine;

public class DialogueSequence : MonoBehaviour
{
    [Header("Referencias")]
    public DialogueController dialogueController; 

    [Header("Diálogos")]
    [TextArea] public string[] dialogues;  
    public float timeBetweenDialogues = 1f; 

    private int currentIndex = 0;
    private bool isInside = false;
    private bool hasCompleted = false; // NUEVO: ya se mostró todo
    private Coroutine sequenceCoroutine;

    // Talking Animation
    public Animator animator;

    private void Update() {
        if (dialogueController.IsTyping()) {
            animator.SetBool("isTalking", true);
        } else {
            animator.SetBool("isTalking", false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        isInside = true;

        // Si ya completó: siempre mostrar SOLO el último de forma persistente.
        if (hasCompleted)
        {
            if (dialogues != null && dialogues.Length > 0)
            {
                dialogueController.ShowDialoguePersistent(dialogues[dialogues.Length - 1]);
            }
            return; // No iniciar la secuencia otra vez.
        }

        if (sequenceCoroutine == null)
            sequenceCoroutine = StartCoroutine(PlaySequence());
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        isInside = false;

        // Ocultar UI al salir (no altera el índice ni el estado de completado)
        dialogueController.FadeOutCanvas();

        if (sequenceCoroutine != null)
        {
            StopCoroutine(sequenceCoroutine);
            sequenceCoroutine = null;
        }

        // Importante: NO reseteamos currentIndex.
        // Así reanuda desde donde quedó.
    }

    private IEnumerator PlaySequence()
    {
        while (isInside && currentIndex < dialogues.Length)
        {
            bool isLast = (currentIndex == dialogues.Length - 1);

            if (isLast)
            {
                // Último: mostrarlo de forma persistente y marcar completado.
                dialogueController.ShowDialoguePersistent(dialogues[currentIndex]);

                // esperar a que termine de escribir
                while (dialogueController.IsTyping())
                    yield return null;

                hasCompleted = true;
                // Mantener currentIndex apuntando al último (no ++).
                break;
            }
            else
            {
                dialogueController.ShowDialogue(dialogues[currentIndex]);

                // esperar a que termine de escribir
                while (dialogueController.IsTyping())
                    yield return null;

                if (!isInside) break; // por si salió justo al terminar de escribir

                // esperar extra entre diálogos
                float t = 0f;
                while (t < timeBetweenDialogues)
                {
                    if (!isInside) break; // si sale durante la espera, no avanzar índice
                    t += Time.deltaTime;
                    yield return null;
                }
                if (!isInside) break;

                currentIndex++; // avanzar al siguiente solo si siguió dentro
            }
        }

        sequenceCoroutine = null;
    }
}
