using UnityEngine;

public class FireBall : MonoBehaviour
{
    [SerializeField] public Attacks attackScript;

    // Update is called once per frame
    void Update()
    {
        MoveProjectile();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            IDamage damage = other.GetComponentInParent<IDamage>();
            damage.TakeDamage(attackScript.GetDamage());

            Destroy(gameObject);
        }
    }

    public void MoveProjectile()
    {

        gameObject.GetComponent<Rigidbody>().linearVelocity = transform.forward * attackScript.GetShootSpeed();//gameObject.GetComponentInParent<Transform>().localPosition * attackScript.GetShootSpeed();
        Destroy(gameObject, attackScript.GetLifeDuration());
    }

    public Attacks GetAttackScript() => attackScript;
}
