using UnityEngine;
using TMPro;

/// <summary>
/// 우측 상단에 스테이지 진행 시간을 표시하는 UI
/// </summary>
public class StageTimerUI : MonoBehaviour
{
    private TextMeshProUGUI timerText;

    [Header("설정")]
    [Tooltip("표시 형식 (기본: 분:초.밀리초)")]
    public string format = "{0:00}:{1:00}.{2:00}";

    private float currentTime = 0f;
    private bool isRunning = false;

    void Awake()
    {
        timerText = GetComponent<TextMeshProUGUI>();
        
        // 없으면 자식에서 찾기
        if (timerText == null)
            timerText = GetComponentInChildren<TextMeshProUGUI>();
    }

    void Start()
    {
        // 시작 시 자동으로 타이머 가동
        ResetTimer();
        ResumeTimer();
    }

    void Update()
    {
        if (isRunning)
        {
            currentTime += Time.deltaTime;
            UpdateTimerText();
        }
    }

    private void UpdateTimerText()
    {
        if (timerText == null) return;

        // 분, 초, 밀리초 계산
        int minutes = Mathf.FloorToInt(currentTime / 60f);
        int seconds = Mathf.FloorToInt(currentTime % 60f);
        int milliseconds = Mathf.FloorToInt((currentTime * 100f) % 100f);

        timerText.text = string.Format(format, minutes, seconds, milliseconds);
    }

    /// <summary>
    /// 타이머 초기화 (0초로)
    /// </summary>
    public void ResetTimer()
    {
        currentTime = 0f;
        UpdateTimerText();
    }

    /// <summary>
    /// 타이머 멈춤 (클리어, 일시정지 등)
    /// </summary>
    public void PauseTimer()
    {
        isRunning = false;
    }

    /// <summary>
    /// 타이머 재개
    /// </summary>
    public void ResumeTimer()
    {
        isRunning = true;
    }

    /// <summary>
    /// 현재 기록 반환 (초 단위)
    /// </summary>
    public float GetTime()
    {
        return currentTime;
    }
}
