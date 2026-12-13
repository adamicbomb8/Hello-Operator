using UnityEngine;

public class Info_Tracker : MonoBehaviour
{

    [SerializeField] public int CurrentOutput;
    [SerializeField] public int CurrentInput;
    [SerializeField] public int CurrentDial;

    public Toggle_Logic HoleNumT;
    public Toggle_Logic_Bottom HoleNumB;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {


    }

    // Update is called once per frame
    void Update()
    {
        Toggle_Logic_Bottom CurrentInput = GetComponent<Toggle_Logic_Bottom>();
        Toggle_Logic CurrentOutput = GetComponent<Toggle_Logic>();
    }

}
