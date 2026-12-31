using UnityEngine;

public class LightingAttack : MonoBehaviour
{
    [SerializeField] public Attacks attackScript;
    void Start()
    {
        Destroy(gameObject, attackScript.GetLifeDuration());
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Witch"))
        {
            IDamage dmg = other.GetComponentInParent<IDamage>();

            dmg.TakeDamage(attackScript.GetDamage());
            Destroy(gameObject);
        }

    }

    public void DestoryLightingAttack()
    {
        Destroy(gameObject, attackScript.GetLifeDuration());
    }
}
