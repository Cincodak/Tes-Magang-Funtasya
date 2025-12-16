using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GridSquare : MonoBehaviour
{
    [SerializeField] private Image _hooverImage;
    [SerializeField] private Image _activeImage;
    [SerializeField] private Image _normalImage;
    [SerializeField] private List<Sprite> _normalImages;

    private Config.SquareColor currentSquareColor = Config.SquareColor.NotSet;

    public Config.SquareColor GetCurrentColour()
    {
        return currentSquareColor;
    }

    public bool _selected {get; set;}
    public int _squareIndex {get; set;}
    public bool _squareOccupied {get; set;}

    void Start()
    {
        _selected = false;
        _squareOccupied = false;
    }

    public bool CanWeUseThisSquare()
    {
        return _hooverImage.gameObject.activeSelf;
    }

    public void PlaceOnBoard(Config.SquareColor color)
    {
        currentSquareColor = color;
        ActiveSquare();
    }

    public void ActiveSquare()
    {
        _hooverImage.gameObject.SetActive(false);
        _activeImage.gameObject.SetActive(true);
        _selected = true;
        _squareOccupied = true;
    }

    public void Deactivate()
    {
        currentSquareColor = Config.SquareColor.NotSet;
        _activeImage.gameObject.SetActive(false);
    }

    public void ClearOccupied()
    {
        currentSquareColor = Config.SquareColor.NotSet;
        _selected = false;
        _squareOccupied = false;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (_squareOccupied == false)
        {
            _selected = true;
            _hooverImage.gameObject.SetActive(true);
        }
        else if (collision.GetComponent<ShapeSquare>() != null)
        {
            collision.GetComponent<ShapeSquare>().SetOccupied();
        }
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        _selected = true;

        if (!_squareOccupied)
            _hooverImage.gameObject.SetActive(true);
        else if (collision.GetComponent<ShapeSquare>() != null)
        {
            collision.GetComponent<ShapeSquare>().SetOccupied();
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (!_squareOccupied)
        {
            _selected = false;
            _hooverImage.gameObject.SetActive(false);
        }
        else if (collision.GetComponent<ShapeSquare>() != null)
        {
            collision.GetComponent<ShapeSquare>().UnSetOccupied();
        }
    }

    public void SetImage(bool setFirstImage)
    {
        _normalImage.GetComponent<Image>().sprite = setFirstImage ? _normalImages[1] : _normalImages[0];
    }
}
