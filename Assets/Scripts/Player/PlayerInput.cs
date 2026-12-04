using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    public enum InputDevice { KeyboardMouse, Joystick1, Joystick2 }

    [Header("Configuración del Jugador")]
    public InputDevice inputDevice = InputDevice.KeyboardMouse;
    [SerializeField] private int playerIndex = 0;

    public bool invertAllControllers = false;

    // Propiedades públicas - Compatible con tus scripts
    public float horizontalInput { get; private set; }
    public float verticalInput { get; private set; }
    public Vector2 LookInput { get; private set; }

    // Botones
    public bool JumpButton { get; private set; }
    public bool JumpButtonDown { get; private set; }
    public bool CrouchButton { get; private set; }
    public bool CrouchButtonDown { get; private set; }
    public bool CrouchButtonUp { get; private set; }
    public bool RunButton { get; private set; }

    // Keys específicas (para WallRunning y Climbing)
    public bool UpwardsRunKey { get; private set; }
    public bool DownwardsRunKey { get; private set; }
    public bool ForwardKey { get; private set; }
    public bool Throw { get; private set; }
    public bool Ability { get; private set; }
    public bool AbilityStay { get; private set; }

    public bool EasterEgg { get; private set; }

    void Update()
    {
        switch (inputDevice)
        {
            case InputDevice.KeyboardMouse:
                ReadKeyboardMouseInput();
                break;
            case InputDevice.Joystick1:
                ReadJoystickInput(1);
                break;
            case InputDevice.Joystick2:
                ReadJoystickInput(2);
                break;
        }
    }

    void ReadKeyboardMouseInput()
    {
        // Movimiento (GetAxisRaw para respuesta instantánea)
        if (!invertAllControllers)
        {
            horizontalInput = Input.GetAxisRaw("Horizontal");
            verticalInput = Input.GetAxisRaw("Vertical");
        }
        else 
        {
            horizontalInput = -Input.GetAxisRaw("Horizontal");
            verticalInput = -Input.GetAxisRaw("Vertical");
        }

        if (!invertAllControllers)
        {
            // Ratón
            LookInput = new Vector2(
                Input.GetAxis("Mouse X"),
                Input.GetAxis("Mouse Y")
            );
        }
        else 
        {
            // Ratón
            LookInput = new Vector2(
                -Input.GetAxis("Mouse X"),
                -Input.GetAxis("Mouse Y")
            );
        }



        // Botones
        JumpButton = Input.GetButton("Jump");
        JumpButtonDown = Input.GetButtonDown("Jump");
        CrouchButton = Input.GetButton("Crouch");
        CrouchButtonDown = Input.GetButtonDown("Crouch");
        CrouchButtonUp = Input.GetButtonUp("Crouch");
        RunButton = Input.GetButton("Run");
        Throw = Input.GetButton("Fire1");
        Ability = Input.GetButtonDown("Fire2");
        AbilityStay = Input.GetButton("Fire2");

        // Keys específicas
        UpwardsRunKey = Input.GetKey(KeyCode.LeftShift);
        DownwardsRunKey = Input.GetKey(KeyCode.LeftControl);
        ForwardKey = Input.GetKey(KeyCode.W);
        EasterEgg = Input.GetButtonDown("Fire3");
    }

    void ReadJoystickInput(int joystickNumber)
    {
        //Joystick1 = primer mando conectado, Joystick2 = segundo
        UnityEngine.InputSystem.Gamepad pad = GamepadInput.Get(joystickNumber - 1);
        if (pad == null)
        {
            ClearInput();
            return;
        }

        Vector2 move = pad.leftStick.ReadValue();
        Vector2 look = pad.rightStick.ReadValue();
        if (invertAllControllers)
        {
            move = -move;
            look = -look;
        }

        horizontalInput = move.x;
        verticalInput = move.y;
        LookInput = look;


        // Aplicar deadzone
        if (Mathf.Abs(horizontalInput) < 0.2f) horizontalInput = 0f;
        if (Mathf.Abs(verticalInput) < 0.2f) verticalInput = 0f;
        if (LookInput.magnitude < 0.2f) LookInput = Vector2.zero;

        //Botones del mando (A saltar, LB agacharse, RB correr, RT disparar, LT habilidad)
        JumpButton = pad.buttonSouth.isPressed;
        JumpButtonDown = pad.buttonSouth.wasPressedThisFrame;
        CrouchButton = pad.leftShoulder.isPressed;
        CrouchButtonDown = pad.leftShoulder.wasPressedThisFrame;
        CrouchButtonUp = pad.leftShoulder.wasReleasedThisFrame;
        RunButton = pad.rightShoulder.isPressed;
        Throw = pad.rightTrigger.ReadValue() > 0.1f;
        Ability = pad.leftTrigger.ReadValue() > 0.1f;
        AbilityStay = Ability;
        EasterEgg = false;

        UpwardsRunKey = RunButton;
        DownwardsRunKey = CrouchButton;
        ForwardKey = verticalInput > 0.5f;
    }

    //Si el mando se desconecta el jugador se queda quieto en vez de mantener el ultimo input
    private void ClearInput()
    {
        horizontalInput = 0f;
        verticalInput = 0f;
        LookInput = Vector2.zero;
        JumpButton = false;
        JumpButtonDown = false;
        CrouchButton = false;
        CrouchButtonDown = false;
        CrouchButtonUp = false;
        RunButton = false;
        Throw = false;
        Ability = false;
        AbilityStay = false;
        EasterEgg = false;
        UpwardsRunKey = false;
        DownwardsRunKey = false;
        ForwardKey = false;
    }

    public void SetInputDevice(InputDevice device)
    {
        inputDevice = device;
        Debug.Log($"Player {playerIndex + 1} usa: {device}");
    }
}
