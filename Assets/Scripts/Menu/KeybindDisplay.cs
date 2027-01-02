using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KeybindDisplay : MonoBehaviour
{
    enum MovementKeys
    {
        W, UP, S, Down, A, Left, D, Right
    }
    [Header("ButtonDisplays")]
    [SerializeField] Button attackButtonDisplay;
    [SerializeField] Button blockButtonDisplay;
    [SerializeField] Button inventoryButtonDisplay;

    [Header("DisplayKeys")]
    [SerializeField] TMP_Text moveDisplayWASD;
    [SerializeField] TMP_Text moveDisplayArrows;
    [SerializeField] TMP_Text jumpDisplay;
    [SerializeField] TMP_Text sprintDisplay;


    void Start()
    {
    }

    void FixedUpdate()
    {
        UpdateMoveText();
        UpdateActionText();
    }

    void UpdateMoveText()
    {
        var Input = InputManager.instance;

        //W/A/S/D
        moveDisplayWASD.text = Input.GetActionKeyName("Move", (int)MovementKeys.W);
        moveDisplayWASD.text += "/";
        moveDisplayWASD.text += Input.GetActionKeyName("Move", (int)MovementKeys.S);
        moveDisplayWASD.text += "/";
        moveDisplayWASD.text += Input.GetActionKeyName("Move", (int)MovementKeys.A);
        moveDisplayWASD.text += "/";
        moveDisplayWASD.text += Input.GetActionKeyName("Move", (int)MovementKeys.D);

        //Arrows
        moveDisplayArrows.text = Input.GetActionKeyName("Move", (int)MovementKeys.UP);
        moveDisplayArrows.text += "/";
        moveDisplayArrows.text += Input.GetActionKeyName("Move", (int)MovementKeys.Down);
        moveDisplayArrows.text += "/";
        moveDisplayArrows.text += Input.GetActionKeyName("Move", (int)MovementKeys.Left);
        moveDisplayArrows.text += "/";
        moveDisplayArrows.text += Input.GetActionKeyName("Move", (int)MovementKeys.Right);

        jumpDisplay.text = Input.GetActionKeyName("Jump");
        sprintDisplay.text = Input.GetActionKeyName("Sprint");
    }

    void UpdateActionText()
    {
        var Input = InputManager.instance;

        attackButtonDisplay.GetComponentInChildren<TMP_Text>().text = Input.GetActionKeyName("Attack");
        blockButtonDisplay.GetComponentInChildren<TMP_Text>().text = Input.GetActionKeyName("Block");
        inventoryButtonDisplay.GetComponentInChildren<TMP_Text>().text = Input.GetActionKeyName("Inventory");
    }

}
