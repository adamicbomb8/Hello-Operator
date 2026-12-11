using UnityEngine;

public class LrTesting : MonoBehaviour
{

    [SerializeField] private Transform[] points;
    [SerializeField] private Line_renderer line;


    private void Start()
    {
        line.SetUpLine(points);
    }



}
