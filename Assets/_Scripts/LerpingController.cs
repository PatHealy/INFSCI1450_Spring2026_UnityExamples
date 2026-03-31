using UnityEngine;
using UnityEngine.InputSystem;

public class LerpingController : MonoBehaviour
{
    public Vector3 goalPosition;

    public Transform anchorW, anchorA, anchorS, anchorD;
    private Vector3 initialPosition;

    private void Awake()
    {
        initialPosition = transform.position;
    }

    private void FixedUpdate()
    {
        transform.position = Vector3.Lerp(transform.position, goalPosition, 0.1f);
    }

    private void Update()
    {
        if (Keyboard.current.aKey.isPressed)
        {
            goalPosition = anchorA.position;
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            goalPosition = anchorS.position;
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            goalPosition = anchorD.position;
        }
        else if (Keyboard.current.wKey.isPressed)
        {
            goalPosition = anchorW.position;
        }
        else
        {
            goalPosition = initialPosition;
        }
    }
}
