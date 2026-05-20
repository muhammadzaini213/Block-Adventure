using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    // ============ VARIABLES ============

    [Header("References")]
    [Tooltip("The TextMeshPro component that displays the current score value.")]
    [SerializeField] private TextMeshProUGUI scoreText;

    [Tooltip("The TextMeshPro component that displays the last gained score as a feedback popup.")]
    [SerializeField] private TextMeshProUGUI gainedScoreText;

    [Header("Gained Score Settings")]
    [Tooltip("How long in seconds the gained score popup remains visible before fading out.")]
    [SerializeField] private float gainedScoreDisplayDuration = 1.2f;

    [Tooltip("How long in seconds the fade out animation takes to complete.")]
    [SerializeField] private float gainedScoreFadeDuration = 0.4f;

    [Tooltip("Format string for the main score label. Use {0} as the score placeholder.")]
    [SerializeField] private string scoreFormat = "SCORE\n{0}";

    private ScoreManager scoreManager;
    private Coroutine gainedScoreFadeCoroutine;

    // ============ UNITY EVENTS ============

    void Awake()
    {
        scoreManager = Object.FindFirstObjectByType<ScoreManager>();

        if (scoreManager == null)
        {
            Debug.LogError("ScoreUI: ScoreManager not found in scene!", this);
        }

        if (gainedScoreText != null)
        {
            gainedScoreText.gameObject.SetActive(false);
        }
    }

    void Start()
    {
        RefreshScoreDisplay();
    }

    // ============ PUBLIC API ============

    public void OnScoreGained(int gained)
    {
        RefreshScoreDisplay();
        ShowGainedScorePopup(gained);
    }

    // ============ LOGIC ============

    private void RefreshScoreDisplay()
    {
        if (scoreText == null || scoreManager == null) return;

        scoreText.text = string.Format(scoreFormat, scoreManager.CurrentScore);
    }

    private void ShowGainedScorePopup(int gained)
    {
        if (gainedScoreText == null) return;

        if (gainedScoreFadeCoroutine != null)
        {
            StopCoroutine(gainedScoreFadeCoroutine);
        }

        gainedScoreText.text      = $"+{gained}";
        gainedScoreText.color     = new Color(gainedScoreText.color.r, gainedScoreText.color.g, gainedScoreText.color.b, 1f);
        gainedScoreText.gameObject.SetActive(true);

        gainedScoreFadeCoroutine = StartCoroutine(FadeOutGainedScore());
    }

    private System.Collections.IEnumerator FadeOutGainedScore()
    {
        yield return new WaitForSeconds(gainedScoreDisplayDuration);

        float elapsed = 0f;
        Color originalColor = gainedScoreText.color;

        while (elapsed < gainedScoreFadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / gainedScoreFadeDuration);
            gainedScoreText.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            yield return null;
        }

        gainedScoreText.gameObject.SetActive(false);
    }
}