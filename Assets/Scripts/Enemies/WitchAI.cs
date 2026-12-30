using UnityEngine;
using UnityEngine.AI;

public class WitchAI : MonoBehaviour, IDamage
{

    [Header("Witch")]
    [SerializeField] GameObject witchBody;
    [SerializeField] GameObject witchFrontPos;
    [SerializeField] float maxHP = 2f;
    [SerializeField] float healAmount;
    [SerializeField] float maxSightDistance = 100f;
    [SerializeField] float fieldOfView = 45f;
    [SerializeField] float turnSpeed = 2f;
    [SerializeField] LayerMask playerLayer;

    [Header("NavMesh")]
    [SerializeField] NavMeshAgent navAgent;
    [SerializeField] float maxMoveDistance = 5f;
    [SerializeField] float moveDuration = 5f;

    [Header("Splash Potion")]
    [SerializeField] GameObject splashPotion;

    [Header("Lighting Attacks")]
    [SerializeField] GameObject Lighting;

    [Header("FireBall Attack")]
    [SerializeField] GameObject fireBall;

    [Header("Debug Mode")]
    [SerializeField] bool isDrawLineDebugger = false;
    [SerializeField] bool isMovingRandomlyOn = false;
    [SerializeField] bool isShootingFireBalls = false;
    [SerializeField] bool isFollowingPlayer = false;

    float currentHP;
    float currentShootRate = 0;
    float currentMoveDuration = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHP = maxHP;
        navAgent.updatePosition = true;
    }

    // Update is called once per frame
    void Update()
    {
        currentShootRate += Time.deltaTime;
        currentMoveDuration += Time.deltaTime;

        //Debug.Log("Witch HP: " + maxHP);

        if (isMovingRandomlyOn)
        {
            MoveToRandomPosition();
        }

        if (CanSeePlayer())
        {
            FacePlayer();

            if (isFollowingPlayer)
            {
                FollowPlayer();
            }

        }

        SplashPoitionAttack();

        if (isShootingFireBalls)
        {

            FireBall();
        }


    }

    bool CanSeePlayer()
    {
        Vector3 WitchPos = witchBody.transform.position;

        if (isDrawLineDebugger)
        {
            Debug.DrawRay(witchBody.transform.position, new Vector3(WitchPos.x + maxSightDistance, WitchPos.y, WitchPos.z), Color.purple);
        }

        //get current position of player
        Vector3 playerDirection = GameManager.instance.GetPlayerPosition() - WitchPos;

        //checking angle of player to witch
        float anglePlayer = Vector3.Angle(playerDirection, witchBody.transform.forward);

        //check if it touched the player
        Physics.Raycast(WitchPos, playerDirection, out RaycastHit hit, maxSightDistance, playerLayer);

        return (hit.collider != null) && hit.collider.CompareTag("Player") && anglePlayer <= fieldOfView;
    }

    void FacePlayer()
    {
        //get current position of witch
        Vector3 WitchPos = witchBody.transform.position;

        //get current position of player
        Vector3 playerDirection = GameManager.instance.GetPlayerPosition() - WitchPos;

        if (playerDirection.sqrMagnitude < 0.001f) return;

        //get the forward direction and not the y because we don't want them to look up
        Vector3 flatDirection = new Vector3(playerDirection.x, 0, playerDirection.z);

        Quaternion targetPosition = Quaternion.LookRotation(flatDirection);

        //move the gameobject facing towards the target position
        witchBody.transform.rotation = Quaternion.Lerp(witchBody.transform.rotation, targetPosition, turnSpeed * Time.deltaTime);

    }

    void FollowPlayer() => navAgent.SetDestination(GameManager.instance.GetPlayer().transform.position);

    void MoveToRandomPosition()
    {
        if (currentMoveDuration >= moveDuration)
        {
            //find a random position within a sphere around the Witch in maxMoveDistance radius
            Vector3 RandomPostion = Random.insideUnitSphere * maxMoveDistance;

            //checking if the RandomPosition is within the nav Mesh
            NavMesh.SamplePosition(RandomPostion, out NavMeshHit spot, maxMoveDistance, 1);

            if (spot.position.x != float.PositiveInfinity) navAgent.SetDestination(spot.position);

            currentMoveDuration = 0;
        }
    }

    void LightAttack()
    {
        //spawn a flat cylinder below the player 
        //  make it slowly glow red with a timer
        //      onces its fully red, spawn the cylinder onto the last place the player was

    }

    void FireBall()
    {
        if (currentShootRate >= fireBall.GetComponent<FireBall>().GetAttackScript().GetShootRate())
        {
            Instantiate(fireBall, witchFrontPos.transform, false);
            currentShootRate = 0;
        }
    }

    void SplashPoitionAttack()
    {
        if (currentShootRate >= splashPotion.GetComponent<SplashPotion>().GetAttackScript().GetShootRate())
        {
            //GameObject potionClone;
            // potionClone = Instantiate(splashPotion, witchFrontPos.transform);
            Instantiate(splashPotion, witchFrontPos.transform.position, witchFrontPos.transform.rotation);
            // potionClone.GetComponent<Rigidbody>().linearVelocity = transform.up;
            currentShootRate = 0;
        }
        //if witch is low on health 
        //   move somewhere else and
        //   throw potion on to self to heal

        //else throw at the player
        //   and do damage to the player
    }

    //------------  IDamage  ------------//
    public void TakeDamage(float damageAmount)
    {
        currentHP -= damageAmount;
        Debug.Log("you hit the witch: " + currentHP);

        if (currentHP <= 0)
        {
            GameManager.instance.CallGameWin();
        }
    }
}
