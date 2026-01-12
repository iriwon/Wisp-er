using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 획득 시 이벤트를 발생시키는 열쇠 아이템 (위습)
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class KeyItem : MonoBehaviour
{
    [Header("이벤트")]
    [Tooltip("열쇠 획득 시 발생")]
    public UnityEvent OnKeyCollected;

    [Header("효과")]
    public GameObject collectEffectPrefab;
    public AudioClip collectSound;

    [Header("자동 연결 설정")]
    [Tooltip("연결할 문(KeyCollector)의 Group ID")]
    public string targetGroupID = "Door1";

    private bool isCollected = false;
    private KeyCollector targetCollector;

    void Start()
    {
        // 1. Group ID로 KeyCollector 자동 검색
        if (!string.IsNullOrEmpty(targetGroupID))
        {
            // 모든 KeyCollector를 찾아서 ID 일치 확인 및 거리 기반 선택
            var collectors = FindObjectsByType<KeyCollector>(FindObjectsSortMode.None);
            float minDistance = float.MaxValue;

            foreach (var col in collectors)
            {
                if (col.groupID == targetGroupID)
                {
                    float dist = Vector3.Distance(transform.position, col.transform.position);
                    if (dist < minDistance)
                    {
                        minDistance = dist;
                        targetCollector = col;
                    }
                }
            }

            if (targetCollector != null)
            {
                Debug.Log($"KeyItem({name}) -> 자동 연결됨: {targetCollector.name} (거리: {minDistance:F1})");
            }
            else
            {
                Debug.LogWarning($"KeyItem({name}): ID '{targetGroupID}'를 가진 KeyCollector를 찾을 수 없습니다.");
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected) return;

        if (other.CompareTag("Player"))
        {
            Collect();
        }
    }

    private void Collect()
    {
        isCollected = true;

        Debug.Log($"열쇠({name}) 획득!");
        
        // 자동 연결된 문 열기
        if (targetCollector != null)
        {
            targetCollector.AddKey();
        }

        // 수동 이벤트 발생 (필요 시)
        OnKeyCollected?.Invoke();

        // 효과 재생
        if (collectEffectPrefab != null)
        {
            Instantiate(collectEffectPrefab, transform.position, Quaternion.identity);
        }

        // 사운드 재생 (AudioSource를 임시로 생성하거나 GameManager 등 활용)
        if (collectSound != null)
        {
            AudioSource.PlayClipAtPoint(collectSound, transform.position);
        }

        // 오브젝트 제거
        Destroy(gameObject);
    }
}
