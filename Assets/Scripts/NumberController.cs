using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class NumberController : MonoBehaviour
{
    public static NumberController Instance;
    public List<CubeNumber> cubeNumbers;

    void Awake()
    {
        Instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
    }

    public CubeNumber GetRandomCubeNumber()
    {
        List<CubeNumber> b = new List<CubeNumber>();
        foreach (var item in cubeNumbers)
        {
            if (item.isSpawn)
            {
                if (item.probability >= Random.value)
                {
                    if (item.isOpen)
                    {
                        b.Add(item);
                    }
                }
            }
        }

        if (b.Count == 0)
        {
            b.Add(cubeNumbers[0]);
        }
        int id = Random.Range(0, b.Count);
        return b[id];
    }

    public CubeNumber GetCubeNextNumber(int number)
    {
        foreach (var item in cubeNumbers)
        {
            if (item.numberCube == number)
            {
                item.isOpen = true;
            }
        }

        number += number;
        foreach (var item in cubeNumbers)
        {
            if (item.numberCube == number)
            {
                return item;
            }
        }

        return null;
    }
}

[System.Serializable]
public class CubeNumber
{
    public int numberCube;
    public Material materialNumber;
    public bool isSpawn;
    [Range(0f, 1f)] public float probability = 0;
    public bool isOpen;
}