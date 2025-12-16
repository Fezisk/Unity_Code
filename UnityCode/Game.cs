using UnityEngine;
using UnityEngine.UI;

public class Game : MonoBehaviour
{
    public float speed = 5f;
    public float jump = 7f;
    public GameObject obstaclePrefab;
    public Text scoreText;
    public Text messageText;

    Rigidbody2D rb;
    bool onGround = false;
    float spawnTimer = 0f;
    int score = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        messageText.text = "Игра запущена! Используй пробел для прыжка.";
        scoreText.text = "Очки: 0";
    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Space) && onGround)
        {
            rb.velocity = new Vector2(rb.velocity.x, jump);
            onGround = false;
            messageText.text = "Игрок прыгнул!";
        }

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= 2f)
        {
            Vector3 pos = new Vector3(transform.position.x + 10f, -1.5f, 0f);
            Instantiate(obstaclePrefab, pos, Quaternion.identity);
            messageText.text = "Появилось препятствие!";

            spawnTimer = 0f;
            score++;
            scoreText.text = "Очки: " + score;
        }
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Ground"))
        {
            onGround = true;
            messageText.text = "Игрок коснулся земли.";
        }

        if (col.gameObject.CompareTag("Obstacle"))
        {
            messageText.text = "Игра окончена! Столкновение с препятствием.";
            Time.timeScale = 0f;
        }
    }
}


