using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 여러 개의 열쇠 획득 상태를 관리하는 수집기
/// KeyItem들의 이벤트(OnKeyCollected)를 이 스크립트의 AddKey()에 연결하여 사용합니다.
/// </summary>
public class KeyCollector : MonoBehaviour
{
    [Header("설정")]
    [Tooltip("열쇠 그룹 ID (KeyItem과 연결용)")]
    public string groupID = "Door1"; // 기본값

    [Tooltip("필요한 총 열쇠 개수")]
    public int requiredKeys = 3;

    [Tooltip("현재 수집한 열쇠 개수 (디버깅용, 수정 X)")]
    public int currentKeys = 0;



    [Tooltip("열쇠를 하나 획득할 때마다 발생 (UI 업데이트용)\n인자: (현재 개수, 전체 개수)")]
    [System.Serializable]
    public class ProgressEvent : UnityEvent<int, int> { }
    public ProgressEvent OnProgressUpdated;

    private PuzzleDoor linkedDoor;

    void Awake()
    {
        // 1. 같은 오브젝트에 있는 PuzzleDoor 자동 찾기
        linkedDoor = GetComponent<PuzzleDoor>();
        
        // 2. 만약 없으면 자식 오브젝트에서도 찾아보기
        if (linkedDoor == null)
        {
            linkedDoor = GetComponentInChildren<PuzzleDoor>();
        }

        if (linkedDoor != null)
        {
            Debug.Log($"[KeyCollector] 문({linkedDoor.name})을 자동으로 찾았습니다. 열쇠 수집 시 자동으로 열립니다.");
        }
    }

    void Start()
    {
        // 시작 시 초기 상태 UI 업데이트 (선택 사항)
        // OnProgressUpdated?.Invoke(currentKeys, requiredKeys);
    }

    /// <summary>
    /// 열쇠 획득 시 호출 (KeyItem 이벤트 연결용)
    /// </summary>
    public void AddKey()
    {
        currentKeys++;
        
        Debug.Log($"[KeyCollector] 열쇠 획득! ({currentKeys}/{requiredKeys})");
        
        // 진행 상황 이벤트 (UI 등)
        OnProgressUpdated?.Invoke(currentKeys, requiredKeys);

        // 목표 달성 체크
        if (currentKeys >= requiredKeys)
        {
            Debug.Log("[KeyCollector] 모든 열쇠 수집 완료!");
            
            // 자동 연결된 문 열기
            if (linkedDoor != null)
            {
                linkedDoor.Open();
            }


        }
    }

    /// <summary>
    /// 수집 상태 초기화 (필요 시)
    /// </summary>
    public void ResetKeys()
    {
        currentKeys = 0;
        OnProgressUpdated?.Invoke(currentKeys, requiredKeys);
    }
}
