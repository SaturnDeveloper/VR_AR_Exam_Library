using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static bool Click()
    {
        return Input.GetMouseButtonDown(0);
    }

    public static Vector2 Pointer()
    {
        return Input.mousePosition;
    }
} // if (InputManager.Click())