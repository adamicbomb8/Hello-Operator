using UnityEngine;
using System.Collections.Generic;
using System.Linq;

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

    [SerializeField] public bool callInstance2;
    [SerializeField] public int dial2;
    [SerializeField] public int output2;

    [SerializeField] public bool callInstance3;
    [SerializeField] public int dial3;
    [SerializeField] public int output3;

    [SerializeField] public bool callInstance4;
    [SerializeField] public int dial4;
    [SerializeField] public int output4;

    [SerializeField] public bool callInstance5;
    [SerializeField] public int dial5;
    [SerializeField] public int output5;  

    [SerializeField] public bool callInstance6;
    [SerializeField] public int dial6;
    [SerializeField] public int output6;

    [SerializeField] public bool callInstance7;
    [SerializeField] public int dial7;
    [SerializeField] public int output7;

    [SerializeField] public bool callInstance8;
    [SerializeField] public int dial8;
    [SerializeField] public int output8;


    [Header("Current State")]

    [SerializeField] private HoleChecker1 CurrentInput;
    [SerializeField] private HoleChecker1 CurrentOutput;
    [SerializeField] private HoleChecker1 CurrentDial;



    void Start()
    {
        CurrentOutput = GetComponent<HoleChecker1>();
        CurrentDial = GetComponent<HoleChecker1>();
        CurrentInput = GetComponent<HoleChecker1>();
        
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


    public void CallNeeds()
    {
        if (callInstance1)
        {
            output1 = Random.Range(1, 9);
            dial1 = Random.Range(1, 12);
        }
        if (callInstance2)
        {
            output2 = Random.Range(1, 9);
            dial2 = Random.Range(1, 12);
        }
        if (callInstance3)
        {
            output3 = Random.Range(1, 9);
            dial3 = Random.Range(1, 12);
        }
        if (callInstance4)
        {
            output4 = Random.Range(1, 9);
            dial4 = Random.Range(1, 12);
        }
        if (callInstance5)
        {
            output5 = Random.Range(1, 9);
            dial5 = Random.Range(1, 12);
        }
        if (callInstance6)
        {
            output6 = Random.Range(1, 9);
            dial6 = Random.Range(1, 12);
        }
        if (callInstance7)
        {
            output7 = Random.Range(1, 9);
            dial7 = Random.Range(1, 12);
        }
        if (callInstance8)
        {
            output8 = Random.Range(1, 9);
            dial8 = Random.Range(1, 12);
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
