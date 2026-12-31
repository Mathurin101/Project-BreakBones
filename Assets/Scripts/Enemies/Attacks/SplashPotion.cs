using UnityEngine;

public class SplashPotion : MonoBehaviour
{
    [SerializeField] GameObject splashZone;
    [SerializeField] float throwHeight = 2f;
    [SerializeField] float moveDuration = 0.5f;

    //for throw variables
    float TravelTime;
    bool isTargetingPlayer = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    void Update()
    {
        Debug.Log("isTargetingPlayer: " + isTargetingPlayer);
        //if (isTargetingPlayer)
        //{
        ThrownSelf();
        //}

    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Floor"))
        {
            Debug.Log("it touched the floor");
            SpawnSplashArea();
        }

    }

    void SpawnSplashArea()
    {
        Instantiate(splashZone, new Vector3(transform.position.x, transform.position.y, transform.position.z), splashZone.transform.rotation);
        Destroy(gameObject);
    }


    void ThrownSelf()
    {
        if (isTargetingPlayer)
        {
            //adding time makes the object move
            TravelTime += Time.deltaTime;

            float ZeroOrOne = TravelTime / moveDuration;

            //move to target
            Vector3 potionPosition = transform.position;
            Vector3 playerPosition = GameManager.instance.GetPlayerPosition();

            Vector3 positionInbetween = Vector3.Lerp(potionPosition, playerPosition, ZeroOrOne);

            //moves the object in an arc
            Vector3 arcMotion = Vector3.up * throwHeight * Mathf.Sin(ZeroOrOne * 3.14f);//sin(e) makes the actaully arc shape

            //make the potion arc
            transform.position = positionInbetween + arcMotion;

        }
    }


    public void SetTargetPlayer(bool targetPlayer = false) => isTargetingPlayer = targetPlayer;
    public Attacks GetAttackScript() => splashZone.GetComponent<Splash>().GetAttacks();
}
