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

    [SerializeField] public bool callInstance1;
    [SerializeField] public int dial1;
    [SerializeField] public int output1;
    [SerializeField] public bool alreadyRandomizedCall1;

    [SerializeField] public bool callInstance2;
    [SerializeField] public int dial2;
    [SerializeField] public int output2;
    [SerializeField] public bool alreadyRandomizedCall2;

    [SerializeField] public bool callInstance3;
    [SerializeField] public int dial3;
    [SerializeField] public int output3;
    [SerializeField] public bool alreadyRandomizedCall3;

    [SerializeField] public bool callInstance4;
    [SerializeField] public int dial4;
    [SerializeField] public int output4;
    [SerializeField] public bool alreadyRandomizedCall4;

    [SerializeField] public bool callInstance5;
    [SerializeField] public int dial5;
    [SerializeField] public int output5;
    [SerializeField] public bool alreadyRandomizedCall5;

    [SerializeField] public bool callInstance6;
    [SerializeField] public int dial6;
    [SerializeField] public int output6;
    [SerializeField] public bool alreadyRandomizedCall6;

    [SerializeField] public bool callInstance7;
    [SerializeField] public int dial7;
    [SerializeField] public int output7;
    [SerializeField] public bool alreadyRandomizedCall7;

    [SerializeField] public bool callInstance8;
    [SerializeField] public int dial8;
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
    [SerializeField] public int score;


    public int GetValue()
    {
        return score; // Return the value of holeNumT
    }

    void Start()
    {



        //set Random time
        RandomTime = Random.Range(0.5f, 2);

        callInstance1 = false;
        callInstance2 = false;
        callInstance3 = false;
        callInstance4 = false;
        callInstance5 = false;
        callInstance6 = false;
        callInstance7 = false;
        callInstance8 = false;
    
    }

    // Update is called once per frame
    void Update()
    {
        callChecker();

        HoleNumT = FindFirstObjectByType<Toggle_Logic>();
        HoleNumB = FindFirstObjectByType<Toggle_Logic_Bottom>();


        //how many calls there are 0-8
        Calls = CallComingIn.Count;        

        if (Calls == 8)
        {
            //overflow is if there are no more calls able to exist
            Overflow = true;
        }
        else
        {
            //calls can still be made
            Overflow = false;
        }

        //Random timer
        if (RandomTime > 0.1)
        {
            RandomTime -= Time.deltaTime;
        }
        else
        {
            //make new time for Random timer
            RandomTime = Random.Range(0.5f, 3);
            
            //if there is no overflow it can make another call when timer done
            if (Overflow == false)
            {
                Call();
                CallComingFromBool();
                CallNeeds();
            }
        
        callChecker();
    
        }


        ScoreBoard.text = ("Calls: ")+ score + ("/30");

        
        
    }

    //calls needs logic
    public void CallComingFromBool()
    {
        if (CallComingIn.Contains(1))
        {
            callInstance1 = true;
        }
        if (CallComingIn.Contains(2))
        {
            callInstance2 = true;
        }
        if (CallComingIn.Contains(3))
        {
            callInstance3 = true;
        }
        if (CallComingIn.Contains(4))
        {
            callInstance4 = true;
        }
        if (CallComingIn.Contains(5))
        {
            callInstance5 = true;
        }
        if (CallComingIn.Contains(6))
        {
            callInstance6 = true;
        }
        if (CallComingIn.Contains(7))
        {
            callInstance7 = true;
        }
        if (CallComingIn.Contains(8))
        {
            callInstance8 = true;
        }
    }


    public void callChecker()
    {

        int HoleNumTValue = HoleNumT.GetValue(); // Assuming GetValue() returns an int
        int HoleNumBValue = HoleNumB.GetValue();



        if (output1 == HoleNumBValue && callInstance1 && HoleNumTValue == 1)
        {
            callInstance1 = false;

            output1 = 0;
            needs1.text = (output1 + "");
            score += 1;
            callInstance1 = false;
            alreadyRandomizedCall1 = false;
            CallComingIn.Remove(1);
        }
        if (output2 == HoleNumBValue && callInstance2 && HoleNumTValue == 2)
        {
            callInstance1 = false;
            output2 = 0;
            needs2.text = (output2 + "");
            score += 1;
            callInstance2 = false;
            alreadyRandomizedCall2 = false;
            CallComingIn.Remove(2);
        }
        if (output3 == HoleNumBValue && callInstance3 && HoleNumTValue == 3)
        {
            callInstance1 = false;
            output3 = 0;
            needs3.text = (output3 + "");
            score += 1;
            callInstance3 = false;
            alreadyRandomizedCall3 = false;
            CallComingIn.Remove(3);
        }
        if (output4 == HoleNumBValue && callInstance4 && HoleNumTValue == 4)
        {
            callInstance1 = false;
            output4 = 0;
            needs4.text = (output4 + "");
            score += 1;
            callInstance4 = false;
            alreadyRandomizedCall4 = false;
            CallComingIn.Remove(4);
        }
        if (output5 == HoleNumBValue && callInstance5 && HoleNumTValue == 5)
        {
            callInstance1 = false;
            output5 = 0;
            needs5.text = (output5 + "");
            score += 1;
            callInstance5 = false;
            alreadyRandomizedCall5 = false;
            CallComingIn.Remove(5);
        }
        if (output6 == HoleNumBValue && callInstance6 && HoleNumTValue == 6)
        {
            callInstance1 = false;
            output6 = 0;
            needs6.text = (output6 + "");
            score += 1;
            callInstance6 = false;
            alreadyRandomizedCall6 = false;
            CallComingIn.Remove(6);
        }
        if (output7 == HoleNumBValue && callInstance7 && HoleNumTValue == 7)
        {
            callInstance1 = false;
            output7 = 0;
            needs7.text = (output7 + "");
            score += 1;
            callInstance7 = false;
            alreadyRandomizedCall7 = false;
            CallComingIn.Remove(7);
        }
        if (output8 == HoleNumBValue && callInstance8 && HoleNumTValue == 8)
        {
            callInstance1 = false;
            output8 = 0;
            needs8.text = (output8 + "");
            score += 1;
            callInstance8 = false;
            alreadyRandomizedCall8 = false;
            CallComingIn.Remove(8);
        }
    }



    public void CallNeeds()
    {
        if (callInstance1 && !alreadyRandomizedCall1)
        {
            output1 = Random.Range(1, 9);
            dial1 = Random.Range(1, 12);
            needs1.text = (output1 + "");
            alreadyRandomizedCall1 = true;
            
        }
        if (callInstance2 && !alreadyRandomizedCall2)
        {
            output2 = Random.Range(1, 9);
            dial2 = Random.Range(1, 12);
            needs2.text = (output2 + "");
            alreadyRandomizedCall2 = true;

        }
        if (callInstance3 && !alreadyRandomizedCall3)
        {
            output3 = Random.Range(1, 9);
            dial3 = Random.Range(1, 12);
            needs3.text = (output3 + "");
            alreadyRandomizedCall3 = true;

        }
        if (callInstance4 && !alreadyRandomizedCall4)
        {
            output4 = Random.Range(1, 9);
            dial4 = Random.Range(1, 12);
            needs4.text = (output4 + "");
            alreadyRandomizedCall4 = true;

        }
        if (callInstance5 && !alreadyRandomizedCall5)
        {
            output5 = Random.Range(1, 9);
            dial5 = Random.Range(1, 12);
            needs5.text = (output5 + "");
            alreadyRandomizedCall5 = true;

        }
        if (callInstance6 && !alreadyRandomizedCall6)
        {
            output6 = Random.Range(1, 9);
            dial6 = Random.Range(1, 12);
            needs6.text = (output6 + "");
            alreadyRandomizedCall6 = true;

        }
        if (callInstance7 && !alreadyRandomizedCall7)
        {
            output7 = Random.Range(1, 9);
            dial7 = Random.Range(1, 12);
            needs7.text = (output7 + "");
            alreadyRandomizedCall7 = true;

        }
        if (callInstance8 && !alreadyRandomizedCall8)
        {
            output8 = Random.Range(1, 9);
            dial8 = Random.Range(1, 12);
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
            CallComingFromBool();
            callChecker();
            return (callComing);   
        }
        else if(Overflow == true);
        {
            callComing = 0;
        }

        return callComing;
    }


}
