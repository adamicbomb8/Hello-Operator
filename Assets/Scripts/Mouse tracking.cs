using UnityEngine;
using UnityEngine.InputSystem;
public class Mousetracking : MonoBehaviour
{


    
    [SerializeField] private Input mousePosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mousePosition = GetComponent<Input>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Input.mousePosition;
    }
}
