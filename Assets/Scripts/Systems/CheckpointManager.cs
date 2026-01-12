using UnityEngine;

/// <summary>
/// 체크포인트를 관리하는 싱글톤 매니저
/// 플레이어의 리스폰 위치를 저장하고 반환합니다.
/// </summary>
public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance { get; private set; }

    [Header("초기 설정")]
    [Tooltip("게임 시작 시 기본 스폰 위치")]
    public Transform defaultSpawnPoint;

    [Tooltip("현재 활성화된 체크포인트")]
    public Transform currentCheckpoint;

    [Header("디버그")]
    [SerializeField] private Vector3 lastCheckpointPosition;

    void Awake()
    {
        // 싱글톤 패턴
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // 초기 체크포인트 설정
        if (currentCheckpoint != null)
        {
            lastCheckpointPosition = currentCheckpoint.position;
        }
        else if (defaultSpawnPoint != null)
        {
            lastCheckpointPosition = defaultSpawnPoint.position;
        }
        else
        {
            // 기본값: 원점
            lastCheckpointPosition = Vector3.zero;
            Debug.LogWarning("CheckpointManager: 기본 스폰 포인트가 설정되지 않았습니다.");
        }
    }

    /// <summary>
    /// 새로운 체크포인트를 활성화합니다.
    /// </summary>
    /// <param name="checkpoint">새 체크포인트의 Transform</param>
    public void SetCheckpoint(Transform checkpoint)
    {
        if (checkpoint == null) return;

        currentCheckpoint = checkpoint;
        lastCheckpointPosition = checkpoint.position;

        Debug.Log($"체크포인트 활성화: {checkpoint.name} at {lastCheckpointPosition}");
    }

    /// <summary>
    /// 체크포인트 위치를 Vector3로 직접 설정합니다.
    /// </summary>
    /// <param name="position">새 체크포인트 위치</param>
    public void SetCheckpointPosition(Vector3 position)
    {
        lastCheckpointPosition = position;
        Debug.Log($"체크포인트 위치 설정: {lastCheckpointPosition}");
    }

    /// <summary>
    /// 현재 리스폰 위치를 반환합니다.
    /// </summary>
    /// <returns>리스폰할 위치</returns>
    public Vector3 GetRespawnPosition()
    {
        return lastCheckpointPosition;
    }

    /// <summary>
    /// 체크포인트를 초기 상태로 리셋합니다.
    /// </summary>
    public void ResetToDefault()
    {
        if (defaultSpawnPoint != null)
        {
            currentCheckpoint = defaultSpawnPoint;
            lastCheckpointPosition = defaultSpawnPoint.position;
        }
        else
        {
            lastCheckpointPosition = Vector3.zero;
        }
    }
}
