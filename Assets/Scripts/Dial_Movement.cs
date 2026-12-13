using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

public class Circle_S : MonoBehaviour
{

    [SerializeField] Transform handle;
    [SerializeField] Image fill;
    [SerializeField] TextMeshPro valText;
    Vector3 mousePos;

    void Start()
    {
        valText = GetComponent<TextMeshPro>();
    }

    public void OnHandleDrag()
    {
        Vector3 mousePos = Mouse.current.position.ReadValue();
        Vector3 dir = mousePos - handle.position;
        float angle = Mathf.Atan2 (dir.y, dir.x) * Mathf.Rad2Deg; 
        angle = (angle<=0) ? (360+angle) : angle;

        if (angle<=255 || angle>= 315)
        {
            Quaternion r = Quaternion.AngleAxis (angle + 315f, Vector3.forward);
            handle.rotation = r;
            angle = ((angle >= 315)?(angle - 360) : angle) + 45;
            fill.fillAmount = 0.75f - (angle/360);
            valText.text = Mathf.Round ((fill.fillAmount * 100)/0.75f).ToString ();
        }

    }
}
