using UnityEngine;
using TMPro;

public class Timerscript : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] float currentTime;
    public bool timerOver;

    [SerializeField] Call_Generator score;
    [SerializeField] TextMeshProUGUI EndScore;
    [SerializeField] private GameObject endScreenPanel;
    [SerializeField] private TextMeshProUGUI finalScoreText;

    void Start()
    {
        currentTime = 61;   
        endScreenPanel.SetActive(false);
    }

    void Update()
    {


        score = FindFirstObjectByType<Call_Generator>();



        if (currentTime > 0.1)
        {
            currentTime -= Time.deltaTime;
        }
        else
        {
            currentTime = 0;
            Time.timeScale = 0f;
            endScreenPanel.SetActive(true);

            EndScore.text = ("Calls Total: " + score);
        }

        

        int minutes = Mathf.FloorToInt(currentTime / 60);
        int secounds = Mathf.FloorToInt(currentTime % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, secounds);
    }

    
}
