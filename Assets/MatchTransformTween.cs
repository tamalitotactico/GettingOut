using UnityEngine;
using DG.Tweening;

public class MatchTransformTween : MonoBehaviour
{
    [Header("Target Transform")]
    public Transform target; // El objeto que vamos a igualar

    [Header("Tween Settings")]
    [Tooltip("Tiempo para igualar posición, rotación y escala")]
    public float duration = 2f;
    public Ease easeType = Ease.InOutSine;
    public float startDelay = 0f;

    [Header("Loop Settings")]
    public bool loop = true;
    public LoopType loopType = LoopType.Yoyo;
    public int loopCount = -1; // -1 = infinito

    [Header("What to Match")]
    public bool matchPosition = true;
    public bool matchRotation = true;
    public bool matchScale = true;

    [Header("Debug")]
    public bool playOnStart = true;

    private Sequence matchSequence;

    private void Start()
    {
        if (playOnStart)
            StartMatching();
    }

    public void StartMatching()
    {
        if (target == null)
        {
            Debug.LogError("Assign a Target Transform in the inspector!");
            return;
        }

        matchSequence?.Kill();

        // Creamos la secuencia
        matchSequence = DOTween.Sequence();

        if (matchPosition)
            matchSequence.Join(transform.DOMove(target.position, duration));

        if (matchRotation)
            matchSequence.Join(transform.DORotate(target.rotation.eulerAngles, duration));

        if (matchScale)
            matchSequence.Join(transform.DOScale(target.localScale, duration));

        matchSequence
            .SetEase(easeType)
            .SetDelay(startDelay);

        if (loop)
            matchSequence.SetLoops(loopCount, loopType);
    }

    public void StopMatching()
    {
        matchSequence?.Kill();
    }

    private void OnDestroy()
    {
        matchSequence?.Kill();
    }
}
