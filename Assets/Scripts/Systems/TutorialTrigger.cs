using UnityEngine;
using TMPro;

/// <summary>
/// 튜토리얼 트리거 영역
/// 플레이어가 닿으면 지정된 튜토리얼 텍스트를 표시
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class TutorialTrigger : MonoBehaviour
{
    [Header("튜토리얼 설정")]
    [Tooltip("표시할 TextMeshPro 텍스트 (Canvas 하위의 Tutorial 오브젝트)")]
    public TextMeshProUGUI tutorialText;

    [Tooltip("한 번만 표시 (false면 다시 닿을 때마다 표시)")]
    public bool showOnce = true;

    [Tooltip("커스텀 표시 시간 (0이면 TutorialManager 기본값 사용)")]
    public float customDisplayDuration = 0f;

    private bool hasShown = false;
    private Collider2D triggerCollider;

    void Awake()
    {
        triggerCollider = GetComponent<Collider2D>();
        triggerCollider.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        // 이미 표시했고, 한 번만 표시 옵션이면 무시
        if (showOnce && hasShown) return;

        // 플레이어 상태 확인
        PlayerController player = other.GetComponent<PlayerController>();
        
        // 움직일 수 없는 상태라면(예: 스테이지 시작 배너 중) 대기
        if (player != null && !player.IsMoveable)
        {
            StartCoroutine(WaitAndShow(player));
        }
        else
        {
            ShowTutorial();
        }
    }

    private System.Collections.IEnumerator WaitAndShow(PlayerController player)
    {
        // 플레이어가 움직일 수 있을 때까지 대기
        while (player != null && !player.IsMoveable)
        {
            yield return null;
        }

        // 이미 표시되었으면 스킵 (Coroutine 도중에 다른 트리거로 표시됐을 수도 있으므로)
        if (showOnce && hasShown) yield break;

        ShowTutorial();
    }

    private void ShowTutorial()
    {
        hasShown = true;

        if (TutorialManager.Instance != null && tutorialText != null)
        {
            if (customDisplayDuration > 0f)
            {
                TutorialManager.Instance.ShowTutorial(tutorialText, customDisplayDuration);
            }
            else
            {
                TutorialManager.Instance.ShowTutorial(tutorialText);
            }
        }
        else
        {
            Debug.LogWarning("TutorialTrigger: TutorialManager 또는 tutorialText가 설정되지 않았습니다.");
        }
    }

    /// <summary>
    /// 트리거 상태 리셋 (스테이지 재시작 시 호출)
    /// </summary>
    public void ResetTrigger()
    {
        hasShown = false;
    }

    // 에디터에서 트리거 영역 시각화
    void OnDrawGizmos()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col is BoxCollider2D box)
        {
            Gizmos.color = new Color(0f, 0.5f, 1f, 0.3f);
            Gizmos.DrawCube(transform.position + (Vector3)box.offset, box.size);
            
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(transform.position + (Vector3)box.offset, box.size);
        }
        else if (col is CircleCollider2D circle)
        {
            Gizmos.color = new Color(0f, 0.5f, 1f, 0.3f);
            Gizmos.DrawSphere(transform.position + (Vector3)(Vector2.one * circle.offset), circle.radius);
        }

        // 텍스트 연결 표시
        if (tutorialText != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, tutorialText.transform.position);
        }
    }
}
