using UnityEngine;

public class Linerenderer : MonoBehaviour
{

    private LineRenderer lr;
    private Vector2[] points;

    private void Awake()
    {
        lr = GetComponent<LineRenderer>();
    }



    public void SetUpLine(Vector2[] points)
    {
        lr.positionCount = points.Length;
        this.points = points;
    }


    private void Update()
    {
        for (int i = 0; i < points.Length; i++)
        {
            lr.SetPosition(i, points[i]);
        }
    }

}
