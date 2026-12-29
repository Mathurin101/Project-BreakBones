using UnityEngine;
using UnityEngine.AI;

public class WitchAI : MonoBehaviour, IDamage
{

    [Header("Witch")]
    [SerializeField] GameObject witchBody;
    [SerializeField] float maxHP;
    [SerializeField] float healAmount;
    [SerializeField] float maxSightDistance = 100f;
    [SerializeField] float fieldOfView = 45f;
    [SerializeField] LayerMask PlayerLayer;

    [Header("NavMesh")]
    [SerializeField] NavMeshAgent navAgent;

    [Header("Splash Potion")]
    [SerializeField] GameObject splashPotion;
    [SerializeField] float splashPotionDamage;
    [SerializeField] float decayDuration;
    [SerializeField] float decayDamage;

    [Header("Lighting Attacks")]
    [SerializeField] GameObject Lighting;
    [SerializeField] float lightingDamage;
    [SerializeField] float stunDuration;

    [Header("FireBall Attack")]
    [SerializeField] GameObject fireBall;
    [SerializeField] float fireBallDamage;
    [SerializeField] float shootRate;
    [SerializeField] float shootRange;

    float currentHP;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHP = maxHP;
        navAgent.updatePosition = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (CanSeePlayer())
        {
            FollowPlayer();
        }


    }

    bool CanSeePlayer()
    {

        Vector3 WitchPos = witchBody.transform.position;

        Debug.DrawRay(witchBody.transform.position, new Vector3(WitchPos.x + maxSightDistance, WitchPos.y, WitchPos.z), Color.purple);

        //get current position of player
        Vector3 playerDirection = GameManager.instance.GetPlayerPosition() - WitchPos;

        //checking angle of player to witch
        float anglePlayer = Vector3.Angle(playerDirection, witchBody.transform.forward);

        //check if it touched the player
        Physics.Raycast(WitchPos, playerDirection, out RaycastHit hit, maxSightDistance, PlayerLayer);

        return (hit.collider != null) && hit.collider.CompareTag("Player") && anglePlayer <= fieldOfView;
    }

    void FollowPlayer()
    {
        navAgent.SetDestination(GameManager.instance.GetPlayer().transform.position);
    }
    void RunFromPlayer()
    {
        //navAgent.SetDestination(GameManager.instance.GetPlayer().transform.position);
    }

    void MoveRandomly()
    {

    }

    void LightAttack()
    {

    }

    void FireBall()
    {

    }

    void SplashPoitionAttack()
    {

    }

    //------------  IDamage  ------------//
    public void TakeDamage(int damageAmount)
    {
        Debug.Log("you hit the witch: " + currentHP);
        currentHP -= damageAmount;

        if (currentHP <= 0)
        {
            GameManager.instance.CallGameWin();
        }
    }
}
