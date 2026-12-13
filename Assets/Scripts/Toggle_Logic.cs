using UnityEngine;using UnityEngine.UI;

public class Toggle_Logic : MonoBehaviour
{
    [SerializeField] private Toggle[] _toggleGroup;

    [SerializeField] public int HoleNumT;

    public int GetValue()
    {
        return HoleNumT; // Return the value of holeNumT
    }

    public void WhichHoleSelected(int toggleIndex)
    {
        switch (toggleIndex)
        {
            case 0:
                Debug.Log("Hole 1");
                HoleNumT = 1;
                break;
            case 1:
                Debug.Log("Hole 2");
                HoleNumT = 1;
                break;
            case 2:
                Debug.Log("Hole 3");
                HoleNumT = 1;
                break;
            case 3:
                Debug.Log("Hole 4");
                HoleNumT = 1;
                break;
            case 4:
                Debug.Log("Hole 5");
                HoleNumT = 1;
                break;
            case 5:
                Debug.Log("Hole 6");
                HoleNumT = 1;
                break;
            case 6:
                Debug.Log("Hole 7");
                HoleNumT = 1;
                break;
            case 7:
                Debug.Log("Hole 8");
                HoleNumT = 1;
                break;
            default:
                Debug.LogWarning("No hole selected");
                HoleNumT = 0;
                break;
        }
    }
}