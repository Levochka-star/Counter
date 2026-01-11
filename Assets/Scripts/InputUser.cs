using System;
using UnityEngine;

public class InputUser : MonoBehaviour
{
    private KeyCode _mouseWheel = KeyCode.Mouse2;
    private bool isCoroutineRun = false;

    public event Action<bool> couroutineChange;

    private void Update()
    {
        if (Input.GetKeyDown(_mouseWheel))
        {
            if (isCoroutineRun == false)
            {
                isCoroutineRun = true;

                couroutineChange?.Invoke(isCoroutineRun);
            }
            else
            {
                isCoroutineRun = false;

                couroutineChange?.Invoke(isCoroutineRun);
            }
        }
    }
}
