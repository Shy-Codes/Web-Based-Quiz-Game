using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Networking;
using TMPro;

[System.Serializable]
public class QuizRow
{
    public int id;
    public string title;
    public QuizData data;
}

[System.Serializable]
public class QuizData
{
    public int timeLimitInSeconds;
    public int pointsAddedForCorrectAnswer;
    public QuestionData[] questions;
}

[System.Serializable]
public class QuizWrapper
{
    public QuizRow[] rows;
}

public class MenuScreenController : MonoBehaviour
{
    [Header("UI References")]
    public Transform quizButtonParent;   // A Vertical Layout Group in your menu canvas
    public GameObject quizButtonPrefab;  // A prefab for quiz buttons

    [Header("Supabase Settings")]
    private string supabaseUrl = "https://jxiodniitckycmqbfwmt.supabase.co/rest/v1/quizzes";
    private string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Imp4aW9kbmlpdGNreWNtcWJmd210Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NTQyNjEyNDksImV4cCI6MjA2OTgzNzI0OX0.gZ7R0-gqvIaodkNuWcTRqpv7bLY9QXuErTq6pN5U2QM";

    void Start()
    {
        StartCoroutine(LoadQuizzesFromSupabase());
    }

    IEnumerator LoadQuizzesFromSupabase()
    {
        string url = supabaseUrl + "?select=id,title,data";
        UnityWebRequest req = UnityWebRequest.Get(url);
        req.SetRequestHeader("apikey", apiKey);
        req.SetRequestHeader("Authorization", "Bearer " + apiKey);

        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Supabase error: " + req.error);
        }
        else
        {
            string json = req.downloadHandler.text;
            Debug.Log("Quizzes: " + json);

            // Wrap the JSON array so Unity JsonUtility can parse it
            string wrapped = "{\"rows\":" + json + "}";
            QuizWrapper wrapper = JsonUtility.FromJson<QuizWrapper>(wrapped);

            foreach (QuizRow quiz in wrapper.rows)
            {
                GameObject btn = Instantiate(quizButtonPrefab, quizButtonParent);
                btn.GetComponentInChildren<TMP_Text>().text = quiz.title;

                btn.GetComponent<Button>().onClick.AddListener(() =>
                {
                    // Store quiz data for the next scene
                    PlayerPrefs.SetInt("SelectedQuizId", quiz.id);
                    PlayerPrefs.SetString("SelectedQuizData", JsonUtility.ToJson(quiz.data));

                    SceneManager.LoadScene("Game");
                });
            }
        }
    }
}
