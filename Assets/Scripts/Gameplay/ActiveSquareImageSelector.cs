using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ActiveSquareImageSelector : MonoBehaviour
{
    public SquareTextureData squareTextureData;
    public bool updateImageOnReachedTreshold;

    void OnEnable()
    {
        UpdateSquareColorBaseOnCurrentPoints();

        if (updateImageOnReachedTreshold)
        GameEvents.UpdateSquareColor += UpdateSquareColor;
    }

    void OnDisable()
    {
        if (updateImageOnReachedTreshold)
        GameEvents.UpdateSquareColor -= UpdateSquareColor;
    }

    void UpdateSquareColorBaseOnCurrentPoints()
    {
        foreach (var squareTexture in squareTextureData.activeSquareTextures)
        {
            if (squareTextureData.currentColor == squareTexture.squareColor)
            {
                GetComponent<Image>().sprite = squareTexture.texture;
            }
        }
    }

    void UpdateSquareColor(Config.SquareColor color)
    {
        foreach (var squareTexture in squareTextureData.activeSquareTextures)
        {
            if (color == squareTexture.squareColor)
            {
                GetComponent<Image>().sprite = squareTexture.texture;
            }
        }
    }
}
