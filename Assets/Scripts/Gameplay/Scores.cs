using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[System.Serializable]
public class BestScoreData
{
    public int score = 0;
}

public class Scores : MonoBehaviour
{
    public SquareTextureData squareTextureData;
    private bool newBestScore = false;
    private BestScoreData bestScore = new BestScoreData();

    public TextMeshProUGUI _scoreText;
    private int currentScore;

    private string bestScoreKey = "bsdat";

    void Awake()
    {
        if (BinaryDataStream.Exist(bestScoreKey))
        {
            StartCoroutine(ReadDataFile());
        }
    }

    IEnumerator ReadDataFile()
    {
        bestScore = BinaryDataStream.Read<BestScoreData>(bestScoreKey);
        yield return new WaitForEndOfFrame();
        GameEvents.UpdateBestScoreBar(currentScore, bestScore.score);
    }

    void OnEnable()
    {
        GameEvents.AddScore += AddScore;
        GameEvents.GameOver += SaveBestScore;
    }

    void OnDisable()
    {
        GameEvents.AddScore -= AddScore;
        GameEvents.GameOver -= SaveBestScore;
    }

    void Start()
    {
        currentScore = 0;
        newBestScore = false;
        squareTextureData.SetStartColor();
        UpdateScoreText();
    }

    void AddScore(int score)
    {
        currentScore += score;

        if (currentScore > bestScore.score)
        {
            newBestScore = true;
            bestScore.score = currentScore;
            SaveBestScore(true);
        }

        UpdateSquareColor();
        GameEvents.UpdateBestScoreBar(currentScore, bestScore.score);
        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        _scoreText.text = currentScore.ToString();
    }

    void UpdateSquareColor()
    {
        if (GameEvents.UpdateSquareColor != null && currentScore >= squareTextureData.tresholdVal)
        {
            squareTextureData.UpdateColors(currentScore);
            GameEvents.UpdateSquareColor(squareTextureData.currentColor);
        }
    }

    void SaveBestScore(bool newBestScore)
    {
        BinaryDataStream.Save<BestScoreData>(bestScore, bestScoreKey);
    }
}