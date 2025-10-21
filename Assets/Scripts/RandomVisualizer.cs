using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RandomVisualizer : MonoBehaviour
{
    [Header("Dados de teste")]
    public List<string> stringList = new List<string> { "Maçã", "Banana", "Laranja", "Uva" };
    public string[] stringArray = { "Vermelho", "Amarelo", "Laranja", "Roxo" };

    [Header("UI")]
    public TMP_Text listRandomText;
    public TMP_Text arrayRandomText;
    public TMP_Text notSameRandomText;

    private string lastPicked;

    public void TestListRandom()
    {
        var result = stringList.GetRandom();
        listRandomText.text = $"{result}";
    }

    public void TestArrayRandom()
    {
        var result = stringArray.GetRandom();
        arrayRandomText.text = $"{result}";
    }

    public void TestNotSameRandom()
    {
        var result = stringList.GetRandomButNotSame(lastPicked);
        notSameRandomText.text = $"{result}";
        lastPicked = result;
    }
}
