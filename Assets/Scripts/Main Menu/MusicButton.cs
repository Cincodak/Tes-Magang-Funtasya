using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MusicButton : MonoBehaviour
{
    private Image _buttonImage;
    [SerializeField] private Sprite _musicOn;
    [SerializeField] private Sprite _musicOff;
    private bool _isMute;

    void Start()
    {
        _buttonImage = GetComponent<Image>();
    }

    public void MusicCondition()
    {
        if (!_isMute)
        {
            _buttonImage.sprite = _musicOff;
            _isMute = true;
        }
        else
        {
            _buttonImage.sprite = _musicOn;
            _isMute = false;
        }
    }
}
