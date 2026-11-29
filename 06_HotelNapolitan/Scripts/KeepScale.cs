using UnityEngine;

public class KeepScale : MonoBehaviour
{
    private Vector3 initialScale;
    private Transform parentTransform;
    public EventSystem eventSystem; // 이벤트 시스템 참조

    void Start()
    {
        // 초기 스케일 저장
        initialScale = transform.localScale;
        parentTransform = transform.parent;

        float angle = eventSystem.value * Mathf.Deg2Rad;
        Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

        transform.Rotate(dir);
    }

    void LateUpdate()
    {
        if (parentTransform != null)
        {
            // 부모의 스케일이 (2,2,2)이면 자식은 (0.5, 0.5, 0.5)가 되어 
            // 실제 월드 크기는 (1,1,1)을 유지하게 함
            transform.localScale = new Vector3(
                initialScale.x / parentTransform.lossyScale.x,
                initialScale.y / parentTransform.lossyScale.y,
                initialScale.z / parentTransform.lossyScale.z
            );
        }
    }
}
