using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager instance;

    [SerializeField] InputActionAsset inputActions;
    [SerializeField] string actionMapName = "Player";


    //used to clear the memory that was allocated to the Inputaction
    private InputActionRebindingExtensions.RebindingOperation RebindOperationCache;

    private void OnEnable() => inputActions.FindActionMap(actionMapName).Enable();

    private void OnDisable() => inputActions.FindActionMap(actionMapName).Disable();


    void Awake()
    {
        if (!instance)
        {
            instance = this;

        }
    }
    void Start()
    {
        if (SaveSettings.instance.GetSavedInputAsset()) inputActions = SaveSettings.instance.GetSavedInputAsset();
        //if (SaveManager.instance.GetInputAssets() != null)
        //{
        //    inputActions = SaveManager.instance.GetInputAssets();
        //}
    }

    public void SwitchActionMapName(string mapName)
    {
        inputActions.Disable();
        actionMapName = mapName;
        inputActions.FindActionMap(actionMapName).Enable();
    }

    public InputActionAsset GetInputActionAsset() => inputActions;
    public InputActionAsset SetInputActionAsset(InputActionAsset NewActionAsset) => inputActions = NewActionAsset;

    public InputAction GetAction(string mapName, string actionName) => inputActions.FindActionMap(mapName).FindAction(actionName);

    public InputAction GetAction(string actionName) => inputActions.FindActionMap(actionMapName).FindAction(actionName);

    public string GetActionKeyName(InputAction inputtedAction, int index = 0) => GetActionKeyName(InputActionReference.Create(inputtedAction), index);

    public string GetActionKeyName(string actionName, int index = 0) => GetActionKeyName(InputActionReference.Create(GetAction(actionName)), index);

    public string GetActionKeyName(InputActionReference inputtedActionRef, int index = 0)
    {
        //get the current index of the controlls the player is currently using which will be at zero
        int BindindIndex = inputtedActionRef.action.GetBindingIndexForControl(inputtedActionRef.action.controls[index]);

        return InputControlPath.ToHumanReadableString(inputtedActionRef.action.bindings[BindindIndex].effectivePath,
        InputControlPath.HumanReadableStringOptions.OmitDevice);//will get the letter of the key/controls
    }

    public void StartRebinding(InputActionReference inputtedAction, string goToMap, string goBackToMap)
    {
        SwitchActionMapName(goToMap);
        RebindOperationCache = inputtedAction.action.PerformInteractiveRebinding()
        .WithControlsExcluding("Mouse")// listen to everything besides mouse input
        .OnMatchWaitForAnother(0.1f) //a timer to wait just in case 
        .OnComplete(Operation => OnRebindComplete()) // when the rebinding is done it will run the method in the lambda
        .Start(); //to make all of the previous things occur;

        SwitchActionMapName(goBackToMap);
    }

    public void StartRebinding(InputAction inputtedAction, string goToMap, string goBackToMap)
    {
        StartRebinding(InputActionReference.Create(inputtedAction), goToMap, goBackToMap);
    }

    public void StartRebinding(string actionName, string goToMap, string goBackToMap)
    {
        StartRebinding(InputActionReference.Create(GetAction(actionName)), goToMap, goBackToMap);
    }

    void OnRebindComplete()
    {
        RebindOperationCache.Dispose();
    }

    //debug 
    public string GetCurrentActionMapName() => actionMapName;
}
