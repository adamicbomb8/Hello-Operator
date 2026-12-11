using UnityEngine;
using TMPro;

public class Timerscript : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] float currentTime;
    public bool timerOver;

    void Start()
    {
        timerOver = false;
        currentTime = 480;
    }

    void Update()
    {
        if (currentTime < 539.9 && timerOver != true)
        {
            currentTime += Time.deltaTime;
        }
        else
        {
            currentTime = 540;
            timerOver = true;
        }

        

        int minutes = Mathf.FloorToInt(currentTime / 60);
        int secounds = Mathf.FloorToInt(currentTime % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, secounds);
    }

    
}
