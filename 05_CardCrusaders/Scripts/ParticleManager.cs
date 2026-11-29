using UnityEngine;

public class ParticleManager : MonoBehaviour
{
    [Header("Boss Effect")]
    public ParticleSystem[] deleteEffect;
    public ParticleSystem[] deactiveEffect;
    public ParticleSystem[] consumeEffect;

    [Header("Player Hit Effect")]
    public ParticleSystem[] playerHit;

    [Header("Enemy Hit Effect")]
    public ParticleSystem[] bossEffect;
    public ParticleSystem[] enemyHit;
}
