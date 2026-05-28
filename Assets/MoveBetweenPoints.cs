using UnityEngine;
using DG.Tweening;

public class MoveBetweenPoints : MonoBehaviour
{
    [Header("Movement Points")]
    public Transform pointA;
    public Transform pointB;

    [Header("Movement Settings")]
    [Tooltip("Time it takes to move from A to B")]
    public float duration = 2f;
    public Ease easeType = Ease.InOutSine;
    public float startDelay = 0f;

    [Header("Loop Settings")]
    public bool loop = true;
    public LoopType loopType = LoopType.Yoyo; // Yoyo = ida y vuelta, Restart = reinicia
    public int loopCount = -1; // -1 = infinito

    [Header("Debug")]
    public bool playOnStart = true;

    private Tween moveTween;

    private void Start()
    {
        if (playOnStart)
            StartMovement();
    }

    public void StartMovement()
    {
        if (pointA == null || pointB == null)
        {
            Debug.LogError("Assign PointA and PointB in the inspector!");
            return;
        }

        // Por si ya había un tween en curso
        moveTween?.Kill();

        // Seteamos en el punto inicial
        transform.position = pointA.position;

        // Creamos el tween
        moveTween = transform.DOMove(pointB.position, duration)
            .SetEase(easeType)
            .SetDelay(startDelay);

        if (loop)
            moveTween.SetLoops(loopCount, loopType);
    }

    public void StopMovement()
    {
        moveTween?.Kill();
    }

    private void OnDestroy()
    {
        moveTween?.Kill();
    }
}
