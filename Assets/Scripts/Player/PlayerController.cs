using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 플레이어 컨트롤러 - 이동, 점프, 사망/리스폰 처리
/// 유령 점프 시스템 + 수동 잔상 생성 기능 포함
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))] // BoxCollider2D 또는 CapsuleCollider2D 모두 가능
public class PlayerController : MonoBehaviour
{
    [Header("이동 설정")]
    [Tooltip("캐릭터의 이동 속도")]
    public float moveSpeed = 5f;

    [Tooltip("점프 시 가해지는 힘의 크기")]
    public float jumpForce = 8f;

    [Tooltip("땅에 있을 때만 점프 허용")]
    public bool requireGroundedForJump = true; // true = 땅에서만 점프 가능

    [Header("지면 체크")]
    [Tooltip("지면 체크용 Transform")]
    public Transform groundCheck;

    [Tooltip("지면 체크 반경")]
    public float groundCheckRadius = 0.2f;

    [Tooltip("지면 레이어")]
    public LayerMask groundLayer;

    [Header("사망 설정")]
    [Tooltip("무적 시간 (리스폰 후)")]
    public float invincibilityDuration = 1f;

    [Tooltip("사망 후 페이드 효과")]
    public bool enableDeathFade = true;

    [Header("유령 점프 시스템")]
    [Tooltip("위치 기록 시간 (초)")]
    public float positionHistoryDuration = 2f;

    [Tooltip("위치 기록 간격 (초)")]
    public float positionRecordInterval = 0.05f;

    [Tooltip("낙사 시 몇 초 전 위치에 잔상 생성")]
    public float ghostPositionDelay = 0.5f;

    [Tooltip("점프 정점 사용 여부 (true: 점프 정점 사용, false: N초 전 위치 사용)")]
    public bool useJumpApex = true;

    [Header("수동 잔상 생성")]
    [Tooltip("수동 잔상 생성 키")]
    public KeyCode manualGhostKey = KeyCode.LeftShift;

    [Tooltip("수동 잔상 생성 쿨다운 (초)")]
    public float manualGhostCooldown = 0.5f;

    [Header("수동 잔상 삭제")]
    [Tooltip("수동 잔상 삭제 키 (가장 오래된 잔상부터 제거)")]
    public KeyCode removeGhostKey = KeyCode.F;

    [Header("애니메이션")]
    [Tooltip("플레이어 Animator")]
    public Animator animator;

    [Header("사운드")]
    [Tooltip("이동 사운드 (발소리)")]
    public AudioClip moveSound;

    [Tooltip("점프 사운드")]
    public AudioClip jumpSound;
    
    [Tooltip("이동 사운드 간격 (초)")]
    public float moveSoundInterval = 0.3f;

    [Tooltip("발소리 페이드 속도 (클수록 빨리 변함)")]
    public float soundFadeSpeed = 5f;

    [Header("이펙트")]
    [Tooltip("사망 시 재생할 파티클 이펙트")]
    public GameObject deathEffectPrefab;

    [Tooltip("리스폰 시 재생할 파티클 이펙트")]
    public GameObject respawnEffectPrefab;

    [Header("참조")]
    public GhostManager ghostManager;

    // 컴포넌트 캐시
    private Rigidbody2D rb;
    private SpriteRenderer[] childSpriteRenderers; // 하위 스프라이트 모두
    private Collider2D playerCollider;

    // 상태 변수
    private float originalScaleX;
    private bool isGrounded = false;
    private bool isDead = false;
    private bool canMove = true; // 이동 가능 여부
    private bool isInvincible = false;
    private float invincibilityTimer = 0f;
    private float manualGhostCooldownTimer = 0f;

    private float moveSoundTimer = 0f;
    private AudioSource audioSource; // 효과음용 (점프, 잔상 등)
    private AudioSource footstepSource; // 발소리 전용 (볼륨 조절용)

    // 유령 점프 시스템 - 위치 기록
    private Queue<PositionRecord> positionHistory = new Queue<PositionRecord>();
    private float positionRecordTimer = 0f;
    
    // 점프 정점 추적
    private Vector3 jumpApexPosition;
    private float highestYSinceGrounded = float.MinValue;
    private bool wasGroundedLastFrame = false;

    /// <summary>
    /// 위치 기록 구조체
    /// </summary>
    private struct PositionRecord
    {
        public Vector3 position;
        public float timestamp;

        public PositionRecord(Vector3 pos, float time)
        {
            position = pos;
            timestamp = time;
        }
    }

    void Awake()
    {
        // 컴포넌트 가져오기
        rb = GetComponent<Rigidbody2D>();
        childSpriteRenderers = GetComponentsInChildren<SpriteRenderer>(); // 하위 전체
        playerCollider = GetComponent<Collider2D>();
        
        // Animator 자동 찾기
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
        
        // AudioSource 추가 (효과음용)
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }

        // 발소리 전용 AudioSource 추가
        footstepSource = gameObject.AddComponent<AudioSource>();
        footstepSource.playOnAwake = false;
        footstepSource.loop = false; // 루프는 아님 (간격마다 재생하므로)
        footstepSource.volume = 0f; // 초기 볼륨 0
    }

    void Start()
    {
        // 시작 스케일 저장
        originalScaleX = Mathf.Abs(transform.localScale.x);

        // GhostManager 자동 찾기
        if (ghostManager == null)
        {
            ghostManager = FindFirstObjectByType<GhostManager>();
        }

        // 태그 설정
        if (!CompareTag("Player"))
        {
            gameObject.tag = "Player";
        }

        // 초기 점프 정점 위치
        jumpApexPosition = transform.position;
    }

    void Update()
    {
        if (isDead || !canMove) return;

        // 위치 기록 (유령 점프 시스템)
        RecordPosition();

        // 점프 정점 추적
        TrackJumpApex();

        // 무적 시간 처리
        HandleInvincibility();

        // 지면 체크
        CheckGround();

        // 점프 입력
        HandleJump();

        // 방향 전환
        HandleFlip();

        // 수동 잔상 생성 입력
        HandleManualGhost();

        // 수동 잔상 삭제 입력 (가장 오래된 잔상 제거)
        if (Input.GetKeyDown(removeGhostKey))
        {
            if (ghostManager != null && ghostManager.GetGhostCount() > 0)
            {
                ghostManager.RemoveOldestGhost();
                Debug.Log("수동으로 잔상 삭제!");
            }
        }

        // 애니메이션 처리
        HandleAnimation();

        // 쿨다운 타이머 업데이트
        if (manualGhostCooldownTimer > 0)
        {
            manualGhostCooldownTimer -= Time.deltaTime;
        }
    }

    void FixedUpdate()
    {
        if (isDead) return;

        // 이동 처리
        HandleMovement();
    }

    #region 유령 점프 시스템

    /// <summary>
    /// 플레이어 위치를 지속적으로 기록
    /// </summary>
    private void RecordPosition()
    {
        positionRecordTimer += Time.deltaTime;

        if (positionRecordTimer >= positionRecordInterval)
        {
            positionRecordTimer = 0f;

            // 새 위치 기록 추가
            positionHistory.Enqueue(new PositionRecord(transform.position, Time.time));

            // 오래된 기록 제거 (2초 이상 된 것)
            float cutoffTime = Time.time - positionHistoryDuration;
            while (positionHistory.Count > 0 && positionHistory.Peek().timestamp < cutoffTime)
            {
                positionHistory.Dequeue();
            }
        }
    }

    /// <summary>
    /// 점프 정점(가장 높은 위치) 추적
    /// </summary>
    private void TrackJumpApex()
    {
        // 땅에 있으면 리셋
        if (isGrounded)
        {
            if (!wasGroundedLastFrame)
            {
                // 방금 착지함 - 다음 점프를 위해 리셋
                highestYSinceGrounded = transform.position.y;
                jumpApexPosition = transform.position;
            }
            highestYSinceGrounded = transform.position.y;
            jumpApexPosition = transform.position;
        }
        else
        {
            // 공중에 있을 때 - 가장 높은 위치 추적
            if (transform.position.y > highestYSinceGrounded)
            {
                highestYSinceGrounded = transform.position.y;
                jumpApexPosition = transform.position;
            }
        }

        wasGroundedLastFrame = isGrounded;
    }

    /// <summary>
    /// 지정된 시간 전의 위치를 가져옴
    /// </summary>
    /// <param name="secondsAgo">몇 초 전 위치를 가져올지</param>
    /// <returns>해당 시간의 위치, 없으면 현재 위치</returns>
    private Vector3 GetPositionSecondsAgo(float secondsAgo)
    {
        float targetTime = Time.time - secondsAgo;
        Vector3 closestPosition = transform.position;
        float closestTimeDiff = float.MaxValue;

        foreach (var record in positionHistory)
        {
            float timeDiff = Mathf.Abs(record.timestamp - targetTime);
            if (timeDiff < closestTimeDiff)
            {
                closestTimeDiff = timeDiff;
                closestPosition = record.position;
            }
        }

        return closestPosition;
    }

    /// <summary>
    /// 낙사 시 잔상 생성 위치 결정
    /// </summary>
    private Vector3 GetGhostPositionForFall()
    {
        if (useJumpApex)
        {
            // 점프 정점 사용
            Debug.Log($"잔상 생성 위치: 점프 정점 ({jumpApexPosition})");
            return jumpApexPosition;
        }
        else
        {
            // N초 전 위치 사용
            Vector3 delayedPosition = GetPositionSecondsAgo(ghostPositionDelay);
            Debug.Log($"잔상 생성 위치: {ghostPositionDelay}초 전 ({delayedPosition})");
            return delayedPosition;
        }
    }

    #endregion

    #region 수동 잔상 생성

    /// <summary>
    /// 수동 잔상 생성 입력 처리
    /// </summary>
    private void HandleManualGhost()
    {
        if (Input.GetKeyDown(manualGhostKey) && manualGhostCooldownTimer <= 0)
        {
            CreateManualGhost();
        }
    }

    /// <summary>
    /// 수동으로 잔상을 생성하고 즉시 사망
    /// </summary>
    public void CreateManualGhost()
    {
        if (isDead || isInvincible) return;

        // 쿨다운 설정
        manualGhostCooldownTimer = manualGhostCooldown;

        // 잔상 생성 카운트 증가 (Shift 사용 통계)
        if (GameManager.Instance != null)
        {
            GameManager.Instance.IncrementGhostCount();
        }

        Debug.Log("수동 잔상 생성! (의도된 죽음)");

        // 현재 위치에 직접 잔상 생성 (DieByManual 사용)
        DieByManual();
    }

    #endregion

    #region 이동 및 점프

    /// <summary>
    /// 이동 처리
    /// </summary>
    private void HandleMovement()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        Vector2 movement = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
        rb.linearVelocity = movement;
    }

    /// <summary>
    /// 점프 처리
    /// </summary>
    // 중력 반전 상태
    public bool isGravityInverted = false;

    // ... (기존 변수들)

    /// <summary>
    /// 중력 반전 설정
    /// </summary>
    public void SetGravityInverted(bool inverted)
    {
        isGravityInverted = inverted;
        
        // 중력 스케일 반전
        rb.gravityScale = Mathf.Abs(rb.gravityScale) * (inverted ? -1f : 1f);
        
        // 스프라이트 상하 반전 (스케일 이용)
        Vector3 newScale = transform.localScale;
        newScale.y = Mathf.Abs(newScale.y) * (inverted ? -1f : 1f);
        transform.localScale = newScale;

        // 점프 시 바닥에서 떨어지도록 속도 초기화 (선택 사항)
        // rb.velocity = new Vector2(rb.velocity.x, 0); 
    }

    // ... (HandleMovement 유지)

    /// <summary>
    /// 점프 처리
    /// </summary>
    private void HandleJump()
    {
        if (Input.GetButtonDown("Jump"))
        {
            // 지면 체크가 필요한 경우
            if (requireGroundedForJump && !isGrounded)
            {
                return;
            }

            // 수직 속도 초기화 후 점프 (중력 반대 방향으로 힘 가하기)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            
            float jumpDir = isGravityInverted ? -1f : 1f;
            rb.AddForce(Vector2.up * jumpForce * jumpDir, ForceMode2D.Impulse);

            // 점프 사운드 재생
            if (jumpSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(jumpSound);
            }
        }
    }

    /// <summary>
    /// 방향 전환 처리
    /// </summary>
    private void HandleFlip()
    {
        float horizontalInput = Input.GetAxis("Horizontal");

        if (horizontalInput != 0)
        {
            float directionSign = Mathf.Sign(horizontalInput);
            Vector3 newScale = transform.localScale;
            newScale.x = originalScaleX * directionSign;
            transform.localScale = newScale;
        }
    }

    /// <summary>
    /// 애니메이션 및 이동 사운드 처리
    /// </summary>
    private void HandleAnimation()
    {
        float horizontalInput = Mathf.Abs(Input.GetAxis("Horizontal"));
        bool isMoving = horizontalInput > 0.1f && isGrounded;

        // Animator 파라미터 설정
        if (animator != null)
        {
            animator.SetBool("Move", isMoving);
        }

        // --- 발소리 처리 ---
        // 1. 볼륨 페이드 (움직이면 커지고, 멈추면 작아짐)
        float targetVolume = isMoving ? 1f : 0f;
        if (footstepSource != null)
        {
            footstepSource.volume = Mathf.MoveTowards(footstepSource.volume, targetVolume, Time.deltaTime * soundFadeSpeed);
        }

        // 2. 소리 재생 (볼륨이 들릴 정도일 때만 계산)
        if (footstepSource != null && footstepSource.volume > 0.01f && moveSound != null)
        {
            moveSoundTimer -= Time.deltaTime;
            
            // 움직이는 중이거나 잔향이 남아있는 동안은 타이머가 돌면서 소리를 재생
            // (멈춰도 볼륨이 줄어들면서 마지막 발자국 소리가 작게 날 수 있음 = 자연스러움)
            if (moveSoundTimer <= 0f)
            {
                footstepSource.PlayOneShot(moveSound);
                moveSoundTimer = moveSoundInterval;
            }
        }
        else
        {
            // 완전히 멈추면 타이머 리셋
            moveSoundTimer = 0f;
        }
    }

    /// <summary>
    /// 지면 체크
    /// </summary>
    private void CheckGround()
    {
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        }
        else if (playerCollider != null)
        {
            // groundCheck 없으면 콜라이더 범위(Bounds)를 이용해 발 밑 감지
            // 캐릭터 크기가 커져도 정확히 감지함
            float extraHeight = 0.2f; // 감지 여유 거리
            Bounds bounds = playerCollider.bounds;
            
            // 중력 반전 고려 (정상이면 아래로, 반전이면 위로)
            float dir = isGravityInverted ? 1f : -1f;
            
            // 발 끝 위치 계산
            Vector2 origin = bounds.center;
            // extents.y는 높이의 절반. isGravityInverted 상태에 따라 위/아래 끝점 선택을 위해 dir 부호에 주의
            // dir이 -1(아래)이면 min.y 쪽으로 가야 함. bounds.center에서 extents.y를 빼야 함.
            // dir * bounds.extents.y 하면: -1 * 0.5 = -0.5 (아래로). 맞음.
            
            // 다만 isGravityInverted일 때(dir=1)는 천장(위)을 찍어야 하므로 +0.5. 맞음.
            origin.y += (bounds.extents.y * dir);

            // 레이캐스트 발사
            RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.up * dir, extraHeight, groundLayer);
            isGrounded = hit.collider != null;

            // 디버그용 선 그리기 (Scene 뷰에서 확인 가능)
            Color rayColor = isGrounded ? Color.green : Color.red;
            Debug.DrawRay(origin, Vector2.up * dir * extraHeight, rayColor);
        }
    }

    #endregion

    #region 무적 시간

    /// <summary>
    /// 무적 시간 처리
    /// </summary>
    private void HandleInvincibility()
    {
        if (isInvincible)
        {
            invincibilityTimer -= Time.deltaTime;
            if (invincibilityTimer <= 0)
            {
                isInvincible = false;
                // 깜빡임 효과 종료 - 스프라이트 완전 표시
                SetPlayerVisible(true);
            }
            else
            {
                // 무적 시간 중 깜빡임
                float alpha = Mathf.PingPong(Time.time * 10f, 1f);
                if (childSpriteRenderers != null)
                {
                    foreach (var sr in childSpriteRenderers)
                    {
                        if (sr != null)
                        {
                            Color color = sr.color;
                            color.a = 0.5f + alpha * 0.5f;
                            sr.color = color;
                        }
                    }
                }
            }
        }
    }

    #endregion

    #region 사망 및 리스폰

    /// <summary>
    /// 플레이어 사망 처리 (기본 - 현재 위치에 잔상)
    /// </summary>
    public void Die()
    {
        DieAtPosition(transform.position, "Unknown");
    }

    /// <summary>
    /// Trap 태그와의 충돌로 사망 (현재 위치에 잔상)
    /// </summary>
    public void DieByTrap()
    {
        // 함정 사망 = 현재 위치에 잔상
        DieAtPosition(transform.position, "Trap");
    }

    /// <summary>
    /// 낙사로 사망 (과거 위치 또는 점프 정점에 잔상)
    /// </summary>
    public void DieByFall()
    {
        // 낙사 = 유령 점프 시스템 사용 (과거 위치 또는 점프 정점)
        Vector3 ghostPosition = GetGhostPositionForFall();
        DieAtPosition(ghostPosition, "FallDeath");
    }

    /// <summary>
    /// 수동 사망 (현재 위치에 잔상 - 의도된 죽음)
    /// </summary>
    public void DieByManual()
    {
        // 수동 사망 = 현재 정확한 위치에 잔상
        DieAtPosition(transform.position, "Manual");
    }

    /// <summary>
    /// 지정된 위치에 잔상을 생성하고 사망 처리
    /// </summary>
    /// <param name="ghostPosition">잔상 생성 위치</param>
    /// <param name="deathCause">사망 원인</param>
    private void DieAtPosition(Vector3 ghostPosition, string deathCause)
    {
        if (isDead || isInvincible) return;

        isDead = true;

        // 잔상 생성
        if (ghostManager != null)
        {
            ghostManager.CreateGhost(ghostPosition);
            Debug.Log($"잔상 생성 at {ghostPosition} (원인: {deathCause})");
        }

        // (사망 이펙트 제거됨 - 잔상을 가리지 않기 위해)

        // 사망 로그 기록
        if (DeathLogger.Instance != null)
        {
            DeathLogger.Instance.LogDeath(ghostPosition, deathCause);
        }

        // GameManager에 알림
        if (GameManager.Instance != null)
        {
            GameManager.Instance.PlayerDied();
        }

        // 리스폰 처리
        StartCoroutine(RespawnCoroutine());
    }

    /// <summary>
    /// 리스폰 코루틴 (사망 -> 잔상에 카메라 고정 -> 이동 -> 이펙트 -> 등장)
    /// </summary>
    private System.Collections.IEnumerator RespawnCoroutine()
    {
        // 0. 잔상이 생성된 위치 저장 (카메라 고정용)
        Vector3 deathPosition = transform.position;

        // 1. 플레이어 모습 즉시 숨기기 (잔상만 보이도록)
        SetPlayerVisible(false);

        // 2. 카메라를 잔상 위치에 고정시키기 위한 더미 타겟 생성
        GameObject cameraTarget = new GameObject("DeathCameraTarget");
        cameraTarget.transform.position = deathPosition;

        // Cinemachine 카메라 타겟 변경 (잔상 위치로)
        var cinemachineCam = FindFirstObjectByType<Unity.Cinemachine.CinemachineCamera>();
        Transform originalFollowTarget = null;
        if (cinemachineCam != null)
        {
            originalFollowTarget = cinemachineCam.Follow;
            cinemachineCam.Follow = cameraTarget.transform;
        }

        // 3. 잔상 위치에서 0.5초 대기 (잔상 감상 시간)
        yield return new WaitForSeconds(0.5f);

        // 4. 리스폰 위치 결정
        Vector3 respawnPosition = Vector3.zero;
        if (CheckpointManager.Instance != null)
        {
            respawnPosition = CheckpointManager.Instance.GetRespawnPosition();
        }

        // 5. 카메라 타겟을 리스폰 위치로 이동 (부드럽게 따라감)
        cameraTarget.transform.position = respawnPosition;

        // 6. 플레이어 위치 이동 (아직 투명함)
        transform.position = respawnPosition;
        rb.linearVelocity = Vector2.zero;

        // 7. 리스폰 이펙트 재생
        if (respawnEffectPrefab != null)
        {
            Instantiate(respawnEffectPrefab, respawnPosition, Quaternion.identity);
        }

        // 8. 이펙트가 보일 시간 부여 (0.5초 대기)
        yield return new WaitForSeconds(0.5f);

        // 9. 카메라 타겟을 원래 플레이어로 복구
        if (cinemachineCam != null && originalFollowTarget != null)
        {
            cinemachineCam.Follow = originalFollowTarget;
        }
        Destroy(cameraTarget);

        // 10. 상태 리셋 및 등장
        ResetPlayerState();
    }

    /// <summary>
    /// 플레이어 스프라이트 표시/숨기기 (하위 오브젝트 전체)
    /// </summary>
    private void SetPlayerVisible(bool visible)
    {
        if (childSpriteRenderers == null) return;

        foreach (var sr in childSpriteRenderers)
        {
            if (sr != null)
            {
                Color color = sr.color;
                color.a = visible ? 1f : 0f;
                sr.color = color;
            }
        }
    }

    /// <summary>
    /// 플레이어 상태 초기화 및 등장 (RespawnCoroutine에서 호출)
    /// </summary>
    private void ResetPlayerState()
    {
        // 상태 초기화
        isDead = false;
        isInvincible = true;
        invincibilityTimer = invincibilityDuration;

        // 위치 기록 초기화
        positionHistory.Clear();
        highestYSinceGrounded = transform.position.y;
        jumpApexPosition = transform.position;

        // 스프라이트 보이기
        SetPlayerVisible(true);

        // GameManager에 알림
        if (GameManager.Instance != null)
        {
            GameManager.Instance.PlayerRespawned();
        }

        Debug.Log("플레이어 리스폰 완료!");
    }

    #endregion

    #region 충돌 처리

    /// <summary>
    /// 충돌 처리 - Trap 감지
    /// </summary>
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Trap"))
        {
            DieByTrap();
        }
    }

    /// <summary>
    /// 트리거 처리 - Trap 또는 체크포인트 감지
    /// </summary>
    void OnTriggerEnter2D(Collider2D other)
    {
        // Trap 체크
        if (other.CompareTag("Trap"))
        {
            DieByTrap();
        }

        // 체크포인트 체크
        if (other.CompareTag("Checkpoint"))
        {
            if (CheckpointManager.Instance != null)
            {
                CheckpointManager.Instance.SetCheckpoint(other.transform);
            }
        }
    }

    #endregion

    #region 입력 제어

    /// <summary>
    /// 플레이어 조작 활성화/비활성화
    /// </summary>
    public void SetInputEnabled(bool enabled)
    {
        canMove = enabled;
        
        // 멈출 때 애니메이션 및 물리 정지
        if (!enabled)
        {
            if (animator != null) animator.SetBool("Move", false);
            if (rb != null) rb.linearVelocity = Vector2.zero;
        }
    }

    /// <summary>
    /// 현재 이동 가능한 상태인지 확인
    /// </summary>
    public bool IsMoveable => canMove;

    #endregion

    #region 에디터 시각화

    // 에디터에서 지면 체크 영역 및 점프 정점 시각화
    void OnDrawGizmosSelected()
    {
        // 지면 체크 영역
        if (groundCheck != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }

        // 점프 정점 위치 표시
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(jumpApexPosition, 0.3f);
        Gizmos.DrawLine(transform.position, jumpApexPosition);

        // 위치 기록 궤적 표시
        Gizmos.color = new Color(1f, 1f, 0f, 0.5f);
        Vector3 prevPos = transform.position;
        foreach (var record in positionHistory)
        {
            Gizmos.DrawLine(prevPos, record.position);
            Gizmos.DrawWireSphere(record.position, 0.1f);
            prevPos = record.position;
        }
    }

    #endregion
}
