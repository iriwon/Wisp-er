using UnityEngine;

/// <summary>
/// 함정(Trap) 오브젝트에 부착하는 스크립트
/// 플레이어와 충돌 시 사망 처리를 발생시킵니다.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class Trap : MonoBehaviour
{
    [Header("설정")]
    [Tooltip("트리거 사용 여부 (false = 물리 충돌)")]
    public bool useTrigger = true;

    [Tooltip("사망 효과음")]
    public AudioClip deathSound;

    [Tooltip("파티클 효과 (옵션)")]
    public ParticleSystem deathParticle;

    void Awake()
    {
        // Collider 설정
        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = useTrigger;

        // 태그 설정
        if (!CompareTag("Trap"))
        {
            gameObject.tag = "Trap";
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!useTrigger) return;

        if (other.CompareTag("Player"))
        {
            TriggerDeath(other.gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (useTrigger) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            TriggerDeath(collision.gameObject);
        }
    }

    /// <summary>
    /// 플레이어 사망 처리 발생
    /// </summary>
    private void TriggerDeath(GameObject player)
    {
        // 효과음 재생
        if (deathSound != null)
        {
            AudioSource.PlayClipAtPoint(deathSound, transform.position);
        }

        // 파티클 효과
        if (deathParticle != null)
        {
            Instantiate(deathParticle, player.transform.position, Quaternion.identity);
        }

        // 플레이어 사망 처리
        PlayerController playerController = player.GetComponent<PlayerController>();
        if (playerController != null)
        {
            playerController.DieByTrap();
        }
    }

    // 에디터에서 Trap 영역 시각화
    void OnDrawGizmos()
    {
        Gizmos.color = new Color(1f, 0f, 0f, 0.3f);

        BoxCollider2D box = GetComponent<BoxCollider2D>();
        if (box != null)
        {
            Gizmos.DrawCube(transform.position + (Vector3)box.offset, box.size);
        }

        CircleCollider2D circle = GetComponent<CircleCollider2D>();
        if (circle != null)
        {
            Gizmos.DrawSphere(transform.position + (Vector3)circle.offset, circle.radius);
        }
    }
}
