using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class CubeSystem : MonoBehaviour
{
    public float volumeIntensity = 0.5f;
    public Light2D cubeLight;
    public SpriteRenderer cubeSpriteRenderer;

    int num = 0;
    float delay = 0f;
    Tweener shakeTween;

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Inst.player.skillSystem.explosionGauge != num)
        {
            if (shakeTween != null)
            {
                shakeTween.Kill();
            }

            shakeTween = cubeSpriteRenderer.transform.DOShakePosition((6 - GameManager.Inst.player.skillSystem.explosionGauge) * 0.1f, 0.1f, 5 + GameManager.Inst.player.skillSystem.explosionGauge, 180, false, true).SetLoops(-1, LoopType.Restart);
            num = GameManager.Inst.player.skillSystem.explosionGauge;
        }
    }

    private void LateUpdate()
    {
        float colorValue = (10 - GameManager.Inst.player.skillSystem.explosionGauge) * 0.1f;

        cubeSpriteRenderer.color = new Color(1f, colorValue, colorValue);
        cubeLight.color = new Color(1f, colorValue, colorValue);
        cubeLight.volumeIntensity = volumeIntensity * (GameManager.Inst.player.skillSystem.explosionGauge + 1);
    }
}
