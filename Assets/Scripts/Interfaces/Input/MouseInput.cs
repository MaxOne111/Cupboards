using UnityEngine;

public class MouseInput : IInput
{
    public bool GetInput() => Input.GetMouseButtonDown(0);
}