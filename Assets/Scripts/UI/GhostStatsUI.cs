using UnityEngine;
using TMPro;

/// <summary>
/// 잔상 생성 횟수(Shift 사용 횟수)를 표시하는 UI
/// </summary>
public class GhostStatsUI : MonoBehaviour
{
    [Tooltip("통계를 표시할 텍스트 컴포넌트")]
    public TextMeshProUGUI statsText;

    void Start()
    {
        if (statsText == null)
            statsText = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        if (GameManager.Instance != null && statsText != null)
        {
            int total = GameManager.Instance.totalGhostsCreated;
            int current = GameManager.Instance.currentStageGhostsCreated;
            
            // 예: Current: 3 (Total: 12)
            statsText.text = $"Ghosts: {current} <size=70%>(Total: {total})</size>";
        }
    }
}
