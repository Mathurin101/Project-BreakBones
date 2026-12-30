using UnityEngine;

[CreateAssetMenu(fileName = "AttackStats", menuName = "ScriptableObject/AttackStats")]
public class Attacks : ScriptableObject
{
    public enum AttackType
    {
        none = -1, projectile, meele, stationary
    }
    [Header("Attack Stats")]
    [SerializeField] AttackType attackType;

    [Range(0, 10)]
    [SerializeField] float damage;

    [Range(0, 5)]
    [SerializeField] float damageDuration;

    [Range(0, 5)]
    [SerializeField] float stunDuration;

    [Range(0, 3)]
    [SerializeField] float decayDamage;

    [Range(0, 5)]
    [SerializeField] float lifeDuration;

    [Range(0, 5)]
    [SerializeField] float ShootRate;

    [Range(0, 10)]
    [SerializeField] float shootSpeed;

    public AttackType GetAttackType() => attackType;
    public float GetDamage() => damage;
    public float GetDamageDuration() => damageDuration;
    public float GetStunDuration() => stunDuration;
    public float GetDecayDamage() => decayDamage;
    public float GetLifeDuration() => lifeDuration;
    public float GetShootRate() => ShootRate;
    public float GetShootSpeed() => shootSpeed;
}
