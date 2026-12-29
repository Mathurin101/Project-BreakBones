using TMPro;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class PlayerScript : MonoBehaviour, IDamage
{
    [Header("Health stats")]
    [SerializeField] float hp = 5f;
    [SerializeField] float hpDecreaseRate = 1f;
    [SerializeField] float hpIncreaseRate = 1f;
    [SerializeField] TMP_Text hpText;
    [SerializeField] List<Image> HealthCracks;

    [Header("Inventory")]
    [SerializeField] GameObject inventoryUI;
    [SerializeField] int maxInventorySlot = 2;
    [SerializeField] List<Item> inventory;



    //actions
    InputAction attckAction;
    InputAction blockAction;
    InputAction inventoryAction;

    float maxHp = 5f;

    void Awake()
    {
        attckAction = InputManager.instance.GetAction("Attack");
        blockAction = InputManager.instance.GetAction("Block");
        inventoryAction = InputManager.instance.GetAction("Inventory");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        maxHp = hp;
        attckAction.performed += Attack;
        inventoryAction.performed += OpenInventory;
        GameManager.instance.OnGameOver += DisplayLoseScreen;
    }

    // Update is called once per frame
    void Update()
    {
        HpDecreasingOverTime();
        Blocking();
        DisplayHealthCracks();
    }

    void Attack(InputAction.CallbackContext context)
    {
        Debug.Log("you just attacked");
        //GameObject clone;
        //inventory[0].transform.SetParent(transform, false);
        //clone = Instantiate(inventory[0].gameObject);
        //clone.transform.SetParent(transform);
        HpIncreasingOverTime();
    }

    void Blocking()
    {
        if (blockAction.IsPressed())
        {
            Debug.Log("blocking");
        }
    }

    void OpenInventory(InputAction.CallbackContext context)
    {

        Debug.Log("The inventory opened");
    }

    void DisplayHealthCracks()
    {
        //Calculate overall damage as a 0.0 to 1.0 value
        float overallDamageTakenPercent = 1f - Mathf.Clamp01(hp / maxHp);

        //Scale that percentage across the total number of crack images
        float totalProgress = overallDamageTakenPercent * HealthCracks.Count;

        for (int i = 0; i < HealthCracks.Count; i++)
        {
            //Determine the target alpha (0 to 1) for this specific crack image
            //Ex: Image 0 (i = 0): 1.6 - 0 = 1.6 → clamped to 1.0 (100% visible)
            //EX: Image 1 (i = 1): 1.6 - 1 = 0.6 → stays 0.6 (60% visible)
            float targetAlpha = Mathf.Clamp01(totalProgress - i);

            //Smoothly move the current alpha toward the target alpha using deltaTime
            Color currentColor = HealthCracks[i].color;
            currentColor.a = Mathf.MoveTowards(currentColor.a, targetAlpha, hpDecreaseRate * Time.deltaTime);
            HealthCracks[i].color = currentColor;
        }
    }

    void HpDecreasingOverTime()
    {
        if (hp < 0)
        {
            GameManager.instance.CallGameOver();
            return;
        }

        hp -= hpDecreaseRate * Time.deltaTime;
        hpText.text = hp.ToString();
    }

    void HpIncreasingOverTime(int additiveHp = 1)
    {
        if ((hp + hpIncreaseRate) > maxHp + additiveHp)
        {
            return;
        }
        hp += hpIncreaseRate;
        hpText.text = hp.ToString();
    }

    void DisplayLoseScreen()
    {
        Debug.Log("you lose loser");
    }


    //------------  IDamage  ------------//
    public void TakeDamage(float damageAmount)
    {
        hp -= damageAmount;
    }
}
