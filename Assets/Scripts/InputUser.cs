using System;
using UnityEngine;

public class InputUser : MonoBehaviour
{
    private KeyCode _mouseWheel = KeyCode.Mouse2;

    public event Action ToggleCounterPressed;

    private void Update()
    {
        if (Input.GetKeyDown(_mouseWheel))
        {
            ToggleCounterPressed?.Invoke();
        }
    }
}