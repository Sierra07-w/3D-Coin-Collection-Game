using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // Для перезагрузки сцены (Hazard)

public class PlayerController : MonoBehaviour
{
    [Header("Настройки движения")]
    public float speed = 5.0f;
    public float rotationSpeed = 100.0f;
    public float jumpForce = 5.0f;

    [Header("UI и Звук")]
    public Text scoreText; // Добавь эту строчку, чтобы связать текст из Canvas
    private AudioSource audioData; // Переменная для звука

    private Rigidbody rb;
    private Animator anim;
    private int score = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
        audioData = GetComponent<AudioSource>(); // Инициализируем звук

        // Настраиваем физику программно для надежности
        if (rb != null)
        {
            rb.freezeRotation = true;
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        }

        UpdateScoreUI();
    }

    void Update()
    {
        // 1. Прыжок (в Update, чтобы не пропускать нажатия)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
        }
    }

    void FixedUpdate()
    {
        // 2. Получаем ввод (с минусом, если модель смотрит назад)
        float translationInput = -Input.GetAxis("Vertical");
        float rotationInput = Input.GetAxis("Horizontal");

        // 3. Физическое движение вперед/назад
        Vector3 movement = transform.forward * translationInput * speed;
        movement.y = rb.linearVelocity.y; // Сохраняем скорость падения (гравитацию)
        rb.linearVelocity = movement;

        // 4. Физический поворот
        if (Mathf.Abs(rotationInput) > 0.1f)
        {
            float turn = rotationInput * rotationSpeed * Time.fixedDeltaTime;
            Quaternion deltaRotation = Quaternion.Euler(0, turn, 0);
            rb.MoveRotation(rb.rotation * deltaRotation);
        }

        // 5. Управление анимацией
        bool moving = Mathf.Abs(translationInput) > 0.1f || Mathf.Abs(rotationInput) > 0.1f;
        if (anim != null)
        {
            anim.SetBool("isMoving", moving);
        }
    }

    // 6. Сбор монеток и столкновение с ловушками
    void OnTriggerEnter(Collider other)
    {
        // Логика для монет
        if (other.CompareTag("Coin"))
        {
            score++;

            if (audioData != null)
            {
                audioData.Play();
            }

            UpdateScoreUI();
            Destroy(other.gameObject);
        }

        // Логика для ловушек (Hazard)
        if (other.CompareTag("Hazard"))
        {
            // Перезагрузка текущей сцены
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            // Сначала обновляем цифры
            scoreText.text = "Coin: " + score;

            // А теперь проверяем, не пора ли поздравить игрока
            if (score >= 8)
            {
                scoreText.text = "Level completed!";
                scoreText.color = Color.green; // Можно даже сделать текст зеленым для красоты
            }
        }
    }
}