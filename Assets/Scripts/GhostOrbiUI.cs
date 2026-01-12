using UnityEngine;

public class GhostOrbitUI : MonoBehaviour
{
    [Header("공전 설정 (Orbit)")]
    public float orbitSpeed = 50f; 
    public float orbitRadius = 1.5f; // 위습으로부터의 거리

    [Header("자전 설정 (Self Rotation)")]
    [Tooltip("기본 자전 속도 (공전과 반대로 작동)")]
    public float baseSelfRotationSpeed = 100f; 
    [Tooltip("오브별 속도 차이 가중치")]
    public float speedVariation = 30f;

    [Header("오브젝트 설정")]
    public GameObject[] orbs; 

    void Start()
    {
        // 시작 시 오브들을 360도 간격으로 배치
        ArrangeOrbs();
    }

    private void ArrangeOrbs()
    {
        if (orbs == null || orbs.Length == 0) return;

        for (int i = 0; i < orbs.Length; i++)
        {
            if (orbs[i] == null) continue;

            float angle = i * Mathf.PI * 2f / orbs.Length;
            float x = Mathf.Cos(angle) * orbitRadius;
            float y = Mathf.Sin(angle) * orbitRadius;

            orbs[i].transform.localPosition = new Vector3(x, y, 0f);
        }
    }

    void Update()
    {
        // 1. 공전: 부모 틀을 정방향으로 회전
        transform.Rotate(Vector3.forward, orbitSpeed * Time.deltaTime);

        UpdateOrbs();
    }

    private void UpdateOrbs()
    {
        if (GhostManager.Instance == null) return;

        int availableGhosts = GhostManager.Instance.maxGhostCount - GhostManager.Instance.GetGhostCount();

        for (int i = 0; i < orbs.Length; i++)
        {
            if (orbs[i] == null) continue;

            bool isActive = i < availableGhosts;
            orbs[i].SetActive(isActive);

            if (isActive)
            {
                // 2. 자전 연출 개선
                // - 방향: 공전 방향(Vector3.forward)에 -1을 곱해 반대로 회전
                // - 속도: 기본 속도에 인덱스(i)를 활용한 변화값 부여
                float individualSpeed = baseSelfRotationSpeed + (i * speedVariation);
                orbs[i].transform.Rotate(Vector3.forward, -1f * individualSpeed * Time.deltaTime);
            }
        }
    }
}