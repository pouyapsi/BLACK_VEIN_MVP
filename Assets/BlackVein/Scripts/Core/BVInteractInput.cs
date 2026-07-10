using UnityEngine.InputSystem;

public static class BVInteractInput
{
    public static bool ReadInteractPressed()
    {
        bool pressed = false;

        if (Keyboard.current != null)
        {
            pressed = Keyboard.current.eKey.wasPressedThisFrame;
        }

        Gamepad gamepad = GetActiveGamepad();

        if (gamepad != null)
        {
            pressed = pressed || gamepad.buttonSouth.wasPressedThisFrame;
        }

        return pressed;
    }

    public static bool ReadCancelPressed()
    {
        bool pressed = false;

        if (Keyboard.current != null)
        {
            pressed = Keyboard.current.escapeKey.wasPressedThisFrame;
        }

        Gamepad gamepad = GetActiveGamepad();

        if (gamepad != null)
        {
            pressed = pressed || gamepad.buttonEast.wasPressedThisFrame;
        }

        return pressed;
    }

    public static Gamepad GetActiveGamepad()
    {
        if (Gamepad.current != null) return Gamepad.current;
        if (Gamepad.all.Count > 0) return Gamepad.all[0];
        return null;
    }
}
