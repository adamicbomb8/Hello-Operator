using UnityEngine;
using UnityEngine.UI;

public class HoleChecker1 : MonoBehaviour
{

    [SerializeField] private Button myButton;

    [SerializeField] public int CurrentOutput;
    [SerializeField] public int CurrentInput;
    [SerializeField] public int CurrentDial;

    [SerializeField] public int outputNum;
    [SerializeField] public int inputNum;

    [SerializeField] public bool yesForOutput;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myButton.onClick.AddListener(OnButtonClicked);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnButtonClicked()
    {
        if (yesForOutput)
        {
            CurrentOutput = outputNum;
        }
        else
        {
            CurrentInput = inputNum;
        }
    }
}
