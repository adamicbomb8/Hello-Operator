using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LrTesting : MonoBehaviour
{

    [SerializeField] private Line_renderer line;

    [SerializeField] private Clicker topHoleNum;
    public float bottomHoleNum;



    private void Start()
    {
        topHoleNum = GetComponent<Clicker>();

    }



}
