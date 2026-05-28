using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public TextMeshProUGUI resultText;

    public float[] lanes = { -2f, 0f, 2f };
    private int currentLane = 1;
    public float moveSpeed = 10f;

    private Rigidbody rb;
    private bool gameOver = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        resultText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!gameOver)
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow))
                currentLane = Mathf.Max(0, currentLane - 1);

            if (Input.GetKeyDown(KeyCode.RightArrow))
                currentLane = Mathf.Min(lanes.Length - 1, currentLane + 1);
        }

        if (gameOver && Input.GetKeyDown(KeyCode.R))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    void FixedUpdate()
    {
        if (gameOver) return;

        Vector3 targetPos = new Vector3(lanes[currentLane], rb.position.y, rb.position.z);
        rb.MovePosition(Vector3.Lerp(rb.position, targetPos, moveSpeed * Time.fixedDeltaTime));
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            GameOver("Game Over\nPress R to Restart");
        }
        else if (collision.gameObject.CompareTag("Finish"))
        {
            GameOver("Je hebt gewonnen!\nPress R to Restart");
        }
    }

    void GameOver(string message)
    {
        gameOver = true;
        resultText.text = message;
        resultText.gameObject.SetActive(true);
        Time.timeScale = 0f;
    }
}