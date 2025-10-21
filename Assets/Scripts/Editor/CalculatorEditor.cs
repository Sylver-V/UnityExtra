using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(Calculator))]
public class CalculatorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        //base.OnInspectorGUI();
        Calculator myTarget = (Calculator)target;

        myTarget.cubePrefab = (GameObject)EditorGUILayout.ObjectField(myTarget.cubePrefab, typeof(GameObject), true);
        myTarget.spherePrefab = (GameObject)EditorGUILayout.ObjectField(myTarget.spherePrefab, typeof(GameObject), true);
        myTarget.speed = EditorGUILayout.IntField("A", myTarget.speed);
        myTarget.gear = EditorGUILayout.IntField("B", myTarget.gear);

        EditorGUILayout.LabelField("A + B", myTarget.Total.ToString());

        EditorGUILayout.HelpBox("Calcule A + B!", MessageType.Info);

        EditorGUILayout.LabelField("A x B", myTarget.Produto.ToString());

        EditorGUILayout.HelpBox("Calcule A + B!", MessageType.Info);

        if (myTarget.Total > 200)
        {
            EditorGUILayout.HelpBox("Número elevado", MessageType.Error);
        }

        if (myTarget.Produto > 2000)
        {
            EditorGUILayout.HelpBox("Número elevado", MessageType.Error);
        }

        GUI.color = new Color(1f, 0.5f, 0f);
        if (GUILayout.Button("Create Cube"))
        {
            myTarget.CreateCube();
        }

        GUI.color = Color.yellow;
        if (GUILayout.Button("Create Sphere"))
        {
            myTarget.CreateSphere();
        }
    }
}
