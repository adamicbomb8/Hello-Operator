using UnityEngine;
using TMPro;

public class Timerscript : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] float currentTime;
    public bool timerOver;

    [SerializeField] Call_Generator score;
    [SerializeField] private GameObject endScreenPanel;
    [SerializeField] private GameObject restartButton;
    [SerializeField] TextMeshProUGUI finalScoreText;
    [SerializeField] TextMeshProUGUI HowYadid;

    public int scoreInt;

    void Start()
    {
        Time.timeScale = 1f;
        currentTime = 61;   
        endScreenPanel.SetActive(false);
        restartButton.SetActive(false);
        
    }

    void Update()
    {

        int scoreInt = score.GetValue();




        if (currentTime > 0.1)
        {
            currentTime -= Time.deltaTime;
        }
        else
        {
            currentTime = 0;
            Time.timeScale = 0f;
            endScreenPanel.SetActive(true);
            restartButton.SetActive(true);

            if (scoreInt <= 29)
            {
                HowYadid.text = ("FIRED");
            }
            else if (scoreInt >= 30 && scoreInt <= 36)
            {
                HowYadid.text = ("Quota Complete");
            }
            else if (scoreInt >= 37)
            {
                HowYadid.text = ("Better than the founder!");
            }

            finalScoreText.text = ("Calls Total: " + scoreInt);
        }

        

        int minutes = Mathf.FloorToInt(currentTime / 60);
        int secounds = Mathf.FloorToInt(currentTime % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, secounds);
    }

    
}
