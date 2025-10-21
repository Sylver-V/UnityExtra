using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Calculator : MonoBehaviour
{
    public GameObject cubePrefab;
    public GameObject spherePrefab;

    public int speed = 20;
    public int gear = 5;

    public int Total
    {
        get { return speed + gear; }
    }

    public int Produto
    {
        get { return speed * gear; }
    }

    public void CreateCube()
    {
        var a = Instantiate(cubePrefab);
        a.transform.position = Vector3.zero;
    }

    public void CreateSphere()
    {
        var a = Instantiate(spherePrefab);
        a.transform.position = Vector3.zero;
    }
}
