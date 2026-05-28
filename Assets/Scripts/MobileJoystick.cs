using UnityEngine;
using UnityEngine.EventSystems;

public class MobileJoystick : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    public RectTransform joystickBG;
    public RectTransform joystickHandle;

    [HideInInspector]
    public Vector2 inputDir;

    private float joystickRadius;

    private void Start()
    {
        joystickRadius = joystickBG.sizeDelta.x * 0.5f;
        joystickBG.gameObject.SetActive(false); // Ocultar al inicio
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // Posicionar el joystick donde se toca la pantalla
        Vector2 touchPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            (RectTransform)joystickBG.parent,
            eventData.position,
            eventData.pressEventCamera,
            out touchPos
        );

        joystickBG.anchoredPosition = touchPos;
        joystickBG.gameObject.SetActive(true);

        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 pos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            joystickBG,
            eventData.position,
            eventData.pressEventCamera,
            out pos
        );

        // Valor proporcional al radio, sin forzar a 1
        inputDir = pos / joystickRadius;
        float magnitude = Mathf.Clamp01(inputDir.magnitude); // 0 a 1
        inputDir = inputDir.normalized * magnitude; // Mantiene dirección y magnitud proporcional

        joystickHandle.anchoredPosition = inputDir * joystickRadius;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        inputDir = Vector2.zero;
        joystickHandle.anchoredPosition = Vector2.zero;
        joystickBG.gameObject.SetActive(false); // Ocultar joystick al soltar
    }

    public Vector2 GetInputDirection()
    {
        return inputDir;
    }
}
