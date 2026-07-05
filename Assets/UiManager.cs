using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class UiManager : MonoBehaviour
{
    [SerializeField] 
    private GameObject MenuPanel;

    [SerializeField] 
    private GameObject GamePanel;

    [SerializeField]
    private TMP_InputField PlayerNameInput;

    [SerializeField]
    private TMP_Text PlayerName;

    [SerializeField]
    private TMP_Text Score;

    private int score = 0;
    public static UiManager Instance;


    private void Awake()
    {
        Instance = this;
    }

        void Start()
    {
        MenuPanel.SetActive(true);
        // before starting game (Menu)
        GamePanel.SetActive(false);
    }

    public void StartGame()
    {
        string playerName = PlayerNameInput.text;

        if (string.IsNullOrEmpty(playerName))
        {
            playerName = "Guest";
        }
        PlayerName.text = "Player: " + playerName;
        score = 0;
        Score.text = "Score: " + score;

        MenuPanel.SetActive(false);
        // game started 
        GamePanel.SetActive(true);
        CylinderManager.Instance.StartGame();
    }
    public void AddScore(int amount)
    {
        score += amount;
        StartCoroutine(ChangeTextColors(Color.cyan , Color.black));
        Score.text = "Score: " + score;
    }

    private IEnumerator ChangeTextColors(Color color1, Color color2)
    {
        Score.color = color1;
        yield return new WaitForSeconds(1);
        Score.color = color2;
    }
}
