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
    public Transform quizButtonParent;   
    public GameObject quizButtonPrefab;  
    [Header("Supabase Settings")]
    private string supabaseUrl = "URL";
    private string apiKey = "API";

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

            string wrapped = "{\"rows\":" + json + "}";
            QuizWrapper wrapper = JsonUtility.FromJson<QuizWrapper>(wrapped);

            foreach (QuizRow quiz in wrapper.rows)
            {
                GameObject btn = Instantiate(quizButtonPrefab, quizButtonParent);
                btn.GetComponentInChildren<TMP_Text>().text = quiz.title;

                btn.GetComponent<Button>().onClick.AddListener(() =>
                {
            
                    PlayerPrefs.SetInt("SelectedQuizId", quiz.id);
                    PlayerPrefs.SetString("SelectedQuizData", JsonUtility.ToJson(quiz.data));

                    SceneManager.LoadScene("Game");
                });
            }
        }
    }
}
