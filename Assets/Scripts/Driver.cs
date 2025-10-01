using UnityEngine;
using UnityEngine.InputSystem;

public class Driver : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float rotationSpeed = 180f;

    void Update()
    {
        if (Keyboard.current.wKey.isPressed)
        {
            transform.Translate(Vector3.up * (Time.deltaTime * speed), Space.Self);
        }
        if (Keyboard.current.sKey.isPressed)
        {
            transform.Translate(Vector3.down * (Time.deltaTime * speed), Space.Self);
        }
        if (Keyboard.current.aKey.isPressed)
        {
            transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
        }
        if (Keyboard.current.dKey.isPressed)
        {
            transform.Rotate(0, 0, -rotationSpeed * Time.deltaTime);
        }
    }
}