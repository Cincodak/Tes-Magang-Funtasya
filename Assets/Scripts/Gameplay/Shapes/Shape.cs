using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Shape : MonoBehaviour, IPointerClickHandler, IPointerUpHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerDownHandler
{
    public GameObject _squareShapeImage;
    public Vector3 _shapeSelectedScale;
    public Vector2 offset = new Vector2(0, 700f);

    [HideInInspector]
    public ShapeData currentShapeData;

    public int _totalSquareNumber {get; set;}

    private List<GameObject> _currentShape = new List<GameObject>();
    private Vector3 _shapeStartScale;
    private RectTransform _tranform;
    private bool _shapedDraggable = true;
    private Canvas _canvas;
    private Vector3 _startPosition;
    private bool _shapeActive = true;

    void Awake()
    {
        _shapeStartScale = GetComponent<RectTransform>().localScale;
        _tranform = GetComponent<RectTransform>();
        _canvas = GetComponentInParent<Canvas>();
        _shapedDraggable = true;
        _startPosition = transform.localPosition;
        _shapeActive = true;
    }

    void OnEnable()
    {
        GameEvents.MoveShapeToStartPosition += MoveShapeToStartPosition;
        GameEvents.SetShapeInActive += SetShapeInActive;
    }

    void OnDisable()
    {
        GameEvents.MoveShapeToStartPosition -= MoveShapeToStartPosition;
        GameEvents.SetShapeInActive -= SetShapeInActive;
    }

    public bool IsOnStartPosition()
    {
        return _tranform.localPosition == _startPosition;
    }

    public bool IsAnyOfShapeSquareActive()
    {
        foreach (var square in _currentShape)
        {
            if (square.gameObject.activeSelf)
                return true;
        }

        return false;
    }

    public void DeactivateShape()
    {
        if (_shapeActive)
        {
            foreach(var sqaure in _currentShape)
            {
                sqaure?.GetComponent<ShapeSquare>().DeactivateShape();
            }
        }

        _shapeActive = false;
    }

    public void SetShapeInActive()
    {
        if (IsOnStartPosition() == false && IsAnyOfShapeSquareActive())
        {
            foreach (var square in _currentShape)
            {
                square.gameObject.SetActive(false);
            }
        }
    }

    public void ActivateShape()
    {
        if (!_shapeActive)
        {
            foreach(var square in _currentShape)
            {
                square?.GetComponent<ShapeSquare>().ActivateShape();
            }
        }

        _shapeActive = true;
    }

    public void RequestNewShape(ShapeData shapeData)
    {
        _tranform.localPosition = _startPosition;
        CreateShape(shapeData);
    }

    public void CreateShape(ShapeData shapeData)
    {
        currentShapeData = shapeData;
        _totalSquareNumber = GetNumberOfSquare(shapeData);

        while (_currentShape.Count <= _totalSquareNumber)
        {
            _currentShape.Add(Instantiate(_squareShapeImage, transform) as GameObject);
        }

        foreach (var square in _currentShape)
        {
            square.gameObject.transform.position = Vector3.zero;
            square.gameObject.SetActive(false);
        }

        var squareRect = _squareShapeImage.GetComponent<RectTransform>();
        var moveDistance = new Vector2 (squareRect.rect.width * squareRect.localScale.x, squareRect.rect. height * squareRect.localScale.y);

        int currentIndexInList = 0;

        for (int i = 0; i < shapeData._rows; i++)
        {
            for (int j = 0; j < shapeData._coloumns; j++)
            {
                if (shapeData._board[i].coloumn[j])
                {
                    _currentShape[currentIndexInList].SetActive(true);
                    _currentShape[currentIndexInList].GetComponent<RectTransform>().localPosition = new Vector2 (GetXPositionForShapeSquare(shapeData, j, moveDistance), GetYPositionForShapeSquare(shapeData, i, moveDistance));

                    currentIndexInList++;
                }
            }
        }
    }

    public float GetYPositionForShapeSquare(ShapeData shapeData, int row, Vector2 moveDistance)
    {
        float shiftOnY = 0;

        if (shapeData._rows > 1)
        {
            if (shapeData._rows % 2 != 0)
            {
                var middleSquareIndex = (shapeData._rows - 1) / 2;
                var multiplier = (shapeData._rows - 1) / 2;

                if (row < middleSquareIndex)
                {
                    shiftOnY = moveDistance.y * 1;
                    shiftOnY *= multiplier;
                }
                else if (row > middleSquareIndex)
                {
                    shiftOnY = moveDistance.y * -1;
                    shiftOnY *= multiplier;
                }
            }
            else
            {
                var middleSquareIndex2 = (shapeData._rows == 2) ? 1 : (shapeData._rows / 2);
                var middleSquareIndex1 = (shapeData._rows == 2) ? 0 : shapeData._rows - 2;
                var multiplier = shapeData._rows / 2;

                if (row == middleSquareIndex1 || row == middleSquareIndex2)
                {
                    if (row == middleSquareIndex2)
                        shiftOnY = (moveDistance.y / 2) * -1;
                    if (row == middleSquareIndex1)
                        shiftOnY = (moveDistance.y / 2);
                }

                if (row < middleSquareIndex1 && row < middleSquareIndex2)
                {
                    shiftOnY = moveDistance.y * 1;
                    shiftOnY *= multiplier;
                }
                else if (row > middleSquareIndex1 && row > middleSquareIndex2)
                {
                    shiftOnY = moveDistance.y * -1;
                    shiftOnY *= multiplier;
                }
            }
        }

        return shiftOnY;
    }

    public float GetXPositionForShapeSquare(ShapeData shapeData, int coloumn, Vector2 moveDistance)
    {
        float shiftOnX = 0;

        if (shapeData._coloumns > 1)
        {
            if (shapeData._coloumns % 2 != 0)
            {
                var middleSquareIndex = (shapeData._coloumns - 1) / 2;
                var multiplier = (shapeData._coloumns - 1) / 2;
                if (coloumn < middleSquareIndex)
                {
                    shiftOnX = moveDistance.x * -1;
                    shiftOnX *= multiplier;
                }
                else if(coloumn > middleSquareIndex)
                {
                    shiftOnX = moveDistance.x * 1;
                    shiftOnX *= multiplier;
                }
            }
            else
            {
                var middleSquareIndex2 = (shapeData._coloumns == 2) ? 1 : (shapeData._coloumns / 2);
                var middleSquareIndex1 = (shapeData._coloumns == 2) ? 0 : shapeData._coloumns - 1;
                var multiplier = shapeData._coloumns / 2;

                if (coloumn == middleSquareIndex1 || coloumn == middleSquareIndex2)
                {
                    if (coloumn == middleSquareIndex2)
                        shiftOnX = moveDistance.x / 2;
                    if (coloumn == middleSquareIndex1)
                        shiftOnX = (moveDistance.x / 2) * -1;
                }

                if (coloumn < middleSquareIndex1 && coloumn < middleSquareIndex2)
                {
                    shiftOnX = moveDistance.x * -1;
                    shiftOnX *= multiplier;
                }
                else if (coloumn > middleSquareIndex1 && coloumn > middleSquareIndex2)
                {
                    shiftOnX = moveDistance.x * 1;
                    shiftOnX *= multiplier;
                }
            }
        }

        return shiftOnX;
    }

    private int GetNumberOfSquare(ShapeData shapeData)
    {
        int number = 0;
        foreach (var rowData in shapeData._board)
        {
            foreach (var active in rowData.coloumn)
            {
                if (active)
                number++;
            }
        }

        return number;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        GetComponent<RectTransform>().localScale = _shapeSelectedScale;
    }

    public void OnDrag(PointerEventData eventData)
    {
        _tranform.anchorMin = new Vector2(0, 0);
        _tranform.anchorMax = new Vector2(0, 0);
        _tranform.pivot = new Vector2(0, 0);

        Vector2 pos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvas.transform as RectTransform, eventData.position, Camera.main, out pos);
        _tranform.localPosition = pos + offset;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        GetComponent<RectTransform>().localScale = _shapeStartScale;
        GameEvents.CheckIfShapeCanBePlaced();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        
    }

    public void MoveShapeToStartPosition()
    {
        _tranform.transform.localPosition = _startPosition;
    }
}
