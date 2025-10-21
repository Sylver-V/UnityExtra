using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomTest : MonoBehaviour
{
    public List<string> testList = new List<string> { "A", "B", "C", "D" };
    public string lastPicked;

    private void Start()
    {
        // Teste inicial
        string picked = testList.GetRandomButNotSame(lastPicked);
        Debug.Log($"Último: {lastPicked} | Novo: {picked}");
        lastPicked = picked;
    }
}
