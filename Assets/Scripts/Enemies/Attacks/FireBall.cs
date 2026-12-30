using UnityEngine;

public class FireBall : MonoBehaviour
{
    [SerializeField] public Attacks attackScript;

    void Start()
    {
        MoveProjectile();
    }

    // Update is called once per frame
    void Update()
    {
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
        GetComponent<Rigidbody>().linearVelocity = transform.forward * attackScript.GetShootSpeed();
        Destroy(gameObject, attackScript.GetLifeDuration());
    }

    public Attacks GetAttackScript() => attackScript;
}
