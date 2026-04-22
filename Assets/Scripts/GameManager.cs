using System.Collections;
using Mono.Cecil;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private float winCondition;
    [SerializeField] private Transform globalSpawn;
    [SerializeField] private PointFieldSpawner fieldSpawner;
    [SerializeField] private TextMeshProUGUI p1ScoreUi;
    [SerializeField] private TextMeshProUGUI p2ScoreUi;
    [SerializeField] private Material p1Material;
    [SerializeField] private Material p2Material;
    [SerializeField] private SceneSwitcher sceneSwitcher;
    [SerializeField] private float deathPenalty;
    private GameObject player1;
    private GameObject player2;

    public GameObject GetPlayer1 => player1;
    public GameObject GetPlayer2 => player2;
    public static GameManager instance;
    
    private float p1Score = 0;
    private float p2Score = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        p1ScoreUi.text = "Player 1: "+p1Score.ToString();
        p2ScoreUi.text = "Player 2: " + p2Score.ToString();
    }

    public void SetPlayer(GameObject player, int playerNum)
    {
        switch (playerNum)
        {
            case 1: player1 = player;  break;
            case 2: player2 = player;  break;
        }
        if (player1 != null && player2 != null)
        {
            fieldSpawner.FirstInstantiate(player1.GetComponent<PlayerMovement>(), player2.GetComponent<PlayerMovement>());
            player1.GetComponent<Renderer>().material = p1Material;
            player2.GetComponent<Renderer>().material = p2Material;
        }
    }

    public void UpdateScore(int playerNum, float score)
    {
        Debug.Log("Player1 : " + p1Score);
        Debug.Log("Player2 : " + p2Score);
        switch (playerNum)
        {
            case 1: p1Score += score; break;
            case 2: p2Score += score; break;
        }
        if (p1Score >= winCondition) { sceneSwitcher.SwitchScene(1); }
        if (p2Score >= winCondition) { sceneSwitcher.SwitchScene(2); }

    }

    public void PlayerDeath(GameObject Player)
    {
        Player.transform.position = globalSpawn.position;
        if (Player.Equals(player1))
        {
            p1Score -= deathPenalty;
        }
        else if (Player.Equals(player2))
        {
            p2Score -= deathPenalty;
        }
    }

    public GameObject getPlayerByNum(int num)
    {
        switch (num) {
            case 1: return player1;
            case 2: return player2;
        }
        return null;
    }

   public void GameStart(PlayerMovement p1, PlayerMovement p2)
    {
        
    }

}
