using UnityEngine;

/// <summary>
/// 체크포인트 오브젝트에 부착하는 스크립트
/// 플레이어가 닿으면 해당 위치를 리스폰 포인트로 저장합니다.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class Checkpoint : MonoBehaviour
{
    [Header("활성화 연출")]
    [Tooltip("활성화 시 페이드 인 될 자식 오브젝트 (Check_Active)")]
    public GameObject activeVisual;

    [Tooltip("페이드 인 지속 시간")]
    public float fadeDuration = 0.5f;

    [Tooltip("활성화 효과음")]
    public AudioClip activateSound;

    [Header("상태")]
    public bool isActivated = false;

    private SpriteRenderer activeRenderer;
    private BoxCollider2D boxCollider;
    private Coroutine fadeCoroutine;

    void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();

        // 트리거로 설정
        boxCollider.isTrigger = true;

        // 태그 설정
        if (!CompareTag("Checkpoint"))
        {
            gameObject.tag = "Checkpoint";
        }

        // Check_Active 자동 찾기 (할당 안 됐을 경우)
        if (activeVisual == null)
        {
            Transform child = transform.Find("Check_Active");
            if (child != null)
            {
                activeVisual = child.gameObject;
            }
        }

        // 초기 상태: 비활성화 (알파값 0)
        if (activeVisual != null)
        {
            activeRenderer = activeVisual.GetComponent<SpriteRenderer>();
            if (activeRenderer != null)
            {
                Color c = activeRenderer.color;
                c.a = 0f;
                activeRenderer.color = c;
            }
            activeVisual.SetActive(true); // 오브젝트는 켜두고 알파만 0
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isActivated)
        {
            ActivateCheckpoint();
        }
    }

    /// <summary>
    /// 체크포인트 활성화
    /// </summary>
    public void ActivateCheckpoint()
    {
        isActivated = true;

        // 페이드 인 연출
        if (activeRenderer != null)
        {
            if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
            fadeCoroutine = StartCoroutine(FadeIn());
        }

        // CheckpointManager에 등록
        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.SetCheckpoint(transform);
        }

        // 효과음 재생
        if (activateSound != null)
        {
            AudioSource.PlayClipAtPoint(activateSound, transform.position);
        }

        Debug.Log($"체크포인트 활성화: {gameObject.name}");
    }

    private System.Collections.IEnumerator FadeIn()
    {
        float elapsed = 0f;
        Color color = activeRenderer.color;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            color.a = Mathf.Lerp(0f, 1f, elapsed / fadeDuration);
            activeRenderer.color = color;
            yield return null;
        }

        color.a = 1f;
        activeRenderer.color = color;
    }

    /// <summary>
    /// 체크포인트 비활성화 (다른 체크포인트가 활성화될 때 호출)
    /// </summary>
    public void DeactivateCheckpoint()
    {
        isActivated = false;

        // 페이드 아웃
        if (activeRenderer != null)
        {
            if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
            fadeCoroutine = StartCoroutine(FadeOut());
        }
    }

    private System.Collections.IEnumerator FadeOut()
    {
        float elapsed = 0f;
        Color color = activeRenderer.color;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            color.a = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            activeRenderer.color = color;
            yield return null;
        }

        color.a = 0f;
        activeRenderer.color = color;
    }

    // 에디터에서 체크포인트 위치 시각화
    void OnDrawGizmos()
    {
        Gizmos.color = isActivated ? Color.green : Color.yellow;
        Gizmos.DrawWireCube(transform.position, new Vector3(1f, 2f, 0f));
        
        // 리스폰 위치 표시
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.up * 0.5f);
    }
}
