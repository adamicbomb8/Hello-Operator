using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class Call_Generator : MonoBehaviour
{
    [SerializeField] private float randomTime;

    [Header("Calls")]
    public int topHoleCall;
    public int bottomHoleCall;
    public int dial;

    [SerializeField] private int callInstances; 
    [SerializeField] private int Calls; 

    [SerializeField] private bool Overflow;

    public List<int> CallComingIn = new List<int>();
    public List<int> CallOutput = new List<int>();
    public List<int> DialFrequencie = new List<int>();
    void Start()
    {
        randomTime = Random.Range(3, 10);
    }

    // Update is called once per frame
    void Update()
    {

        Calls = CallComingIn.Count;        

        if (Calls == 8)
        {
            Overflow = true;
        }
        else
        {
            Overflow = false;
        }

        if (randomTime > 0.1)
        {
            randomTime -= Time.deltaTime;
        }
        else
        {
            randomTime = Random.Range(3, 10);
            
            if (Overflow == false)
            {
                Call();
            }
        }

    }

    public void Call()
    {
        topHoleCall = Random.Range(1, 9);
        bottomHoleCall = Random.Range(1, 9);
        dial = Random.Range(1, 12);

        CallComingIn.Add(topHoleCall);
        CallOutput.Add(bottomHoleCall);
        DialFrequencie.Add(dial);

        callInstances = CallComingIn.Count(n => n == topHoleCall);

        if (callInstances == 2 && Overflow == false)
        {
            CallComingIn.Remove(topHoleCall);
            CallComingIn.Remove(bottomHoleCall);
            CallComingIn.Remove(dial);
            Call();
        }
    }


}
