using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class M_ButtonHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler, ISelectHandler, IDeselectHandler
{
    //Variables

    [SerializeField] private MenuButton b_Settings;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private float offset = 450;
    private GameObject hoverObject;
    private RectTransform rt;

    private Vector3 originalPosition;
    private Vector3 endPosition;
    private Coroutine currentCoroutine;
    private TextMeshProUGUI childText = null;
    private Image childImage = null;
    private MainMenuController mainMenuController;
    private PauseMenu pauseMenu;
    private bool _initialized;
    //Functions
    private void Start()
    {
        SetStartingSettings();
    }

    public void OnSelect(BaseEventData eventData)
    {
        //Al pausar se selecciona el boton el mismo frame que se activa, antes de su Start (rt era null)
        SetStartingSettings();

        if (b_Settings.buttonType == ButtonType.MenuButton)
        {
            Vector2 pos = rt.anchoredPosition;
            pos.x -= rt.rect.width / 2 + 25;
            Slider isASlider = GetComponent<Slider>();

            if (isASlider)
            {
                pos.x -= offset;
            }
            mainMenuController.ChangeMainMenuSelectorPosition(pos);
        }
        // Si es un toggle 
        if (mainMenuController)
        {
            M_ToggleSwitch toggle = GetComponent<M_ToggleSwitch>();
            if (toggle) mainMenuController.SetCurrentToggle(toggle);
            else mainMenuController.SetCurrentToggle(null
                );

            if (mainMenuController.audioSource != null && mainMenuController.selectSound != null)
            {
                mainMenuController.audioSource.PlayOneShot(mainMenuController.selectSound);
            }
        }
        else if(pauseMenu)
        {
            pauseMenu.buttonSoundSource.PlayOneShot(pauseMenu.buttonClip);
        }

        ChangeControllerInputsImage ccii = GetComponent<ChangeControllerInputsImage>();
        if (ccii) 
        {
            ccii.Change();
        }


        if (childText) childText.color = b_Settings.hoverColor;
        if (childImage) childImage.color = b_Settings.hoverColor;

        if (b_Settings.hasAnim)
        {
            if(b_Settings.doesHoverImageEffect)
            ButtonSelectImageCreator();

            StartSmoothMove(originalPosition + b_Settings.buttonOffsetAnimation);
        }

    }

    public void SetSelectManual() 
    {
        SetStartingSettings();
        if (b_Settings.buttonType == ButtonType.MenuButton)
        {
            Vector2 pos = rt.anchoredPosition;
            pos.x -= rt.rect.width / 2 + 25;
            Slider isASlider = GetComponent<Slider>();

            if (isASlider)
            {
                pos.x -= offset;
            }
            mainMenuController.ChangeMainMenuSelectorPosition(pos);
        }
        // Si es un toggle 
        if (mainMenuController)
        {
            M_ToggleSwitch toggle = GetComponent<M_ToggleSwitch>();
            if (toggle) mainMenuController.SetCurrentToggle(toggle);
            else mainMenuController.SetCurrentToggle(null
                );

            if (mainMenuController.audioSource != null && mainMenuController.selectSound != null)
            {
                mainMenuController.audioSource.PlayOneShot(mainMenuController.selectSound);
            }
        }
        else if (pauseMenu)
        {
            pauseMenu.buttonSoundSource.PlayOneShot(pauseMenu.buttonClip);
        }



        if (childText) childText.color = b_Settings.hoverColor;
        if (childImage) childImage.color = b_Settings.hoverColor;

        if (b_Settings.hasAnim)
        {
            if (b_Settings.doesHoverImageEffect)
                ButtonSelectImageCreator();

            StartSmoothMove(originalPosition + b_Settings.buttonOffsetAnimation);
        }
    }

    public void OnDeselect(BaseEventData eventData)
    {
        SetStartingSettings();
        if (mainMenuController)
        {
            mainMenuController.SetCurrentToggle(null);
        }


        if (childText) childText.color = b_Settings.noHoverColor;
        if (childImage) childImage.color = b_Settings.noHoverColor;

        if (b_Settings.hasAnim)
        {
            StartSmoothMove(originalPosition);
        }

        if (hoverObject)
            Destroy(hoverObject);
    }

    /// <summary>
    /// Establece la configuracion inicial
    /// </summary>
    private void SetStartingSettings() 
    {
        if (_initialized) return;
        _initialized = true;

        mainMenuController = GameObject.FindAnyObjectByType<MainMenuController>();
        pauseMenu = GameObject.FindAnyObjectByType<PauseMenu>();

        rt = GetComponent<RectTransform>();


        childText = GetComponentInChildren<TextMeshProUGUI>();
        if (childText) childText.color = b_Settings.noHoverColor;
        childImage = transform.GetChild(0).GetComponent<Image>();
        
        if (childImage) childImage.color = b_Settings.noHoverColor;
        originalPosition = rt.anchoredPosition;

        if(!_audioSource) _audioSource = FindAnyObjectByType<AudioSource>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        eventData.selectedObject = this.gameObject;

        /*(if (!this.GetComponent<Button>().interactable) return;

        if (childText) childText.color = b_Settings.hoverColor;
        if (childImage) childImage.color = b_Settings.hoverColor;

        if (b_Settings.hasAnim)
        {
            ButtonSelectImageCreator();
            StartSmoothMove(originalPosition + b_Settings.buttonOffsetAnimation);
        }

        if (b_Settings.buttonType == ButtonType.MenuButton) 
        {
            Vector2 pos = rt.anchoredPosition;
            pos.x -= rt.rect.width / 2 + 25;
            mainMenuController.ChangeMainMenuSelectorPosition(pos);
        }

        if(_audioSource)
        _audioSource.PlayOneShot(mainMenuController.selectSound);*/
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        /*if (!this.GetComponent<Button>().interactable) return;

        if (childText) childText.color = b_Settings.noHoverColor;
        if (childImage) childImage.color = b_Settings.noHoverColor;

        if (b_Settings.hasAnim)
        {
            StartSmoothMove(originalPosition);
        }

        if (hoverObject)
        Destroy(hoverObject);*/

    }

    private void OnDisable()
    {
        if (b_Settings.hasAnim)
        {
            if(rt)
            rt.anchoredPosition = originalPosition;
        }
        if (hoverObject)
            Destroy(hoverObject);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        //Sliders y toggles tambien usan este script pero no tienen Button
        Button button = GetComponent<Button>();
        if (button && !button.interactable) return;

        if (childText) childText.color = b_Settings.noHoverColor;
        if (childImage) childImage.color = b_Settings.noHoverColor;

        if (hoverObject)
        Destroy(hoverObject);

    }


    /// <summary>
    /// Realiza la animacion del boton
    /// </summary>
    /// <param name="targetPosition"></param>
    private void StartSmoothMove(Vector3 targetPosition)
    {
        try
        {
            if (currentCoroutine != null)
                StopCoroutine(currentCoroutine);

            currentCoroutine = StartCoroutine(MoveToPosition(targetPosition));
        }
        catch (Exception ex) { }
    }

    /// <summary>
    /// Button select image instantiator
    /// </summary>
    private void ButtonSelectImageCreator() 
    {
        hoverObject = new GameObject("ImagenUI");
        Image imageComponent = hoverObject.AddComponent<Image>();
        imageComponent.sprite = b_Settings.hoverImage;
        imageComponent.transform.SetParent(this.transform, false);

        // Ajustar posición y tamaño dentro del botón
        RectTransform rectTransform = imageComponent.GetComponent<RectTransform>();
        rectTransform.anchoredPosition = Vector2.zero; // Centrado
        rectTransform.sizeDelta = new Vector2(GetComponent<RectTransform>().sizeDelta.x + b_Settings.hoverImageOffset.x,
                                              GetComponent<RectTransform>().sizeDelta.y + b_Settings.hoverImageOffset.y);
        imageComponent.color = b_Settings.hoverSpriteColor;
    }

    private IEnumerator MoveToPosition(Vector3 target)
    {
        Vector3 start = rt.anchoredPosition;
        float elapsed = 0f;

        while (elapsed < b_Settings.animationDuration)
        {
            rt.anchoredPosition = Vector3.Lerp(start, target, elapsed / b_Settings.animationDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        rt.anchoredPosition = target;
    }

}
