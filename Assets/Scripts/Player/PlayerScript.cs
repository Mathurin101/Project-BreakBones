using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    [Header("Health stats")]
    [SerializeField] float hp = 5f;
    [SerializeField] float hpDecreaseRate = 1f;
    [SerializeField] float hpIncreaseRate = 1f;
    [SerializeField] TMP_Text hpText;

    [Header("Inventory")]
    [SerializeField] GameObject inventoryUI;
    [SerializeField] int maxInventorySlot = 2;
    //[SerializeField] List<Items> inventory;

    //actions
    InputAction attckAction;
    InputAction blockAction;
    InputAction inventoryAction;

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
    }

    void Attck(InputAction.CallbackContext context)
    {
        Debug.Log("you just attacked");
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
