using UnityEngine;

public class SplashPotion : MonoBehaviour
{
    [SerializeField] public Attacks attackScript;
    [SerializeField] GameObject splashZone;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Floor"))
        {
            SpawnSplashArea();
        }


    }

    void SpawnSplashArea()
    {
        GameObject splashAreaClone;
        splashAreaClone = Instantiate(splashZone, transform.position, transform.rotation);

        if (splashAreaClone.GetComponent<Collider>().isTrigger)
        {
            Debug.Log("Splash zone trigger went off");

            Collider other = splashAreaClone.GetComponent<Collider>();
            if (other && other.CompareTag("Player"))//.transform.CompareTag("Player")
            {
                Debug.Log("Splash zone touched the player");

            }


        }


        Destroy(splashAreaClone, attackScript.GetLifeDuration());
        Destroy(gameObject);
    }
}
