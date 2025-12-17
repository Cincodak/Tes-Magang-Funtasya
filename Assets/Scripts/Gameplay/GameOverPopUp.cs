using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameOverPopUp : MonoBehaviour
{
    public GameObject _gameOverPopUp;
    public GameObject _losePopUp;
    public GameObject _newBestScorePopUp;
    public TextMeshProUGUI _scoreText;
    public Scores _score;

    void Start()
    {
        _gameOverPopUp.SetActive(false);
    }

    void OnEnable()
    {
        GameEvents.GameOver += OnGameOver;
    }

    void OnDisable()
    {
        GameEvents.GameOver -= OnGameOver;
    }

    private void OnGameOver(bool newBestScore)
    {
        _gameOverPopUp.SetActive(true);
        _losePopUp.SetActive(false);
        _newBestScorePopUp.SetActive(true);
        _scoreText.text = _score.currentScore.ToString();
    }
}