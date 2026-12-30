using UnityEngine;

public class SplashPotion : MonoBehaviour
{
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
        Instantiate(splashZone, transform.position, transform.rotation);
        Destroy(gameObject);
    }
}
