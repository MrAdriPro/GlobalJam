using DG.Tweening;
using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class HealthManager : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    PlayerInput playerInput;

    public CanvasGroup playerDamageIndicator;

    public Renderer playerRenderer;
    public GameObject bloodVfx;
    public GameObject deadBloodVfx;

    public AudioSource deadAudio;
    public AudioSource bloodHitAudio;
    public AudioClip[] bloodHitClips;
    public int playerIndex;
    public CanvasGroup playerDeadCanvas;

    [SerializeField] private bool didDamage = false;
    [SerializeField] private float timer;
    [SerializeField] private float time = 5f;

    public bool isDead { get; private set; }

    [Header("masks")]
    public SpriteRenderer[] masks;

    private LeaderboardManager _leaderboard;
    private PlayerSpawner _spawner;

    private void Awake()
    {
        currentHealth = maxHealth;
        _leaderboard = FindAnyObjectByType<LeaderboardManager>();
        _spawner = FindAnyObjectByType<PlayerSpawner>();
        playerInput = GetComponent<PlayerInput>();
        playerDeadCanvas.alpha = 0f;
        timer = time;
        didDamage = false;
    }

    private void Update()
    {
        if (isDead) 
        {
            if (playerInput.JumpButtonDown && !_leaderboard.endGame)
            {
                playerDeadCanvas.alpha = 0f;
                _spawner.Spawn(playerIndex);
                Destroy(gameObject);
            }
            else if(_leaderboard.endGame)
            {
                playerDeadCanvas.alpha = 0f;

            }
        }

        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
        else if (timer <= 0)
        {
            didDamage = false;

        }
        UpdateMasks();
    }

    public void TakeDamage(int amount, bool _didDamage = false)
    {
        if (isDead) return;

        //Solo se marca si el golpe viene del otro jugador, asi si te empuja a la lava en los 5 seg siguientes la kill sigue contando
        if (_didDamage)
        {
            didDamage = true;
            timer = time;
        }

        currentHealth -= amount;
        GameObject particle = Instantiate(bloodVfx, transform.position, Quaternion.identity);
        bloodHitAudio.PlayOneShot(GetRandomBloodClip());
        Destroy(particle, 8);
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
            return;
        }

        StopAllCoroutines();
        StartCoroutine(DamageFlash());

    }



    public void Heal(int amount)
    {
        if (isDead) return;

        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
    }

    private AudioClip GetRandomBloodClip() 
    {
        return bloodHitClips[UnityEngine.Random.Range(0, bloodHitClips.Length)];
    }

    public void Die(bool active = true)
    {
        if (isDead) return;

        //Die(false) se usa al acabar la partida para congelar al ganador, eso no cuenta como muerte
        if (active)
        {
            if (didDamage)
            {
                if (playerIndex == 0) _leaderboard.player2Kills++;
                else _leaderboard.player1Kills++;
            }

            if (playerIndex == 0) _leaderboard.player1Deads++;
            else _leaderboard.player2Deads++;
        }

        


        deadAudio.Play();
        isDead = true;
        try
        {
            if (playerIndex == 0) GameObject.FindGameObjectWithTag("Player1Hand").SetActive(false);
            else GameObject.FindGameObjectWithTag("Player2Hand").SetActive(false);
        }
        catch (Exception ex) { }

        if (active)
        {
            playerDeadCanvas.alpha = 0.5f;
            if (playerInput.inputDevice == PlayerInput.InputDevice.KeyboardMouse)
            {
                playerDeadCanvas.GetComponentInChildren<TextMeshProUGUI>().text = "Presiona espacio en tu teclado para reaparecer.";
            }
            else
            {
                playerDeadCanvas.GetComponentInChildren<TextMeshProUGUI>().text = "Presiona 'A' en tu mando para reaparecer.";

            }
        }

        GameObject particle = Instantiate(deadBloodVfx, transform.position, Quaternion.identity);
        Destroy(particle, 8);
        playerRenderer.enabled = false;
        //cam.transform.DOMoveZ(-25, 2);
    }

    IEnumerator DamageFlash() 
    {
        playerDamageIndicator.DOFade(0.5f, 0.1f);

        yield return new WaitForSeconds(0.1f);

        playerDamageIndicator.DOFade(0, 0.1f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Lava")
        {
            TakeDamage(1000);
        }
    }
    private void UpdateMasks()
    {
        for (int i = 0; i < masks.Length; i++)
        {
            masks[i].enabled = i < currentHealth;
        }
    }

}
