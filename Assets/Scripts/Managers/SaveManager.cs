using UnityEngine;
using UnityEngine.InputSystem;

public class SaveManager : MonoBehaviour
{
    public static SaveManager instance;

    InputActionAsset inputActions;

    void Awake()
    {
        if (!instance)
        {
            instance = this;
            //    DontDestroyOnLoad(gameObject);//DontDestroyOnLoad(this.gameObject); keep this saved when loading into another map/scene

        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetCurrentInputAssets();

    }

    // Update is called once per frame
    void Update()
    {

    }

    //beginer level saving binds
    public void SaveActionMapByName(string actionMapName)
    {
        string holdsRebindString = inputActions.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString(actionMapName, holdsRebindString);
    }

    public void LoadActionMapByName(string actionMapName)
    {
        if (PlayerPrefs.HasKey(actionMapName))
        {

            string getRebindString = PlayerPrefs.GetString(actionMapName, string.Empty);

            //check if binds are empty
            if (string.IsNullOrEmpty(getRebindString)) return;

            inputActions.LoadBindingOverridesFromJson(getRebindString);

        }
        else
        {
            Debug.Log("Key: " + actionMapName + " does not exist");
        }
    }
    public InputActionAsset GetInputAssets() => inputActions;

    public void SetCurrentInputAssets()
    {
        inputActions = InputManager.instance.GetInputActionAsset();
    }
}
