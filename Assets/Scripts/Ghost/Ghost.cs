using UnityEngine;

/// <summary>
/// 잔상(Ghost) 오브젝트의 시각적 연출과 물리 속성을 제어하는 스크립트
/// </summary>
public class Ghost : MonoBehaviour
{
    [Header("시각 설정")]
    [Tooltip("잔상의 투명도 (0~1)")]
    [Range(0f, 1f)]
    public float ghostAlpha = 0.5f;

    [Tooltip("잔상의 네온 컬러")]
    public Color ghostColor = new Color(0.5f, 0.8f, 1f, 1f); // 기본: 시안 네온

    [Header("페이드 인 효과")]
    [Tooltip("페이드 인 시간")]
    public float fadeInDuration = 0.5f;

    private SpriteRenderer[] allSpriteRenderers;
    private Collider2D[] allColliders;
    private bool isFadingOut = false;

    private SpriteRenderer spriteRenderer;
    private BoxCollider2D boxCollider;
    private float fadeTimer = 0f;

    void Awake()
    {
        // 컴포넌트 가져오기 (자식 포함)
        allSpriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        allColliders = GetComponentsInChildren<Collider2D>();

        // 메인 스프라이트 렌더러 (없으면 추가)
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            // 리스트 갱신
            allSpriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        }

        // 초기 설정
        SetupGhost();
    }

    void Start()
    {
        // 페이드 인 시작을 위해 알파값 0으로 초기화
        if (fadeInDuration > 0)
        {
            SetAlpha(0f);
        }
    }

    void Update()
    {
        if (isFadingOut) return;

        // 페이드 인 효과
        if (fadeTimer < fadeInDuration)
        {
            fadeTimer += Time.deltaTime;
            float t = Mathf.Clamp01(fadeTimer / fadeInDuration);
            
            float currentAlpha = Mathf.Lerp(0f, ghostAlpha, t);
            SetAlpha(currentAlpha);
        }
    }

    private void SetAlpha(float alpha)
    {
        if (allSpriteRenderers != null)
        {
            foreach (var sr in allSpriteRenderers)
            {
                if (sr != null)
                {
                    Color c = sr.color;
                    c.a = alpha;
                    sr.color = c;
                }
            }
        }
    }

    /// <summary>
    /// 잔상의 초기 설정
    /// </summary>
    private void SetupGhost()
    {
        // 스프라이트 색상 및 투명도 설정
        SetAlpha(ghostAlpha);
        if (allSpriteRenderers != null)
        {
            foreach (var sr in allSpriteRenderers)
            {
                if (sr != null)
                {
                    Color c = ghostColor;
                    c.a = ghostAlpha;
                    sr.color = c;
                }
            }
        }

        // 정적 물리 상태로 설정 (Kinematic)
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }
        rb.bodyType = RigidbodyType2D.Static;

        // 콜라이더 활성화 (플랫폼으로 사용) - 초기에는 켜둠
        if (allColliders != null)
        {
            foreach (var col in allColliders)
            {
                col.isTrigger = false;
            }
        }
        else if (boxCollider != null)
        {
            boxCollider.isTrigger = false;
        }

        // 레이어 설정 (Ghost 레이어가 있으면 사용)
        int ghostLayer = LayerMask.NameToLayer("Ghost");
        if (ghostLayer != -1)
        {
            gameObject.layer = ghostLayer;
        }

        // 태그 설정
        gameObject.tag = "Ghost";
    }

    /// <summary>
    /// 잔상 색상을 동적으로 변경
    /// </summary>
    public void SetGhostColor(Color newColor)
    {
        ghostColor = newColor;
        if (allSpriteRenderers != null)
        {
            foreach (var sr in allSpriteRenderers)
            {
                if (sr != null)
                {
                    Color c = newColor;
                    c.a = spriteRenderer != null ? spriteRenderer.color.a : ghostAlpha;
                    sr.color = c;
                }
            }
        }
    }

    /// <summary>
    /// 잔상이 파괴될 때 페이드 아웃 효과
    /// </summary>
    public void FadeOutAndDestroy(float duration = 0.5f)
    {
        isFadingOut = true;

        if (allColliders != null)
        {
            foreach (var col in allColliders)
            {
                col.enabled = false;
            }
        }

        StopAllCoroutines();
        StartCoroutine(FadeOutCoroutine(duration));
    }

    private System.Collections.IEnumerator FadeOutCoroutine(float duration)
    {
        // 현재 알파값 가져오기 (첫 번째 스프라이트 기준)
        float startAlpha = (spriteRenderer != null) ? spriteRenderer.color.a : ghostAlpha;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            float currentAlpha = Mathf.Lerp(startAlpha, 0f, t);
            SetAlpha(currentAlpha);

            yield return null;
        }

        SetAlpha(0f);
        Destroy(gameObject);
    }
}
