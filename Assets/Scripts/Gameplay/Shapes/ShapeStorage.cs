using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShapeStorage : MonoBehaviour
{
    public List<ShapeData> shapeDatas;
    public List<Shape> shapes;

    void OnEnable()
    {
        GameEvents.RequestNewShapes += RequestNewShapes;
    }

    void OnDisable()
    {
        GameEvents.RequestNewShapes -= RequestNewShapes;
    }

    void Start()
    {
        foreach(var shape in shapes)
        {
            var shapeIndex = UnityEngine.Random.Range(0, shapeDatas.Count);
            shape.CreateShape(shapeDatas[shapeIndex]);
        }
    }

    public Shape GetCurrentSelectedShape()
    {
        foreach (var shape in shapes)
        {
            if (shape.IsOnStartPosition() == false && shape.IsAnyOfShapeSquareActive())
                return shape;
        }

        Debug.LogError("There is no shape selected!");
        return null;
    }

    public void RequestNewShapes()
    {
        foreach(var shape in shapes)
        {
            var shapeIndex = UnityEngine.Random.Range(0, shapeDatas.Count);
            shape.RequestNewShape(shapeDatas[shapeIndex]);
        }
    }
}