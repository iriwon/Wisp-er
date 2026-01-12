using UnityEngine;

public class ControlManager : MonoBehaviour
{
    [Tooltip("캐릭터의 이동 속도")]
    public float moveSpeed = 5f;

    [Tooltip("점프 시 가해지는 힘의 크기")]
    public float jumpForce = 8f;

    private Rigidbody2D rb;
    private float originalScaleX;

    void Start()
    {
      
        rb = GetComponent<Rigidbody2D>();

        // 💡 중요: 시작할 때 현재 스케일의 절댓값을 저장합니다.
        originalScaleX = Mathf.Abs(transform.localScale.x);
    }

        void FixedUpdate()
    {
        // 1. 수평 입력 감지
        float horizontalInput = Input.GetAxis("Horizontal");

        // 2. 새로운 이동 속도 계산 및 적용
        Vector2 movement = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y); // rb.velocity 사용 권장
        rb.linearVelocity = movement; // rb.velocity 사용 권장
    }

   
    void Update()
    {
        // 1. 점프 입력 감지 (무한 점프 버전)
        if (Input.GetButtonDown("Jump"))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f); // 수직 속도를 0으로 초기화
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }

        // 2. 캐릭터 방향 뒤집기 (수정된 로직)
        float horizontalInput = Input.GetAxis("Horizontal");

        if (horizontalInput != 0)
        {
            // 입력 방향을 나타내는 부호 (오른쪽: 1, 왼쪽: -1)
            float directionSign = Mathf.Sign(horizontalInput);

            // 현재 스케일을 가져와서 X축만 변경합니다.
            Vector3 newScale = transform.localScale;

            // 저장된 원래 스케일(양수)에 방향 부호를 곱합니다.
            // (예: 0.5 * 1 = 0.5 또는 0.5 * -1 = -0.5)
            newScale.x = originalScaleX * directionSign;

            transform.localScale = newScale;
        }
    }
}