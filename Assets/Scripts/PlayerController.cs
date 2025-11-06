using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.Networking;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    private float movementX;
    private float movementY;
    public float speed = 0;
    private int count;

    [Header("UI References")]
    public TextMeshProUGUI countText;      // Reference to the UI text
    public GameObject winTextObject;       // Reference to the "You Win" text object

    [Header("Player Info UI")]
    public TextMeshProUGUI playerNameText; // 🧠 New: Text field to show player name

    [Header("Leaderboard Settings")]
    public string leaderboardURL = "https://your-leaderboard-api.com/api/scores"; // Replace with your endpoint URL

    private string playerName; // 🧠 Store loaded name here

    void Start()
    {
        count = 0;
        rb = GetComponent<Rigidbody>();

        // 🧠 Load the saved player name (fallback = "Anonymous")
        playerName = PlayerPrefs.GetString("PlayerName", "Anonymous");

        // 🧠 Display it on screen
        if (playerNameText != null)
        {
            playerNameText.text = "Player: " + playerName;
        }

        SetCountText();
        winTextObject.SetActive(false);
    }

    void OnMove(InputValue movementVal)
    {
        // Get player movement input (Vector2)
        Vector2 movementVector = movementVal.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void FixedUpdate()
    {
        // Apply physics movement
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if collided with a "PickUp" object
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count += 1;
            SetCountText();
        }
    }

    void SetCountText()
    {
        countText.text = "Count: " + count.ToString();

        // Check win condition
        if (count >= 12)
        {
            winTextObject.SetActive(true);
            StartCoroutine(SendScoreToLeaderboard(playerName, count));
        }
    }

    IEnumerator SendScoreToLeaderboard(string playerName, int score)
    {
        // Prepare JSON payload
        ScoreData data = new ScoreData(playerName, score);
        string jsonData = JsonUtility.ToJson(data);

        // Create a POST request
        UnityWebRequest request = new UnityWebRequest(leaderboardURL, "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonData);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        Debug.Log($"Sending score: {playerName} - {score}");

        // Send the request and wait for response
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("✅ Score successfully sent to leaderboard!");
        }
        else
        {
            Debug.LogError("❌ Error sending score: " + request.error);
        }
    }

    // Helper class for JSON conversion
    [System.Serializable]
    public class ScoreData
    {
        public string playerName;
        public int score;

        public ScoreData(string name, int s)
        {
            playerName = name;
            score = s;
        }
    }
}
