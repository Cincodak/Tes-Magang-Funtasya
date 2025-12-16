using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BestScoreBar : MonoBehaviour
{
    public TextMeshProUGUI _bestScoreText;

    void OnEnable()
    {
        GameEvents.UpdateBestScoreBar += UpdateBestScoreBar;
    }

    void OnDisable()
    {
        GameEvents.UpdateBestScoreBar -= UpdateBestScoreBar;
    }

    private void UpdateBestScoreBar(int currentScore, int bestScore)
    {
        _bestScoreText.text = bestScore.ToString();
    }
}
