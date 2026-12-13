using UnityEngine;
using UnityEngine.UI;

public class Circle_Scroller : MonoBehaviour
{

    [SerializeField] Transform handle;
    [SerializeField] Image fill;
    [SerializeField] Text valText;
    Vector3 mousePos;

    public void OnHandleDrag()
    {
        mousePos = Input.mousePosition;
        Vector2 dir = mousePos - handle.position;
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
