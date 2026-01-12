using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

/// <summary>
/// 메인 타이틀 화면 관리자
/// </summary>
public class TitleManager : MonoBehaviour
{
    [Header("UI 요소")]
    [Tooltip("깜빡거릴 'Click to Start' 텍스트")]
    public Image clickToStartImage;
    
    [Tooltip("암전 시 나타날 위습 이미지")]
    public Image wispImage; 
    
    [Tooltip("화면을 덮을 검은 패널 (암전용)")]
    public CanvasGroup blackPanel; 

    [Header("설정")]
    [Tooltip("텍스트 깜빡임 속도")]
    public float blinkSpeed = 3f;
    
    [Tooltip("이동할 씬 이름")]
    public string nextSceneName = "World_1";
    
    [Tooltip("시작 효과음")]
    public AudioClip startSound;
    
    [Tooltip("전환 연출 시간")]
    public float transitionDuration = 2.0f;

    private bool isStarting = false;
    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) 
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    void Start()
    {
        // 초기화: 검은 패널과 위습은 안 보이게 시작
        if (blackPanel != null) 
        {
            blackPanel.alpha = 0f;
            // 레이캐스트 차단 해제 (클릭 가능하게)
            blackPanel.blocksRaycasts = false; 
        }

        if (wispImage != null) 
        {
            Color c = wispImage.color;
            c.a = 0f;
            wispImage.color = c;
        }
        
        // 텍스트 깜빡임 코루틴 시작
        StartCoroutine(BlinkTextRoutine());
    }

    void Update()
    {
        if (isStarting) return;

        // 아무 키나 누르거나 마우스 클릭 시
        if (Input.anyKeyDown || Input.GetMouseButtonDown(0))
        {
            StartCoroutine(StartGameSequence());
        }
    }

    private IEnumerator BlinkTextRoutine()
    {
        while (!isStarting)
        {
             // Sin 파동으로 0.2 ~ 1.0 사이의 알파값 반복 (너무 투명하면 안 보이니까 최소값 둠)
             float alpha = (Mathf.Sin(Time.time * blinkSpeed) + 1f) * 0.4f + 0.2f;
             
             if (clickToStartImage != null) 
                SetImageAlpha(clickToStartImage, alpha);
                
             yield return null;
        }
        
        // 게임 시작되면 깜빡임 멈추고 켜둠 (어차피 페이드 아웃됨)
        if (clickToStartImage != null) SetImageAlpha(clickToStartImage, 1f);
    }

    private void SetImageAlpha(Image img, float alpha)
    {
        if (img == null) return;
        Color c = img.color;
        c.a = alpha;
        img.color = c;
    }

    private IEnumerator StartGameSequence()
    {
        isStarting = true;

        // 효과음 재생
        if (startSound != null) audioSource.PlayOneShot(startSound);

        float elapsed = 0f;

        while (elapsed < transitionDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / transitionDuration; // 0 -> 1

            // 1. 화면 암전 (검은 패널 Alpha 0 -> 1)
            if (blackPanel != null) 
            {
                blackPanel.alpha = t;
            }

            // 2. 위습 등장 (이미지 Alpha 0 -> 1)
            // 위습은 검은 패널보다 더 나중에 그려져야(Hierarchy 아래) 보입니다.
            if (wispImage != null)
            {
                Color c = wispImage.color;
                c.a = t;
                wispImage.color = c;
            }

            yield return null;
        }

        // 완전히 암전된 상태 유지 후 씬 이동
        if (blackPanel != null) blackPanel.alpha = 1f;
        if (wispImage != null)
        {
            Color c = wispImage.color;
            c.a = 1f;
            wispImage.color = c;
        }

        // 씬 로드
        SceneManager.LoadScene(nextSceneName);
    }
}
