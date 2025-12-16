using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
[System.Serializable]
public class ShapeData : ScriptableObject
{
    [System.Serializable]
    public class Row
    {
        public bool[] coloumn;
        private int _size = 0;

        public Row(){}

        public Row(int size)
        {
            CreateRow(size);
        }

        public void CreateRow(int size)
        {
            _size = size;
            coloumn = new bool [_size];
            ClearRow();
        }

        public void ClearRow()
        {
            for (int i = 0; i < _size; i++)
            {
                coloumn[i] = false;
            }
        }
    }

    public int _coloumns = 0;
    public int _rows = 0;
    public Row[] _board;

    public void Clear()
    {
        for (var i = 0; i < _rows; i++)
        {
            _board[i].ClearRow();
        }
    }

    public void CreateNewBoard()
    {
        _board = new Row[_rows];

        for (var i = 0; i < _rows; i++)
        {
            _board[i] = new Row(_coloumns);   
        }
    }
}