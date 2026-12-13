using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class QuizUI : MonoBehaviour
{
    public Image questionImage;
    public TMP_Text statementText;
    public TMP_Text promptText;
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public GameObject feedbackPanel;
    public TMP_Text feedbackText;

    [Header("Single Screen Layout")]
    [Tooltip("Hide the question image, statement and prompt while feedback is showing, so the feedback takes their place.")]
    public bool hideQuestionDuringFeedback = true;

    [Header("Pop Animation")]
    public float popDuration = 0.3f;
    [Range(0.1f, 1f)] public float popStartScale = 0.5f;

    Coroutine popRoutine;

    void SetQuestionVisible(bool visible)
    {
        if (!hideQuestionDuringFeedback) return;
        if (questionImage != null) questionImage.gameObject.SetActive(visible);
        if (statementText != null) statementText.gameObject.SetActive(visible);
        if (promptText != null) promptText.gameObject.SetActive(visible);
    }

    void ShowFeedback(string message)
    {
        feedbackText.text = message;
        SetQuestionVisible(false);
        feedbackPanel.SetActive(true);

        if (popRoutine != null) StopCoroutine(popRoutine);
        popRoutine = StartCoroutine(Pop(feedbackPanel.transform));
    }

    void HideFeedback()
    {
        if (popRoutine != null) { StopCoroutine(popRoutine); popRoutine = null; }
        feedbackPanel.transform.localScale = Vector3.one;
        feedbackPanel.SetActive(false);
        SetQuestionVisible(true);
    }

    // Scales up from small with a little overshoot, so the feedback "pops" onto the screen.
    IEnumerator Pop(Transform target)
    {
        float t = 0f;
        while (t < popDuration)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / popDuration);
            // Ease-out-back: goes slightly past 1, then settles
            const float c1 = 1.70158f, c3 = c1 + 1f;
            float eased = 1f + c3 * Mathf.Pow(p - 1f, 3) + c1 * Mathf.Pow(p - 1f, 2);
            target.localScale = Vector3.one * Mathf.LerpUnclamped(popStartScale, 1f, eased);
            yield return null;
        }
        target.localScale = Vector3.one;
        popRoutine = null;
    }

    public void ShowQuestion(QuestionData q)
    {
        HideFeedback();
        questionImage.sprite = q.image;
        statementText.text = q.statement;
        //promptText.text = "True or False? Who made this?";
    }

    public void ShowReveal(QuestionData q, bool factRight, bool authorRight, int points, int totalScore)
    {
        string fact = factRight ? "Fact: correct!" : "Fact: not quite.";
        string author = authorRight ? "Human or AI: correct!" : "Human or AI: not quite.";
        ShowFeedback($"{fact}\n{author}\n+{points} points\n\n{q.explanation}");
        scoreText.text = "Score: " + totalScore;
    }

    public void ShowResults(int finalScore)
    {
        ShowFeedback("Game over!\nFinal score: " + finalScore);
    }

    public void SetScore(int s) { scoreText.text = "Score: " + s; }

    public void SetTimer(float t)
    {
        int s = Mathf.CeilToInt(Mathf.Max(0f, t));
        timerText.text = (s / 60) + ":" + (s % 60).ToString("00");
    }
}
