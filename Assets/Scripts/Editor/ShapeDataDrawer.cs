using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ShapeData), false)]
[CanEditMultipleObjects]
[System.Serializable]
public class ShapeDataDrawer : Editor
{
    private ShapeData ShapeDataInstance => target as ShapeData;

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        ClearBoardButton();
        EditorGUILayout.Space();

        DrawColoumnsInputFields();
        EditorGUILayout.Space();

        if (ShapeDataInstance._board != null && ShapeDataInstance._coloumns > 0 && ShapeDataInstance._rows > 0)
        {
            DrawBoardTable();
        }

        serializedObject.ApplyModifiedProperties();

        if (GUI.changed)
        {
            EditorUtility.SetDirty(ShapeDataInstance);
        }
    }

    private void ClearBoardButton()
    {
        if (GUILayout.Button("Clear Board"))
        {
            ShapeDataInstance.Clear();
        }
    }

    private void DrawColoumnsInputFields()
    {
        var coloumnTemp = ShapeDataInstance._coloumns;
        var rowTemp = ShapeDataInstance._rows;

        ShapeDataInstance._coloumns = EditorGUILayout.IntField("Coloumns", ShapeDataInstance._coloumns);
        ShapeDataInstance._rows = EditorGUILayout.IntField("Rows", ShapeDataInstance._rows);

        if ((ShapeDataInstance._coloumns != coloumnTemp || ShapeDataInstance._rows != rowTemp) && ShapeDataInstance._coloumns > 0 && ShapeDataInstance._rows > 0)
        {
            ShapeDataInstance.CreateNewBoard();
        }
    }

    private void DrawBoardTable()
    {
        var tableStyle = new GUIStyle("box");
        tableStyle.padding = new RectOffset(10, 10, 10, 10);
        tableStyle.margin.left = 32;

        var headerColoumnStyle = new GUIStyle();
        headerColoumnStyle.fixedWidth = 65;
        headerColoumnStyle.alignment = TextAnchor.MiddleCenter;

        var rowStyle = new GUIStyle();
        rowStyle.fixedHeight = 25;
        rowStyle.alignment = TextAnchor.MiddleCenter;

        var dataFieldStyle = new GUIStyle(EditorStyles.miniButtonMid);
        dataFieldStyle.normal.background = Texture2D.grayTexture;
        dataFieldStyle.onNormal.background = Texture2D.whiteTexture;

        for (var row = 0; row < ShapeDataInstance._rows; row++)
        {
            EditorGUILayout.BeginHorizontal(headerColoumnStyle);

            for (var coloumn = 0; coloumn < ShapeDataInstance._coloumns; coloumn++)
            {
                EditorGUILayout.BeginHorizontal(rowStyle);
                var data = EditorGUILayout.Toggle(ShapeDataInstance._board[row].coloumn[coloumn], dataFieldStyle);
                ShapeDataInstance._board[row].coloumn[coloumn] = data;
                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.EndHorizontal();
        }
    }
}
