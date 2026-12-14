using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using TMPro;

public class Call_Generator : MonoBehaviour
{
    [SerializeField] private float RandomTime;

    [Header("Call Overflow Logic")]

    public int topHoleCall;
    private int callComing;

    [SerializeField] private int callInstances; 
    [SerializeField] private int Calls; 

    [SerializeField] private bool Overflow;

    public List<int> CallComingIn = new List<int>();


    [Header("Call Instances")]

    [SerializeField] public int output1;
    [SerializeField] public bool alreadyRandomizedCall1;


    [SerializeField] public int output2;
    [SerializeField] public bool alreadyRandomizedCall2;

    [SerializeField] public int output3;
    [SerializeField] public bool alreadyRandomizedCall3;



    [SerializeField] public int output4;
    [SerializeField] public bool alreadyRandomizedCall4;


    [SerializeField] public int output5;
    [SerializeField] public bool alreadyRandomizedCall5;

    [SerializeField] public int output6;
    [SerializeField] public bool alreadyRandomizedCall6;


    [SerializeField] public int output7;
    [SerializeField] public bool alreadyRandomizedCall7;


    [SerializeField] public int output8;
    [SerializeField] public bool alreadyRandomizedCall8;


    [Header("Current State")]

    [SerializeField] private Toggle_Logic HoleNumT;
    [SerializeField] private Toggle_Logic_Bottom HoleNumB;

    public int HoleNumTValue;
    public int HoleNumBValue;

    public int testNum;


    [Header("What is needed text")]


    [SerializeField] private TextMeshProUGUI needs1;
    [SerializeField] private TextMeshProUGUI needs2;
    [SerializeField] private TextMeshProUGUI needs3;
    [SerializeField] private TextMeshProUGUI needs4;
    [SerializeField] private TextMeshProUGUI needs5;
    [SerializeField] private TextMeshProUGUI needs6;
    [SerializeField] private TextMeshProUGUI needs7;
    [SerializeField] private TextMeshProUGUI needs8;


    [Header("Score")]
    
    [SerializeField] public TextMeshProUGUI ScoreBoard;
    [SerializeField] public TextMeshProUGUI OverflowBoard;

    [SerializeField] private float OverflowTimer;
    [SerializeField] public int score;


    public int GetValue()
    {
        return score; // Return the value of holeNumT
    }

    void Start()
    {

        OverflowTimer = 2;

        //set Random time
        RandomTime = Random.Range(0.5f, 1);

    }

    // Update is called once per frame
    void Update()
    {

        HoleNumT = FindFirstObjectByType<Toggle_Logic>();
        HoleNumB = FindFirstObjectByType<Toggle_Logic_Bottom>();


        //how many calls there are 0-8
        Calls = CallComingIn.Count;        

        if (Calls == 8)
        {
            //overflow is if there are no more calls able to exist
            Overflow = true;
            OverflowBoard.text = ("Overflow");
        }
        else
        {
            //calls can still be made
            Overflow = false;
            OverflowBoard.text = ("");
        }

        if (OverflowTimer > 0.1f)
        {
            OverflowTimer -= Time.deltaTime;
        }
        else if (Overflow && score > 0)
        {
            score -= 1;
            OverflowTimer = 2;
        }


        //Random timer
        if (RandomTime > 0.1f)
        {
            RandomTime -= Time.deltaTime;
        }
        else
        {
            //make new time for Random timer
            RandomTime = Random.Range(0.5f, 1.75f);
            
            //if there is no overflow it can make another call when timer done
            if (Overflow == false)
            {
                Call();
                CallNeeds();
                
            }
            else if (score > 0)
            {
                OverflowBoard.text = ("Overflow");
            }
        }
        callChecker();

        ScoreBoard.text = ("Calls: " + score + "/30");

        
        
    }



    public void callChecker()
    {

        int HoleNumTValue = HoleNumT.GetValue(); // Assuming GetValue() returns an int
        int HoleNumBValue = HoleNumB.GetValue();



        if (output1 == HoleNumBValue && CallComingIn.Contains(1) && HoleNumTValue == 1)
        {

            output1 = 0;
            needs1.text = (output1 + "");
            score += 1;
            alreadyRandomizedCall1 = false;
            CallComingIn.Remove(1);
        }
        if (output2 == HoleNumBValue && CallComingIn.Contains(2) && HoleNumTValue == 2)
        {
            output2 = 0;
            needs2.text = (output2 + "");
            score += 1;
            alreadyRandomizedCall2 = false;
            CallComingIn.Remove(2);
        }
        if (output3 == HoleNumBValue && CallComingIn.Contains(3) && HoleNumTValue == 3)
        {
            output3 = 0;
            needs3.text = (output3 + "");
            score += 1;
            alreadyRandomizedCall3 = false;
            CallComingIn.Remove(3);
        }
        if (output4 == HoleNumBValue && CallComingIn.Contains(4) && HoleNumTValue == 4)
        {
            output4 = 0;
            needs4.text = (output4 + "");
            score += 1;
            alreadyRandomizedCall4 = false;
            CallComingIn.Remove(4);
        }
        if (output5 == HoleNumBValue && CallComingIn.Contains(5) && HoleNumTValue == 5)
        {
            output5 = 0;
            needs5.text = (output5 + "");
            score += 1;
            alreadyRandomizedCall5 = false;
            CallComingIn.Remove(5);
        }
        if (output6 == HoleNumBValue && CallComingIn.Contains(6) && HoleNumTValue == 6)
        {

            output6 = 0;
            needs6.text = (output6 + "");
            score += 1;
            alreadyRandomizedCall6 = false;
            CallComingIn.Remove(6);
        }
        if (output7 == HoleNumBValue && CallComingIn.Contains(7) && HoleNumTValue == 7)
        {

            output7 = 0;
            needs7.text = (output7 + "");
            score += 1;
            alreadyRandomizedCall7 = false;
            CallComingIn.Remove(7);
        }
        if (output8 == HoleNumBValue && CallComingIn.Contains(8) && HoleNumTValue == 8)
        {
            output8 = 0;
            needs8.text = (output8 + "");
            score += 1;
            alreadyRandomizedCall8 = false;
            CallComingIn.Remove(8);
        }
    }



    public void CallNeeds()
    {
        if (CallComingIn.Contains(1) && !alreadyRandomizedCall1)
        {
            output1 = Random.Range(1, 9);
            needs1.text = (output1 + "");
            alreadyRandomizedCall1 = true;
        }
        if (CallComingIn.Contains(2) && !alreadyRandomizedCall2)
        {
            output2 = Random.Range(1, 9);
            needs2.text = (output2 + "");
            alreadyRandomizedCall2 = true;
;
        }
        if (CallComingIn.Contains(3) && !alreadyRandomizedCall3)
        {
            output3 = Random.Range(1, 9);
            needs3.text = (output3 + "");
            alreadyRandomizedCall3 = true;

        }
        if (CallComingIn.Contains(4) && !alreadyRandomizedCall4)
        {
            output4 = Random.Range(1, 9);
            needs4.text = (output4 + "");
            alreadyRandomizedCall4 = true;

        }
        if (CallComingIn.Contains(5) && !alreadyRandomizedCall5)
        {
            output5 = Random.Range(1, 9);
            needs5.text = (output5 + "");
            alreadyRandomizedCall5 = true;

        }
        if (CallComingIn.Contains(6) && !alreadyRandomizedCall6)
        {
            output6 = Random.Range(1, 9);
            needs6.text = (output6 + "");
            alreadyRandomizedCall6 = true;

        }
        if (CallComingIn.Contains(7) && !alreadyRandomizedCall7)
        {
            output7 = Random.Range(1, 9);
            needs7.text = (output7 + "");
            alreadyRandomizedCall7 = true;

        }
        if (CallComingIn.Contains(8) && !alreadyRandomizedCall8)
        {
            output8 = Random.Range(1, 9);
            needs8.text = (output8 + "");
            alreadyRandomizedCall8 = true;

        }
    }






    //make Random hole that needs call
    public int Call() 
    {
        topHoleCall = Random.Range(1, 9);

        CallComingIn.Add(topHoleCall);

        callInstances = CallComingIn.Count(n => n == topHoleCall);

        //repeat checker + overflow check to not crash
        if (callInstances == 2 && Overflow == false)
        {
            CallComingIn.Remove(topHoleCall);
            Call() ; 
        }
        else if(callInstances != 2 && Overflow == false)
        {
            //used for call needs
            int topHoleCall = callComing; 
            return (callComing);   
        }
        else if(Overflow == true);
        {
            callComing = 0;
        }

        return callComing;
    }


}
