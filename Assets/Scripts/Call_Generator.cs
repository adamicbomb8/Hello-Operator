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

    [SerializeField] private Info_Tracker CurrentInput;
    [SerializeField] private Info_Tracker CurrentOutput;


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

    void Start()
    {


        CurrentOutput = GetComponent<Info_Tracker>();
        CurrentInput = GetComponent<Info_Tracker>();

        public int currentOut;
        public int currentIn;
        
        //set Random time
        RandomTime = Random.Range(3, 10);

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

        currentOut = CurrentOutput;
        currentIn = CurrentInput;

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
            RandomTime = Random.Range(3, 10);
            
            //if there is no overflow it can make another call when timer done
            if (Overflow == false)
            {
                Call();
                CallComingFromBool();
                CallNeeds();
            }
        }
        
    }

    //calls needs logic
    public void CallComingFromBool()
    {
        if (topHoleCall == 1)
        {
            callInstance1 = true;
        }
        else if (topHoleCall == 2)
        {
            callInstance2 = true;
        }
        else if (topHoleCall == 3)
        {
            callInstance3 = true;
        }
        else if (topHoleCall == 4)
        {
            callInstance4 = true;
        }
        else if (topHoleCall == 5)
        {
            callInstance5 = true;
        }
        else if (topHoleCall == 6)
        {
            callInstance6 = true;
        }
        else if (topHoleCall == 7)
        {
            callInstance7 = true;
        }
        else if (topHoleCall == 8)
        {
            callInstance8 = true;
        }
    }


    public void callChecker()
    {
        if (output1 == currentIn && callInstance1 && currentOut == 1)
        {
            callInstance1 = false;
            output1 = 0;
        }
        if (output2 == currentIn && callInstance2 && currentOut == 2)
        {
            callInstance1 = false;
            output2 = 0;
        }
        if (output3 == currentIn && callInstance3 && currentOut == 3)
        {
            callInstance1 = false;
            output3 = 0;
        }
        if (output4 == currentIn && callInstance4 && currentOut == 4)
        {
            callInstance1 = false;
            output4 = 0;
        }
        if (output5 == currentIn && callInstance5 && currentOut == 5)
        {
            callInstance1 = false;
            output5 = 0;
        }
        if (output6 == currentIn && callInstance6 && currentOut == 6)
        {
            callInstance1 = false;
            output6 = 0;
        }
        if (output7 == currentIn && callInstance7 && currentOut == 7)
        {
            callInstance1 = false;
            output7 = 0;
        }
        if (output8 == currentIn && callInstance8 && currentOut == 8)
        {
            callInstance1 = false;
            output8 = 0;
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
            return (callComing);   
        }
        else if(Overflow == true);
        {
            callComing = 0;
        }

        return callComing;
    }


}
