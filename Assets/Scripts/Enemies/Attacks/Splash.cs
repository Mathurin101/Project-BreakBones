using System.Collections;
using UnityEngine;

public class Splash : MonoBehaviour
{
    [SerializeField] public Attacks attackScript;

    void Update()
    {

    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.tag);
        if (other.CompareTag("Player"))
        {
            IDamage damage = other.GetComponentInParent<IDamage>();
            StartCoroutine(DamageTick(damage));
        }
        else if (other.CompareTag("Witch"))
        {
            IDamage damage = other.GetComponentInParent<IDamage>();
            StartCoroutine(DamageTick(damage, -1));
        }

    }



    IEnumerator DamageTick(IDamage damage, int Number = 1)
    {
        float decayDamage = attackScript.GetDecayDamage() * Number;
        Debug.Log("decayDamage: " + decayDamage);
        damage.TakeDamage(decayDamage);
        yield return new WaitForSeconds(attackScript.GetDamageDuration());
        damage.TakeDamage(decayDamage);
        yield return new WaitForSeconds(attackScript.GetDamageDuration());
        damage.TakeDamage(decayDamage);

        Destroy(gameObject, attackScript.GetLifeDuration());
    }
}
