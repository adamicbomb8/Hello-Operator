using UnityEngine;
using System.Collections.Generic;
using System.Threading.Tasks.Dataflow;

public class LrTesting : MonoBehaviour
{

    List<float> points = new List<float>();
    [SerializeField] private Line_renderer line;

    public float topHoleNum;
    public float bottomHoleNum;



    private void Start()
    {
        points = (topHoleNum, 2.5, bottomHoleNum, -3.8);

        line.SetUpLine(points);
    }



}
