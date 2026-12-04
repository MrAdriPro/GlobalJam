using DG.Tweening;
using TMPro;
using UnityEngine;

public class PlayerInputSelector : MonoBehaviour
{
    [Header("PlayerInput")]
    public CanvasGroup inputSelectorPanel;
    public TextMeshProUGUI inputText;
    public int playerIndex;
    public PlayerInput playerInput;
    string[] controllers;
    private PlayerSpawner playerSpawner;
    public PlayerInput.InputDevice inputDevice;

    int currentController = 0;
    public bool selectedInput = false;
    private void Start()
    {
        GetComponentInChildren<M_ArrowController>().notSelectedNeeded = true;
        playerSpawner = GameObject.FindAnyObjectByType<PlayerSpawner>();

        if (playerIndex == 0)
            selectedInput = playerSpawner.player1Spawned;
        else selectedInput = playerSpawner.player2Spawned;

        if (selectedInput)
        {
            inputSelectorPanel.DOFade(0, 0f);
            if (playerIndex == 0)
            {
                inputDevice = playerSpawner.player1Device;
            }
            else
            {
                inputDevice = playerSpawner.player2Device;
            }

            playerInput.inputDevice = inputDevice;
        }

        else inputSelectorPanel.DOFade(1, 1f);

        BuildControllerList();

        if (controllers.Length > 1) 
        {
            inputText.text = $"{currentController + 1} - {controllers[playerIndex]}";

        }

        GameObject player = null;
        if (playerIndex == 1) player = GameObject.FindGameObjectWithTag("Player1");

        if (player)
        {
            PlayerInputSelector otherPlayerInputSelector = player.GetComponentInChildren<PlayerInputSelector>();


            if ((int)otherPlayerInputSelector.inputDevice == 0)
            {
                if (controllers.Length > 1)
                    currentController = 1;
                else currentController = 0;
            }
            else if ((int)otherPlayerInputSelector.inputDevice == 1)
            {
                if (controllers.Length > 2)
                    currentController = 2;
                else currentController = 0;
            }
            else if ((int)otherPlayerInputSelector.inputDevice == 2)
            {
                if (controllers.Length > 2)
                    currentController = 1;
                else currentController = 0;
            }

            inputText.text = $"{currentController + 1} - {controllers[currentController]}";
        }

    }

    void Update()
    {
        if (selectedInput) 
        {
            inputSelectorPanel.alpha = 0;
        }

        //Solo se rehace la lista cuando se conecta o desconecta un mando
        if (controllers == null || controllers.Length != GamepadInput.Count + 1)
            BuildControllerList();
    }

    //Opcion 0 = teclado, opcion 1 = primer mando (Joystick1), opcion 2 = segundo mando (Joystick2)
    private void BuildControllerList()
    {
        controllers = new string[GamepadInput.Count + 1];
        controllers[0] = "Teclado y raton";
        for (int i = 0; i < GamepadInput.Count; i++)
        {
            controllers[i + 1] = GamepadInput.GetName(i);
        }
    }

    public void ChangeSelector(int index) 
    {
        if (!selectedInput && !GameObject.FindAnyObjectByType<PauseMenu>().isPaused)
        {

            currentController = currentController + index;


            if (currentController < 0) currentController = controllers.Length - 1;
            else if (currentController > controllers.Length - 1) currentController = 0;

            GameObject player = null;
            if (playerIndex == 1) player = GameObject.FindGameObjectWithTag("Player1");

            if (player)
            {
                PlayerInputSelector otherPlayerInputSelector = player.GetComponentInChildren<PlayerInputSelector>();


                if ((int)otherPlayerInputSelector.inputDevice == 0)
                {
                    if (controllers.Length > 1)
                        currentController = 1;
                    else currentController = 0;
                }
                else if ((int)otherPlayerInputSelector.inputDevice == 1)
                {
                    if (controllers.Length > 2)
                        currentController = 2;
                    else currentController = 0;
                }
                else if ((int)otherPlayerInputSelector.inputDevice == 2)
                {
                    if (controllers.Length > 2)
                        currentController = 1;
                    else currentController = 0;
                }

            }

            inputText.text = $"{currentController + 1} - {controllers[currentController]}";
        }
    }

    public void SelectController() 
    {
        if (!selectedInput && !GameObject.FindAnyObjectByType<PauseMenu>().isPaused)
        {
            playerInput.inputDevice = (PlayerInput.InputDevice)currentController;
            inputDevice = (PlayerInput.InputDevice)currentController;
            inputSelectorPanel.DOFade(0, 0.5f);
            selectedInput = true;
        }
    }
}
