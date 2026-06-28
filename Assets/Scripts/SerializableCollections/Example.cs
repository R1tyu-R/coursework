using System;
using UnityEngine;
using System.Collections.Generic;

[Serializable]
public class StringIntDictionary : SerializableDictionary<string, int>
{
}

[Serializable]
public class IntArray2D : Serializable2DArray<int>
{

}
public class Example : MonoBehaviour
{
    [SerializeField] private StringIntDictionary itemPrices = new StringIntDictionary();

    [SerializeField] private IntArray2D intArray = new IntArray2D();

    private void Start()
    {
        Debug.Log("Элементы словаря");
        List<string> keys = itemPrices.Keys();
        for (int i = 0; i < keys.Count; i++)
        {
            Debug.Log(keys[i]);
        }

        Debug.Log("Элементы массива");
        int arrHeight = intArray.Height;
        int arrWidth = intArray.Width;
        for (int y = 0; y < arrHeight; y++)
        {
            for (int x = 0; x < arrWidth; x++)
            {
                Debug.Log($"[{y},{x} ] - {intArray[x, y]}");
            }
        }

    }
}
