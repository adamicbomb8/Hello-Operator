using UnityEngine;

public class Info_Tracker : MonoBehaviour
{

    [SerializeField] public int CurrentOutput;
    [SerializeField] public int CurrentInput;
    [SerializeField] public int CurrentDial;

    private Toggle_Logic HoleNumT;
    private Toggle_Logic_Bottom HoleNumB;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        HoleNumT = GetComponent<Toggle_Logic>();
        HoleNumB = GetComponent<Toggle_Logic_Bottom>();

    }

    // Update is called once per frame
    void Update()
    {
        HoleNumT = CurrentOutput;
        HoleNumB = CurrentInput;
    }

}
