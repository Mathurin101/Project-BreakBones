using UnityEngine;


public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public delegate void GameOverEventHandler();
    public event GameOverEventHandler OnGameOver;

    public delegate void GameWinEventHandler();
    public event GameWinEventHandler OnGameWin;

    [Header("Player")]
    [SerializeField] GameObject player;

    [Header("Win/Lose")]
    [SerializeField] GameObject winScreen;
    [SerializeField] GameObject loseScreen;

    float ogTimeScale;

    void Awake()
    {
        if (!instance)
        {
            instance = this;
            ogTimeScale = Time.timeScale;
        }
    }

    void OnDisable()
    {
        OnGameOver = null;
        OnGameWin = null;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        MakeCursorVisible();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void CallGameOver() => OnGameOver?.Invoke();

    public void CallGameWin() => OnGameWin?.Invoke();

    public GameObject GetPlayer() => player.GetComponent<Movement>().GetPlayerBody();
    public Vector3 GetPlayerPosition() => GetPlayer().transform.position;

    public void MakeCursorVisible() => Cursor.visible = true;

    public void MakeCursorInvisible() => Cursor.visible = true;

    public void LockCursor() => Cursor.lockState = CursorLockMode.Locked;

    public void UnLockCursor() => Cursor.lockState = CursorLockMode.None;

    public void PauseTime()
    {
        Time.timeScale = 0f;

        UnLockCursor();
        MakeCursorVisible();
    }

    public void UnPauseTime()
    {
        Time.timeScale = ogTimeScale;

        LockCursor();
        MakeCursorInvisible();
    }

}
