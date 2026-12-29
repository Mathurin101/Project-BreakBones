using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;

public class WitchAI : MonoBehaviour, IDamage
{

    [Header("Witch")]
    [SerializeField] GameObject witchBody;
    [SerializeField] GameObject witchFrontPos;
    [SerializeField] float maxHP;
    [SerializeField] float healAmount;
    [SerializeField] float maxSightDistance = 100f;
    [SerializeField] float fieldOfView = 45f;
    [SerializeField] float turnSpeed = 2f;
    [SerializeField] LayerMask PlayerLayer;

    [Header("NavMesh")]
    [SerializeField] NavMeshAgent navAgent;

    [Header("Splash Potion")]
    [SerializeField] GameObject splashPotion;

    [Header("Lighting Attacks")]
    [SerializeField] GameObject Lighting;

    [Header("FireBall Attack")]
    [SerializeField] GameObject fireBall;



    [Header("Debug Mode")]
    [SerializeField] bool isDebugModeOn = false;

    float currentHP;
    float currentShootRate = 0;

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

        if (CanSeePlayer())
        {
            FollowPlayer();

            FireBall();
        }


    }

    bool CanSeePlayer()
    {
        FacePlayer();
        Vector3 WitchPos = witchBody.transform.position;

        if (isDebugModeOn)
        {
            Debug.DrawRay(witchBody.transform.position, new Vector3(WitchPos.x + maxSightDistance, WitchPos.y, WitchPos.z), Color.purple);
        }

        //get current position of player
        Vector3 playerDirection = GameManager.instance.GetPlayerPosition() - WitchPos;

        //checking angle of player to witch
        float anglePlayer = Vector3.Angle(playerDirection, witchBody.transform.forward);

        //check if it touched the player
        Physics.Raycast(WitchPos, playerDirection, out RaycastHit hit, maxSightDistance, PlayerLayer);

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

        witchBody.transform.rotation = Quaternion.Lerp(witchBody.transform.rotation, targetPosition, turnSpeed * Time.deltaTime);

    }

    void FollowPlayer()
    {
        navAgent.SetDestination(GameManager.instance.GetPlayer().transform.position);
    }

    void MoveToRandomPosition()
    {

    }

    void LightAttack()
    {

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

    }

    //------------  IDamage  ------------//
    public void TakeDamage(float damageAmount)
    {
        Debug.Log("you hit the witch: " + currentHP);
        currentHP -= damageAmount;

        if (currentHP <= 0)
        {
            GameManager.instance.CallGameWin();
        }
    }
}
