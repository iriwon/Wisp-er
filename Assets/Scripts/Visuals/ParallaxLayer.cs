using UnityEngine;

/// <summary>
/// 카메라의 이동에 따라 배경을 움직여 원근감(Parallax)을 주는 스크립트
/// </summary>
public class ParallaxLayer : MonoBehaviour
{
    [Header("설정")]
    [Tooltip("Parallax 계수 (0 = 플레이어와 동일, 1 = 카메라와 고정, 음수 = 빠르게 지나감)")]
    [Range(-1f, 1f)]
    public float parallaxFactorX = 0.5f;
    
    [Tooltip("Y축 패럴랙스 계수")]
    [Range(-1f, 1f)]
    public float parallaxFactorY = 0.5f;

    private Transform cameraTransform;
    private Vector3 lastCameraPosition;

    void Start()
    {
        if (Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
            lastCameraPosition = cameraTransform.position;
        }
    }

    void LateUpdate()
    {
        if (cameraTransform == null) return;

        Vector3 deltaMovement = cameraTransform.position - lastCameraPosition;

        // 패럴랙스 이동 적용
        float parallaxX = deltaMovement.x * parallaxFactorX;
        float parallaxY = deltaMovement.y * parallaxFactorY;

        transform.position += new Vector3(parallaxX, parallaxY, 0);

        lastCameraPosition = cameraTransform.position;
    }
}
