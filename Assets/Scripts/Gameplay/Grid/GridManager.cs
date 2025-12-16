using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grid : MonoBehaviour
{
    [SerializeField] private ShapeStorage _shapeStorage;
    [SerializeField, Range (0, 100)] private int _coloumns = 0;
    [SerializeField, Range (0, 100)] private int _rows = 0;
    [SerializeField, Range (0, 10)] private float _squareGaps = 0.1f;
    [SerializeField] private GameObject _gridSquare;
    [SerializeField] private Vector2 _startPosition = new Vector2 (0,0);
    [SerializeField, Range (0, 10)] private float _squareScale = 0.5f;
    [SerializeField, Range (0, 10)] private float _everySquareOffset = 0.0f;
    public SquareTextureData squareTextureData;

    private Vector2 _offset = new Vector2(0, 0);
    private List<GameObject> _gridSquares = new List<GameObject>();
    private LineIndicator _lineIndicator;
    private Config.SquareColor currentActiveSquareColor = Config.SquareColor.NotSet;

    void OnEnable()
    {
        GameEvents.CheckIfShapeCanBePlaced += CheckIfShapeCanBePlaced;
        GameEvents.UpdateSquareColor += OnUpdateSquareColor;
    }

    void OnDisable()
    {
        GameEvents.CheckIfShapeCanBePlaced -= CheckIfShapeCanBePlaced;
        GameEvents.UpdateSquareColor -= OnUpdateSquareColor;
    }

    void Start()
    {
        _lineIndicator = GetComponent<LineIndicator>();
        CreateGrid();

        currentActiveSquareColor = squareTextureData.activeSquareTextures[0].squareColor;
    }

    private void OnUpdateSquareColor(Config.SquareColor color)
    {
        currentActiveSquareColor = color;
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

                _gridSquares[_gridSquares.Count - 1].GetComponent<GridSquare>()._squareIndex = squareIndex;
                _gridSquares[_gridSquares.Count - 1].transform.SetParent(this.transform);
                _gridSquares[_gridSquares.Count - 1].transform.localScale = new Vector3(_squareScale, _squareScale, _squareScale);
                _gridSquares[_gridSquares.Count - 1].GetComponent<GridSquare>().SetImage(_lineIndicator.GetGridSquareIndex(squareIndex) % 2 == 0);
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
        var squareIndexes = new List<int>();

        foreach (var square in _gridSquares)
        {
            var _gridSquare = square.GetComponent<GridSquare>();

            if (_gridSquare._selected && !_gridSquare._squareOccupied)
            {
                squareIndexes.Add(_gridSquare._squareIndex);
                _gridSquare._selected = false;
                //_gridSquare.ActiveSquare();
            }
        }

        var currentSelectedShape = _shapeStorage.GetCurrentSelectedShape();
        if (currentSelectedShape == null) return;

        if (currentSelectedShape._totalSquareNumber == squareIndexes.Count)
        {
            foreach (var squareIndex in squareIndexes)
            {
                _gridSquares[squareIndex].GetComponent<GridSquare>().PlaceOnBoard(currentActiveSquareColor);
            }

            var shapeLeft = 0;

            foreach (var shape in _shapeStorage.shapes)
            {
                if (shape.IsOnStartPosition() && shape.IsAnyOfShapeSquareActive())
                {
                    shapeLeft++;
                }
            }

            if (shapeLeft == 0)
            {
                GameEvents.RequestNewShapes();
            }
            else
            {
                GameEvents.SetShapeInActive();
            }

            CheckIfCompletedLine();
        }
        else
        {
            GameEvents.MoveShapeToStartPosition();
        }
    }

    void CheckIfCompletedLine()
    {
        List<int[]> lines = new List<int[]>();

        // coloumn
        foreach (var coloumn in _lineIndicator.coloumnIndexes)
        {
            lines.Add(_lineIndicator.GetVerticalLine(coloumn));
        }

        // row
        for (var row = 0; row < 9; row++)
        {
            List<int> data = new List<int>(9);
            for (var index = 0; index < 9; index++)
            {
                data.Add(_lineIndicator.line_data[row, index]);
            }

            lines.Add(data.ToArray());
        }

        // square
        for (var square = 0; square < 9; square++)
        {
            List<int> data = new List<int>(9);
            for (var index = 0; index < 9; index++)
            {
                data.Add(_lineIndicator.square_data[square, index]);
            }

            lines.Add(data.ToArray());
        }

        var completedLines = CheckIfSquareAreCompleted(lines);

        if (completedLines >= 2)
        {
            GameEvents.ShowCongratulationWritings();
        }

        var totalScore = 10 * completedLines;
        GameEvents.AddScore(totalScore);

        CheckIfPlayerLost();
    }

    private int CheckIfSquareAreCompleted(List<int[]> data)
    {
        List<int[]> completedLines = new List<int[]>();

        var linesCompleted = 0;

        foreach (var line in data)
        {
            var lineCompleted = true;
            foreach (var squareIndex in line)
            {
                var comp = _gridSquares[squareIndex].GetComponent<GridSquare>();
                if (comp._squareOccupied == false)
                {
                    lineCompleted = false;
                }
            }

            if (lineCompleted)
            {
                completedLines.Add(line);
            }
        }

        foreach (var line in completedLines)
        {
            var completed = false;

            foreach (var squareIndex in line)
            {
                var comp = _gridSquares[squareIndex].GetComponent<GridSquare>();
                comp.Deactivate();
                completed = true;
            }

            foreach (var squareIndex in line)
            {
                var comp = _gridSquares[squareIndex].GetComponent<GridSquare>();
                comp.ClearOccupied();
            }

            if (completed)
            {
                linesCompleted++;
            }
        }

        return linesCompleted;
    }

    private void CheckIfPlayerLost()
    {
        var validShape = 0;

        for (var index = 0; index < _shapeStorage.shapes.Count; index++)
        {
            var isShapeActive = _shapeStorage.shapes[index].IsAnyOfShapeSquareActive();
            if (CheckIfShapeCanBePlacedOnGrid(_shapeStorage.shapes[index]) && isShapeActive)
            {
                _shapeStorage.shapes[index]?.ActivateShape();
                validShape++;
            }
        }

        if (validShape == 0)
        {
            //game Over
            GameEvents.GameOver(false);
        }
    }

    private bool CheckIfShapeCanBePlacedOnGrid(Shape currentShape)
    {
        var currentShapeData = currentShape.currentShapeData;
        var shapeColoumns = currentShapeData._coloumns;
        var shapeRows = currentShapeData._rows;

        List <int> originalShapeFilledUpSquares = new List<int>();
        var squareIndex = 0;

        for (var rowIndex = 0; rowIndex < shapeRows; rowIndex++)
        {
            for (var coloumnIndex = 0; coloumnIndex < shapeColoumns; coloumnIndex++)
            {
                if (currentShapeData._board[rowIndex].coloumn[coloumnIndex])
                {
                    originalShapeFilledUpSquares.Add(squareIndex);
                }

                squareIndex++;
            }
        }

        if (currentShape._totalSquareNumber != originalShapeFilledUpSquares.Count)
        {
            Debug.LogError("Number of filled up squares are not the same as the original shape have");
        }

        var squareList = GetAllSquaresCombination(shapeColoumns, shapeRows);

        bool canBePlaced = false;

        foreach(var number in squareList)
        {
            bool shapeCanBePlacedOnTheBoard = true;
            foreach (var sqaureIndexToCheck in originalShapeFilledUpSquares)
            {
                var comp = _gridSquares[number[sqaureIndexToCheck]].GetComponent<GridSquare>();
                if (comp._squareOccupied)
                {
                    shapeCanBePlacedOnTheBoard = false;
                }
            }

            if (shapeCanBePlacedOnTheBoard)
            {
                canBePlaced = true;
            }
        }

        return canBePlaced;
    }

    private List<int[]> GetAllSquaresCombination(int coloumns, int rows)
    {
        var squareList = new List<int[]>();
        var lastColoumnIndex = 0;
        var lastRowIndex = 0;

        int safeIndex = 0;

        while (lastRowIndex + (rows - 1) < 9)
        {
            var rowData = new List<int>();

            for (var row = lastRowIndex; row < lastRowIndex + rows; row++)
            {
                for (var coloumn = lastColoumnIndex; coloumn < lastColoumnIndex + coloumns; coloumn++)
                {
                    rowData.Add(_lineIndicator.line_data[row, coloumn]);
                }
            }

            squareList.Add(rowData.ToArray());

            lastColoumnIndex++;

            if (lastColoumnIndex + (coloumns - 1) >= 9)
            {
                lastRowIndex++;
                lastColoumnIndex = 0;
            }

            safeIndex++;
            if (safeIndex > 100)
            {
                break;
            }
        }

        return squareList;
    }
}