using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class M_ArrowController : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    public Button leftArrow;
    public Button rightArrow;
    public PlayerInputSelector playerInputSelector;
    private bool selected = false;
    public bool notSelectedNeeded = false;
    private bool wasPressingLeft = false;
    private bool wasPressingRight = false;
    public bool isMenu = false;
    private float deadzone = 0.5f; // Umbral para detectar el input
    private void Update()
    {
        if (selected || notSelectedNeeded)
        {
            float horizontal = 0;


            if (isMenu) 
            {
                horizontal = Input.GetAxisRaw("Horizontal") + GamepadInput.Horizontal(0) + GamepadInput.Horizontal(1);

            }

            if (playerInputSelector != null)
            {
                GameObject player = null;
                if (playerInputSelector.playerIndex == 1) player = GameObject.FindGameObjectWithTag("Player1");

                if (player)
                {
                    PlayerInputSelector otherPlayerInputSelector = player.GetComponentInChildren<PlayerInputSelector>();

                    if ((int)otherPlayerInputSelector.inputDevice == 0)
                    {
                        horizontal = GamepadInput.Horizontal(0) + GamepadInput.Horizontal(1);

                        if (GamepadInput.SubmitDown(1))
                        {
                            if (GamepadInput.Count > 1)
                            {

                                if (GetComponent<Button>())
                                    GetComponent<Button>().onClick?.Invoke();
                            }
                        }
                        if (GamepadInput.SubmitDown(0) || Input.GetKeyDown(KeyCode.Return))
                        {
                            if (GetComponent<Button>())
                                GetComponent<Button>().onClick?.Invoke();
                        }
                    }
                    else if ((int)otherPlayerInputSelector.inputDevice == 1)
                    {
                        horizontal = Input.GetAxisRaw("Horizontal") + GamepadInput.Horizontal(1);

                        if (GamepadInput.SubmitDown(1))
                        {
                            if (GamepadInput.Count > 1)
                            {

                                if (GetComponent<Button>())
                                    GetComponent<Button>().onClick?.Invoke();
                            }
                        }

                        if (Input.GetButtonDown("Submit"))
                        {
                            if (GetComponent<Button>())
                                GetComponent<Button>().onClick?.Invoke();
                        }
                    }
                    else if ((int)otherPlayerInputSelector.inputDevice == 2)
                    {
                        horizontal = Input.GetAxisRaw("Horizontal") + GamepadInput.Horizontal(0);
                        if ((GamepadInput.SubmitDown(0) || Input.GetButtonDown("Submit") || Input.GetKeyDown(KeyCode.Return)))
                        {
                            if (GetComponent<Button>())
                                GetComponent<Button>().onClick?.Invoke();
                        }
                    }
                }
                else
                {
                    horizontal = Input.GetAxisRaw("Horizontal") + GamepadInput.Horizontal(0) + GamepadInput.Horizontal(1);
                    if ((GamepadInput.SubmitDown(0) || GamepadInput.SubmitDown(1) || Input.GetButtonDown("Submit") || Input.GetKeyDown(KeyCode.Return)) && GetComponent<Button>())
                    {
                        GetComponent<Button>().onClick?.Invoke();
                    }
                }
            }

            // Detectar primera pulsaci�n izquierda
            if (horizontal < -deadzone && !wasPressingLeft)
            {
                leftArrow.onClick.Invoke();
                wasPressingLeft = true;
            }
            // Detectar primera pulsaci�n derecha
            else if (horizontal > deadzone && !wasPressingRight)
            {
                rightArrow.onClick.Invoke();
                wasPressingRight = true;
            }

            // Reset cuando el joystick vuelve al centro
            if (Mathf.Abs(horizontal) < deadzone)
            {
                wasPressingLeft = false;
                wasPressingRight = false;
            }



        }
    }

    public void OnSelect(BaseEventData eventData)
    {
        selected = true;
    }

    public void OnDeselect(BaseEventData eventData)
    {
        selected = false;
    }
}
