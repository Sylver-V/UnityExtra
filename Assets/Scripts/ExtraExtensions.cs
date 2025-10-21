using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public static class ExtraExtensions
{
#if UNITY_EDITOR
    [UnityEditor.MenuItem("Victor/Test")]
    public static void Test()
    {
        Debug.Log("Test");
    }

    [MenuItem("Victor/Cylinder %g")]
    public static void Test2()
    {
        Debug.Log("Test2 - Criando GameObject");

        GameObject parent = new GameObject("CylinderContainer");

        GameObject cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);

        cylinder.transform.SetParent(parent.transform);

        cylinder.transform.localPosition = Vector3.zero;

        parent.transform.position = Vector3.zero;

    }
#endif


    public static T GetRandom<T>(this List<T> list)
    {
        return list[Random.Range(0, list.Count)];
    }

    public static T GetRandom<T>(this T[] array)
    {
        if (array.Length == 0)
            return default(T);

        return array[Random.Range(0, array.Length)];
    }

    public static T GetRandomButNotSame<T>(this List<T> list, T unique)
    {
        if (list.Count == 0) return default(T);
        if (list.Count == 1) return list[0];

        T result;
        int attempts = 0;

        do
        {
            result = list[Random.Range(0, list.Count)];
            attempts++;
        } while (EqualityComparer<T>.Default.Equals(result, unique) && attempts < 10);

        return result;
    }

}
