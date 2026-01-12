using UnityEngine;

/// <summary>
/// 스테이지 클리어 존
/// 플레이어가 닿으면 다음 스테이지 또는 다음 월드로 이동
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class StageClearZone : MonoBehaviour
{
    [Header("전환 설정")]
    [Tooltip("다음 월드(씬)로 이동할지 여부")]
    public bool goToNextWorld = false;

    [Tooltip("다음 월드 씬 이름 (goToNextWorld가 true일 때)")]
    public string nextWorldSceneName = "";

    [Header("효과")]
    [Tooltip("클리어 효과음")]
    public AudioClip clearSound;

    [Tooltip("클리어 파티클")]
    public ParticleSystem clearParticle;

    private BoxCollider2D boxCollider;
    private bool isTriggered = false;

    void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        boxCollider.isTrigger = true;

        // 태그 설정
        gameObject.tag = "Finish";
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isTriggered) return;

        if (other.CompareTag("Player"))
        {
            isTriggered = true;
            OnStageClear();
        }
    }

    /// <summary>
    /// 스테이지 클리어 처리
    /// </summary>
    /// <summary>
    /// 스테이지 클리어 처리
    /// </summary>
    private void OnStageClear()
    {
        Debug.Log("스테이지 클리어!");
        StartCoroutine(ClearSequence());
    }

    private System.Collections.IEnumerator ClearSequence()
    {
        // 1. 플레이어 조작 비활성화 (선택 사항: 원한다면 PlayerController에서 처리)
        // 2. 효과음 재생
        if (clearSound != null)
        {
            AudioSource.PlayClipAtPoint(clearSound, transform.position);
        }

        // 3. 파티클 효과
        if (clearParticle != null)
        {
            Instantiate(clearParticle, transform.position, Quaternion.identity);
        }

        // 4. 연출 대기 (1.5초)
        // 파티클을 충분히 감상할 시간을 줌
        yield return new WaitForSeconds(0.5f);

        // 5. 전환 처리
        if (goToNextWorld)
        {
            GoToNextWorld();
        }
        else
        {
            GoToNextStage();
        }
    }

    /// <summary>
    /// 같은 월드 내 다음 스테이지로 이동
    /// </summary>
    private void GoToNextStage()
    {
        if (StageManager.Instance != null)
        {
            StageManager.Instance.GoToNextStage();
        }
        else
        {
            Debug.LogWarning("StageClearZone: StageManager를 찾을 수 없습니다.");
        }
    }

    /// <summary>
    /// 다음 월드(씬)로 이동
    /// </summary>
    private void GoToNextWorld()
    {
        if (SceneTransitionManager.Instance != null)
        {
            if (!string.IsNullOrEmpty(nextWorldSceneName))
            {
                SceneTransitionManager.Instance.LoadScene(nextWorldSceneName);
            }
            else
            {
                SceneTransitionManager.Instance.LoadNextWorld();
            }
        }
        else
        {
            Debug.LogWarning("StageClearZone: SceneTransitionManager를 찾을 수 없습니다.");
            // 폴백: 직접 씬 로드
            if (!string.IsNullOrEmpty(nextWorldSceneName))
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(nextWorldSceneName);
            }
        }
    }

    /// <summary>
    /// 리셋 (재시도 시)
    /// </summary>
    public void ResetZone()
    {
        isTriggered = false;
    }

    // 에디터에서 시각화
    void OnDrawGizmos()
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col != null)
        {
            Gizmos.color = new Color(0f, 1f, 0f, 0.3f);
            Gizmos.DrawCube(transform.position + (Vector3)col.offset, col.size);
            
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(transform.position + (Vector3)col.offset, col.size);
        }

        // 화살표로 다음 목적지 표시
        Gizmos.color = Color.yellow;
        Vector3 arrowStart = transform.position + Vector3.up;
        Vector3 arrowEnd = arrowStart + Vector3.right * 2f;
        Gizmos.DrawLine(arrowStart, arrowEnd);
        Gizmos.DrawLine(arrowEnd, arrowEnd + new Vector3(-0.5f, 0.3f, 0));
        Gizmos.DrawLine(arrowEnd, arrowEnd + new Vector3(-0.5f, -0.3f, 0));
    }
}
