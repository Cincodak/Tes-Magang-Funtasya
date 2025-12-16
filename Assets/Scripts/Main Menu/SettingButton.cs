using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingButton : MonoBehaviour
{
    bool _isOpen;
    [SerializeField] private GameObject _canvasSetting;

    public void CanvasSetting()
    {
        if (!_isOpen)
        {
            _canvasSetting.SetActive(true);
            _isOpen = true;
        }
        else
        {
            _canvasSetting.SetActive(false);
            _isOpen = false;
        }
    }
}
