using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText; 
    [SerializeField] private GameManager gm;

    private void Start()
    {
        if (!gm) gm = FindObjectOfType<GameManager>();
        UpdateUI();                                 
        if (gm != null) gm.OnScoreChanged += UpdateUI; 
    }

    private void OnDestroy()
    {
        if (gm != null) gm.OnScoreChanged -= UpdateUI;
    }

    private void UpdateUI()
    {
        if (!scoreText || gm == null) return;
        scoreText.text = $"Goals: {gm.Goals}\nConceded: {gm.Fails}";
    }
}
