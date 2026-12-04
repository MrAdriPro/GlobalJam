using UnityEngine;
using UnityEngine.InputSystem;

//Lee los mandos con el Input System nuevo: Gamepad.all solo tiene mandos reales (Xbox, PlayStation...),
//sin huecos vacios ni otros dispositivos que el Input Manager antiguo cuenta como joystick
public static class GamepadInput
{
    public static int Count => Gamepad.all.Count;

    public static Gamepad Get(int index)
    {
        if (index < 0 || index >= Gamepad.all.Count) return null;
        return Gamepad.all[index];
    }

    public static string GetName(int index)
    {
        Gamepad pad = Get(index);
        if (pad == null) return "";
        return pad.displayName;
    }

    public static float Horizontal(int index)
    {
        Gamepad pad = Get(index);
        if (pad == null) return 0f;
        return pad.leftStick.x.ReadValue();
    }

    //Cualquier boton principal de cualquier mando (A, B, X, Y o Start)
    public static bool AnyButtonDown()
    {
        for (int i = 0; i < Gamepad.all.Count; i++)
        {
            Gamepad pad = Gamepad.all[i];
            if (pad.buttonSouth.wasPressedThisFrame || pad.buttonEast.wasPressedThisFrame || pad.buttonWest.wasPressedThisFrame
                || pad.buttonNorth.wasPressedThisFrame || pad.startButton.wasPressedThisFrame)
                return true;
        }
        return false;
    }

    //Boton A en Xbox (X en PlayStation)
    public static bool SubmitDown(int index)
    {
        Gamepad pad = Get(index);
        if (pad == null) return false;
        return pad.buttonSouth.wasPressedThisFrame;
    }
}
