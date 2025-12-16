using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CongratulationWritings : MonoBehaviour
{
    public List<string> Writings;
    public TextMeshProUGUI writingText;
    void Start()
    {
        GameEvents.ShowCongratulationWritings += ShowCongratulationWritings;
    }

    void OnDisable()
    {
        GameEvents.ShowCongratulationWritings -= ShowCongratulationWritings;
    }

    void ShowCongratulationWritings()
    {
        var index = UnityEngine.Random.Range(0, Writings.Count);
        writingText.gameObject.SetActive(true);
        writingText.text = Writings[index];
    }
}
