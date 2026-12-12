using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class Call_Generator : MonoBehaviour
{
    [SerializeField] private float randomTime;

    [Header("Call Overflow Logic")]

    public int topHoleCall;
    private int callComing;

    [SerializeField] private int callInstances; 
    [SerializeField] private int Calls; 

    [SerializeField] private bool Overflow;

    public List<int> CallComingIn = new List<int>();


    [Header("Call Instances")]

    public bool callInstance1;
    public bool callInstance2;
    public bool callInstance3;
    public bool callInstance4;
    public bool callInstance5;
    public bool callInstance6;
    public bool callInstance7;
    public bool callInstance8;


    void Start()
    {
        
        //set random time
        randomTime = Random.Range(3, 10);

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

        //random timer
        if (randomTime > 0.1)
        {
            randomTime -= Time.deltaTime;
        }
        else
        {
            //make new time for random timer
            randomTime = Random.Range(3, 10);
            
            //if there is no overflow it can make another call when timer done
            if (Overflow == false)
            {
                Call();
                CallComingFromBool();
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







    //make random hole that needs call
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
