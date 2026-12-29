using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public delegate void GameOverEventHandler();
    public event GameOverEventHandler OnGameOver;

    public delegate void GameWinEventHandler();
    public event GameWinEventHandler OnGameWin;

    [SerializeField] GameObject player;

    void Awake()
    {
        if (!instance) instance = this;
    }

    void OnDisable()
    {
        OnGameOver = null;
        OnGameWin = null;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void CallGameOver() => OnGameOver?.Invoke();

    public void CallGameWin() => OnGameWin?.Invoke();

    public GameObject GetPlayer() => player.GetComponent<Movement>().GetPlayerBody();
    public Vector3 GetPlayerPosition() => player.GetComponent<Movement>().GetPlayerBody().transform.position;
}
