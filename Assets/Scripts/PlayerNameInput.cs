using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerNameInput : MonoBehaviour
{
    public TMP_InputField nameInputField;

    public void OnContinueButtonPressed()
    {
        string playerName = nameInputField.text.Trim();

        if (!string.IsNullOrEmpty(playerName))
        {
            // Save the name for the next scene
            PlayerPrefs.SetString("PlayerName", playerName);
            PlayerPrefs.Save();

            // Load your main game scene
            SceneManager.LoadScene("Minigame");
        }
        else
        {
            Debug.LogWarning("Please enter a valid name.");
        }
    }
}
