using TMPro;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class PlayerScript : MonoBehaviour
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

    [Header("Player")]
    [SerializeField] GameObject playerBody;

    //actions
    InputAction attckAction;
    InputAction blockAction;
    InputAction inventoryAction;

    int barIndex = 0;
    void Awake()
    {
        attckAction = InputManager.instance.GetAction("Attack");
        blockAction = InputManager.instance.GetAction("Block");
        inventoryAction = InputManager.instance.GetAction("Inventory");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        attckAction.performed += Attck;
        inventoryAction.performed += OpenInventory;
        GameManager.instance.OnGameOver += DisplayLoseScreen;
    }

    // Update is called once per frame
    void Update()
    {
        HpDecreasingOverTime();
        Blocking();
        DisplayHealthCracks();

        //Debug.Log("HealthCracks[" + barIndex + "].color.a: " + HealthCracks[barIndex].color.a);
    }

    void Attck(InputAction.CallbackContext context)
    {
        Debug.Log("you just attacked");
        //GameObject clone;
        //inventory[0].transform.SetParent(transform, false);
        //clone = Instantiate(inventory[0].gameObject);
        //clone.transform.SetParent(transform);
        //HpIncreasingOverTime();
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

        HealthCracks[barIndex].color += new Color(0, 0, 0, hpDecreaseRate * Time.deltaTime);
        if (HealthCracks[barIndex].color.a >= 1f && barIndex < HealthCracks.Count - 1)
        {
            barIndex++;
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
    void HpIncreasingOverTime()
    {
        hp += hpIncreaseRate;
        hpText.text = hp.ToString();
    }

    void DisplayLoseScreen()
    {
        Debug.Log("you lose loser");
    }
}
