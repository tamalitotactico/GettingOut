using UnityEngine;

public class LevelPosition : MonoBehaviour
{
    [SerializeField]
    private Transform startPoint;

    [SerializeField]
    private Transform checkpointPoint;

    [SerializeField]
    private Transform endPoint;

    [SerializeField]
    private Transform nextLevelPoint;

    public Vector3 StartPosition => startPoint != null ? startPoint.position : Vector3.zero;
    public Vector3? CheckpointPosition =>
        checkpointPoint != null ? checkpointPoint.position : (Vector3?)null;
    public Vector3 EndPosition => endPoint != null ? endPoint.position : Vector3.zero;
    public Vector3 NextLevelPosition =>
        nextLevelPoint != null ? nextLevelPoint.position : Vector3.zero;
}
