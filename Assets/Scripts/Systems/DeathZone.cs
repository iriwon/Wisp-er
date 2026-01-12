using UnityEngine;

/// <summary>
/// 낙사 영역을 감지하는 스크립트
/// 맵 아래에 배치하여 플레이어가 떨어졌을 때 사망 처리합니다.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class DeathZone : MonoBehaviour
{
    [Header("설정")]
    [Tooltip("플레이어 태그 (기본: Player)")]
    public string playerTag = "Player";

    [Tooltip("사망 시 효과음 (옵션)")]
    public AudioClip deathSound;

    private BoxCollider2D boxCollider;
    private AudioSource audioSource;

    void Awake()
    {
        // 콜라이더 설정
        boxCollider = GetComponent<BoxCollider2D>();
        boxCollider.isTrigger = true;

        // AudioSource 추가 (효과음용)
        if (deathSound != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // 플레이어 체크
        if (other.CompareTag(playerTag))
        {
            // PlayerController에서 사망 처리
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                // 효과음 재생
                if (deathSound != null && audioSource != null)
                {
                    audioSource.PlayOneShot(deathSound);
                }

                player.DieByFall(); // 낙사 = 유령 점프 시스템 적용
            }
            else
            {
                // PlayerController가 없으면 ControlManager 체크 (하위 호환)
                Debug.LogWarning("DeathZone: PlayerController를 찾을 수 없습니다. 수동 리스폰이 필요합니다.");
            }
        }
    }

    // 에디터에서 시각적으로 영역 표시
    void OnDrawGizmos()
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col != null)
        {
            Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
            Gizmos.DrawCube(transform.position + (Vector3)col.offset, col.size);
            
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(transform.position + (Vector3)col.offset, col.size);
        }
    }
}
