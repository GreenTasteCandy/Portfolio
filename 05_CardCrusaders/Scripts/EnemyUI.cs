using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyUI : MonoBehaviour
{
    public ParticleSystem hitEffect;

    private void OnParticleCollision(GameObject other)
    {
        Debug.Log(other);

        hitEffect.Stop();

        RectTransform _rect = GameManager.Instance.uiManager.enemyStatus.GetComponent<RectTransform>();
        _rect.DOShakeAnchorPos(0.1f, 35f, 5, 90f).SetEase(Ease.InOutQuad).SetUpdate(true);

        hitEffect.Play();
    }
}
