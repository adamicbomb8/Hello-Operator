using UnityEngine;
using TMPro;

public class Timerscript : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] float currentTime;
    public bool timerOver;

    void Start()
    {
        currentTime = 61;   
    }

    void Update()
    {
        if (currentTime > 0.1)
        {
            currentTime -= Time.deltaTime;
        }
        else
        {
            currentTime = 0;
        }

        

        int minutes = Mathf.FloorToInt(currentTime / 60);
        int secounds = Mathf.FloorToInt(currentTime % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, secounds);
    }

    
}
