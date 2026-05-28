using UnityEngine;
using System.Collections;
using TMPro;

public class AnimationUtils : MonoBehaviour
{
    private UIManager um;
    private GameManager gm;
    private PlayerController pc;

    [Header("Controladores de Diálogo")]
    public DialogueController[] dialogControllers;

    void Start()
    {
        um = UIManager.Instance;
        gm = GameManager.Instance;
        pc = PlayerController.Instance;
    }

    public void ShowUI()
    {
        if (um != null)
            um.ShowUI();
    }

    public void HideUI()
    {
        if (um != null)
            um.HideUI();
    }

    public void ShowBG(int instant)
    {
        if (gm != null)
        {
            if (instant == 1)
                gm.levelSwitchAnimator.SetTrigger("InstantShowBG");
            else
                gm.levelSwitchAnimator.SetTrigger("ShowBG");
        }
    }

    public void HideBG(int instant)
    {
        if (gm != null)
        {
            if (instant == 1)
                gm.levelSwitchAnimator.SetTrigger("InstantHideBG");
            else
                gm.levelSwitchAnimator.SetTrigger("HideBG");
        }

    }

    /// <summary>
    /// Llama al diálogo de un controlador específico usando su índice en el arreglo.
    /// </summary>
    /// <param name="index">Índice del controlador en el arreglo</param>
    /// <param name="message">Mensaje a mostrar</param>
    public void ShowDialogAt(int index, string message)
    {
        if (index < 0 || index >= dialogControllers.Length)
        {
            Debug.LogWarning("Índice de diálogo fuera de rango.");
            return;
        }

        if (dialogControllers[index] != null)
            dialogControllers[index].ShowDialogue(message);
    }

    public void ShowDialog(int index){
        dialogControllers[index].ShowDialogue();
    }
}
