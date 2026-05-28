using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;

    [Header("Movement")]
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 input;

    [Header("Mobile Controls")]
    public MobileJoystick joystick;

    [Header("Death Effect")]
    public GameObject deathEffectPrefab;

    [Header("Death Sound")]
    public AudioClip deathSound;

    private Vector3 lastCheckpointPosition;

    // Historial de posiciones
    private List<Vector3> positionHistory = new List<Vector3>();
    public float recordInterval = 0.1f; // cada cuánto tiempo guardar posición
    private float recordTimer;

    private bool isRewinding = false;

    [Header("Death Effect Volume")]
    public VolumeEffectController deathVolumeEffect;

    [Header("Rewind Settings")]
    public float rewindSpeedMultiplier = 3f; // velocidad relativa al moveSpeed

    void Start()
    {
        lastCheckpointPosition = transform.position;
        positionHistory.Add(lastCheckpointPosition); // 🔹 primer punto
    }

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (GameManager.Instance.isPaused || isRewinding)
            return;

#if UNITY_EDITOR || UNITY_STANDALONE
        if (joystick != null && joystick.gameObject.activeInHierarchy)
            input = joystick.GetInputDirection();
        else
        {
            input.x = Input.GetAxisRaw("Horizontal");
            input.y = Input.GetAxisRaw("Vertical");
            input = input.normalized;
        }
#else
        input = joystick.GetInputDirection();
#endif

        // 🔹 Guardar historial de posiciones evitando duplicados
        recordTimer += Time.deltaTime;
        if (recordTimer >= recordInterval)
        {
            Vector3 currentPos = transform.position;

            if (
                positionHistory.Count == 0
                || positionHistory[positionHistory.Count - 1] != currentPos
            )
                positionHistory.Add(currentPos);

            recordTimer = 0f;
        }
    }

    void FixedUpdate()
    {
        if (!isRewinding)
            rb.linearVelocity = input * moveSpeed;
        else
            rb.linearVelocity = Vector2.zero;
    }

    void Die()
    {
        if (deathSound != null)
            AudioManager.Instance.PlaySFX(deathSound);

        if (deathEffectPrefab != null)
        {
            GameObject effect = Instantiate(
                deathEffectPrefab,
                transform.position,
                Quaternion.identity
            );
            effect.SetActive(true);

            ParticleSystem[] particles = effect.GetComponentsInChildren<ParticleSystem>();
            foreach (var ps in particles)
                ps.Play();
        }

        GameManager.Instance.RegisterDeath();

        // Iniciar rebobinado
        StartCoroutine(RewindPath());
    }

    private IEnumerator RewindPath()
    {
        deathVolumeEffect.FadeIn();
        isRewinding = true;
        rb.isKinematic = true;
        GetComponent<Collider2D>().enabled = false;

        int index = positionHistory.Count - 1;

        // 🔹 Mientras queden posiciones en el historial
        while (index > 0)
        {
            // calculamos distancia a la posición anterior
            float dist = Vector3.Distance(transform.position, positionHistory[index]);

            // calculamos la velocidad del rewind
            float rewindSpeed = moveSpeed * rewindSpeedMultiplier;

            // movemos al jugador hacia la posición guardada
            transform.position = Vector3.MoveTowards(
                transform.position,
                positionHistory[index],
                rewindSpeed * Time.deltaTime
            );

            // si llegamos a la posición, pasamos al frame anterior
            if (transform.position == positionHistory[index])
                index--;

            yield return null;
        }

        // Reset al checkpoint
        transform.position = lastCheckpointPosition;

        // 🔹 limpiar historial y reiniciar desde checkpoint
        positionHistory.Clear();
        positionHistory.Add(lastCheckpointPosition);

        rb.isKinematic = false;
        GetComponent<Collider2D>().enabled = true;
        isRewinding = false;

        deathVolumeEffect.FadeOut();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("DeathZone"))
        {
            Debug.Log("El jugador chocó con: " + other.gameObject.name);
            Die();
        }

        if (other.CompareTag("LayerComplete"))
            GameManager.Instance.CompleteLayer();

        if (other.CompareTag("NextLevel"))
        {
            GameManager.Instance.CompleteLevel();
            Debug.Log("Nivel completado, avanzando al siguiente");
        }

        if (other.CompareTag("Checkpoint"))
        {
            lastCheckpointPosition = other.transform.position;

            // 🔹 resetear historial y empezar desde checkpoint
            positionHistory.Clear();
            positionHistory.Add(lastCheckpointPosition);

            Debug.Log("Checkpoint actualizado a: " + lastCheckpointPosition);
        }

        if (other.CompareTag("Teleport"))
        {
            Debug.Log("Jugador teletransportado");
        }
    }
}
