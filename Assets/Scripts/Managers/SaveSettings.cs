using UnityEngine;
using UnityEngine.InputSystem;

public class SaveSettings : MonoBehaviour
{
    public static SaveSettings instance;

    InputActionAsset inputActions;

    void Awake()
    {
        if (!instance)
        {
            instance = this;

            DontDestroyOnLoad(this.gameObject);

        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        if (!inputActions) inputActions = InputManager.instance.GetInputActionAsset();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public InputActionAsset GetSavedInputAsset() => inputActions;

}
