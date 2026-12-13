using UnityEngine;using UnityEngine.UI;

public class Toggle_Logic_Bottom : MonoBehaviour
{
    [SerializeField] private Toggle[] _toggleGroup;

    [SerializeField] public int HoleNumB;

    public int GetValue()
    {
        return HoleNumB; // Return the value of holeNumT
    }

    public void WhichBottomHoleSelected(int toggleIndex)
    {
        switch (toggleIndex)
        {
            case 0:
                Debug.Log("Bottom Hole 1");
                HoleNumB = 1;
                break;
            case 1:
                Debug.Log("Bottom Hole 2");
                HoleNumB = 2;
                break;
            case 2:
                Debug.Log("Bottom Hole 3");
                HoleNumB = 3;
                break;
            case 3:
                Debug.Log("Bottom Hole 4");
                HoleNumB = 4;
                break;
            case 4:
                Debug.Log("Bottom Hole 5");
                HoleNumB = 5;
                break;
            case 5:
                Debug.Log("Bottom Hole 6");
                HoleNumB = 6;
                break;
            case 6:
                Debug.Log("Bottom Hole 7");
                HoleNumB = 7;
                break;
            case 7:
                Debug.Log("Bottom Hole 8");
                HoleNumB = 8;
                break;
            default:
                Debug.LogWarning("No hole selected");
                HoleNumB = 0;
                break;
        }
    }
}