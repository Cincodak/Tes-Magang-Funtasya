using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [SerializeField] private ShapeStorage _shapeStorage;
    [SerializeField, Range (0, 100)] private int _coloumns = 0;
    [SerializeField, Range (0, 100)] private int _rows = 0;
    [SerializeField, Range (0, 10)] private float _squareGaps = 0.1f;
    [SerializeField] private GameObject _gridSquare;
    [SerializeField] private Vector2 _startPosition = new Vector2 (0,0);
    [SerializeField, Range (0, 10)] private float _squareScale = 0.5f;
    [SerializeField, Range (0, 10)] private float _everySquareOffset = 0.0f;

    private Vector2 _offset = new Vector2(0, 0);
    private List<GameObject> _gridSquares = new List<GameObject>();

    void OnEnable()
    {
        GameEvents.CheckIfShapeCanBePlaced += CheckIfShapeCanBePlaced;
    }

    void OnDisable()
    {
        GameEvents.CheckIfShapeCanBePlaced -= CheckIfShapeCanBePlaced;
    }

    void Start()
    {
        CreateGrid();
    }

    private void CreateGrid()
    {
        SpawnGridSquare();
        SetGridSquaresPosition();
    }

    private void SpawnGridSquare()
    {
        int squareIndex = 0;

        for (int i = 0; i < _rows; ++i)
        {
            for (int j = 0; j < _coloumns; ++j)
            {
                _gridSquares.Add(Instantiate(_gridSquare));
                _gridSquares[_gridSquares.Count - 1].transform.SetParent(this.transform);
                _gridSquares[_gridSquares.Count - 1].transform.localScale = new Vector3(_squareScale, _squareScale, _squareScale);
                _gridSquares[_gridSquares.Count - 1].GetComponent<GridSquare>().SetImage(squareIndex % 2 == 0);
                squareIndex++;
            }
        }
    }

    private void SetGridSquaresPosition()
    {
        int coloumnNumber = 0;
        int rowNumber = 0;
        Vector2 squareGapNumber = new Vector2(0, 0);
        bool rowMoved = false;

        var squareRect = _gridSquares[0].GetComponent<RectTransform>();

        _offset.x = squareRect.rect.width * squareRect.transform.localScale.x + _everySquareOffset;
        _offset.y = squareRect.rect.height * squareRect.transform.localScale.y + _everySquareOffset;

        foreach (GameObject square in _gridSquares)
        {
            if (coloumnNumber + 1 > _coloumns)
            {
                squareGapNumber.x = 0;
                coloumnNumber = 0;
                rowNumber++;
                rowMoved = false;
            }

            var posXOffset = _offset.x * coloumnNumber + (squareGapNumber.x * _squareGaps);
            var posYOffset = _offset.y * rowNumber + (squareGapNumber.y * _squareGaps);

            if (coloumnNumber > 0 && coloumnNumber % 3 == 0)
            {
                squareGapNumber.x++;
                posXOffset += _squareGaps;
            }

            if (rowNumber > 0 && rowNumber % 3 == 0 && rowMoved == false)
            {
                rowMoved = true;
                squareGapNumber.y++;
                posYOffset += _squareGaps;
            }

            square.GetComponent<RectTransform>().anchoredPosition = new Vector2(_startPosition.x + posXOffset, _startPosition.y - posYOffset);
            square.GetComponent<RectTransform>().localPosition = new Vector3(_startPosition.x + posXOffset, _startPosition.y - posYOffset, 0.0f);

            coloumnNumber++;
        }
    }

    private void CheckIfShapeCanBePlaced()
    {
        foreach (var square in _gridSquares)
        {
            var _gridSquare = square.GetComponent<GridSquare>();

            if (_gridSquare.CanWeUseThisSquare() == true)
            {
                _gridSquare.ActiveSquare();
            }
        }

        _shapeStorage.GetCurrentSelectedShape().DeactivateShape();
    }
}