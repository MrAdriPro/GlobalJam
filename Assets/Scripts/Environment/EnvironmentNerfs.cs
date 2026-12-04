using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class EnvironmentNerfs : MonoBehaviour
{
    //Que salgan distintos tipos de adversidades: gravedad mas alta, viento al movimiento, controles invertidos

    private GameObject player1;
    private GameObject player2;
    public float timeToCheckNerf;
    public float timeNerf;

    private float startGravityMultiplier;
    private PlayerDialogueMessages playerDialogueMessages;

    [SerializeField] private float fadeInDuration = 0.4f;
    [SerializeField] private float fadeOutDuration = 0.4f;
    [SerializeField] private float stayDuration = 5f;
    [SerializeField] private float letterSpeed = 0.01f;

    [Header("Mensaje en pantalla")]
    [SerializeField] private float messageHeight = 120f;

    //Nerfeos activos ahora mismo, para aplicarselos tambien al jugador que reaparece
    private bool _gravityActive;
    private bool _invertActive;

    //Un texto por mitad de pantalla (jugador 1 izquierda, jugador 2 derecha)
    private TextMeshProUGUI[] _messageTexts;
    private CanvasGroup[] _messageGroups;




    private void Start()
    {
        StartCoroutine(RandomNerfs());
    }

    IEnumerator RandomNerfs()
    {
        yield return new WaitForSeconds(5);

        playerDialogueMessages = GameObject.FindAnyObjectByType<PlayerDialogueMessages>();


        while (true)
        {
            yield return new WaitForSeconds(timeToCheckNerf);
            int random = Random.Range(0, 2);

            player1 = GameObject.FindGameObjectWithTag("Player1");
            player2 = GameObject.FindGameObjectWithTag("Player2");

            //Si el jugador 2 aun no ha elegido mando no hay nerfeo
            if (player1 == null || player2 == null) continue;

            startGravityMultiplier = player1.GetComponent<PlayerMovement>().gravityMultiplier;

            if (random == 0)
                StartCoroutine(GravityNerf());
            if (random == 1)
                StartCoroutine(InvertedControllers());

        }

    }

    private void ShowMessage(string message)
    {
        //Si alguien monta el PlayerDialogueMessages en la escena se usa ese
        if (playerDialogueMessages)
        {
            playerDialogueMessages.FadeInOutInvoke(message, fadeInDuration, fadeOutDuration, stayDuration, letterSpeed, new List<ColorWords>());
            return;
        }

        if (_messageTexts == null) CreateMessageTexts();
        if (_messageTexts == null) return;

        for (int i = 0; i < _messageTexts.Length; i++)
        {
            _messageTexts[i].text = message;

            CanvasGroup group = _messageGroups[i];
            group.DOKill();
            group.alpha = 0f;

            Sequence sequence = DOTween.Sequence();
            sequence.Append(group.DOFade(1f, fadeInDuration));
            sequence.AppendInterval(stayDuration);
            sequence.Append(group.DOFade(0f, fadeOutDuration));
            sequence.SetTarget(group);
        }
    }

    //Crea los textos dentro del canvas del marcador, con la misma fuente que "JUGADOR 1"
    private void CreateMessageTexts()
    {
        LeaderboardManager leaderboard = FindAnyObjectByType<LeaderboardManager>();
        if (leaderboard == null || leaderboard.player1Text == null) return;

        TextMeshProUGUI reference = leaderboard.player1Text;
        Transform parent = reference.canvas.transform;

        _messageTexts = new TextMeshProUGUI[2];
        _messageGroups = new CanvasGroup[2];

        for (int i = 0; i < 2; i++)
        {
            GameObject messageObject = new GameObject("NerfMessage" + (i + 1), typeof(RectTransform));
            messageObject.transform.SetParent(parent, false);

            float x = 0.25f;
            if (i == 1) x = 0.75f;

            RectTransform rt = messageObject.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(x, 1f);
            rt.anchorMax = new Vector2(x, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -messageHeight);
            rt.sizeDelta = new Vector2(900f, 100f);

            CanvasGroup group = messageObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.interactable = false;

            TextMeshProUGUI text = messageObject.AddComponent<TextMeshProUGUI>();
            text.font = reference.font;
            text.fontSize = reference.fontSize;
            text.color = Color.yellow;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;

            _messageTexts[i] = text;
            _messageGroups[i] = group;
        }
    }

    IEnumerator GravityNerf()
    {
        ShowMessage("Se ha iniciado gravedad alterada.");

        _gravityActive = true;
        SetGravity(startGravityMultiplier + 1f);

        yield return new WaitForSeconds(timeNerf);

        _gravityActive = false;
        //Se vuelven a buscar porque si alguien ha reaparecido es otro objeto
        SetGravity(startGravityMultiplier);
    }

    private void SetGravity(float value)
    {
        GameObject p1 = GameObject.FindGameObjectWithTag("Player1");
        GameObject p2 = GameObject.FindGameObjectWithTag("Player2");
        if (p1) p1.GetComponent<PlayerMovement>().gravityMultiplier = value;
        if (p2) p2.GetComponent<PlayerMovement>().gravityMultiplier = value;
    }

    private void SetInverted(bool value)
    {
        GameObject p1 = GameObject.FindGameObjectWithTag("Player1");
        GameObject p2 = GameObject.FindGameObjectWithTag("Player2");
        if (p1) p1.GetComponent<PlayerInput>().invertAllControllers = value;
        if (p2) p2.GetComponent<PlayerInput>().invertAllControllers = value;
    }

    //La llama PlayerSpawner al reaparecer, si no el jugador nuevo perdia el nerfeo
    public void ApplyActiveNerfs(GameObject player)
    {
        if (player == null) return;

        if (_gravityActive) player.GetComponent<PlayerMovement>().gravityMultiplier = startGravityMultiplier + 1f;
        if (_invertActive) player.GetComponent<PlayerInput>().invertAllControllers = true;
    }

    IEnumerator InvertedControllers()
    {
        ShowMessage("Se ha iniciado controles alterados.");


        _invertActive = true;
        SetInverted(true);

        yield return new WaitForSeconds(timeNerf);

        _invertActive = false;
        SetInverted(false);

    }

}
