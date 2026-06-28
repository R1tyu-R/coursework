using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Serializable2DArray<T> : ISerializationCallbackReceiver
{
    [SerializeField] private int width = 1;
    [SerializeField] private int height = 1;
    [SerializeField] List<T> values = new(); 

    
    public int Height
    {
        get
        {
            return height;
        }
    
    }
    public int Width
    {
        get 
        { 
            return width;
        }
    }
    public int Count
    {
        get
        { 
            return values.Count;
        }
    }
  
    public void EnsureSize()
    {
        width = Math.Max(1, width);
        height = Math.Max(1, height);
        if(values == null)
        { 
            values = new List<T>();
        }
        int currentSize = height* width;
        while( values.Count< currentSize)
        {
            values.Add(default(T));
        }

        if (values.Count > currentSize)
        {
            values.RemoveRange(currentSize, values.Count - currentSize);
        }
    }

    int GetIndex(int x, int y )
    { 
        return y * width + x ;
    }

    void CheckBounds(int x, int y )
    {
        if (x >= width || x  < 0 )
        {
            throw new IndexOutOfRangeException("X index is outside the 2D array");
        }

        if ( y < 0 || y >= height)
        {
            throw new IndexOutOfRangeException("Y index is outside the 2D array");
        }
    }


    public T[,] ToArray()
    { 
        EnsureSize();
        T[,] newArray = new T[width, height];

        for ( int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                newArray[x, y] = values[GetIndex(x, y)];
            }
        }
        return newArray;
    }

    public void FromArray(T[,] array)
    {
        values = new List<T>();
        if (array == null )
        {
            height = 1; 
            width = 1;
            EnsureSize();
            return;
        }
        width = array.GetLength(0);
        height = array.GetLength(1);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                values.Add(array[x, y]);
            }
        }
        EnsureSize();
    }

    public T this[int x, int y]
    { 
        get
        {
            EnsureSize();
            CheckBounds(x, y);
            return values[GetIndex(x, y)];
        }
        set
        {
            EnsureSize();
            CheckBounds(x, y);
            values[GetIndex(x, y)] = value;
        }
    }

    public void Resize(int newWidth , int newHeight )
    {
        newWidth = Math.Max(1, newWidth);
        newHeight = Math.Max(1, newHeight);

        EnsureSize();

        List<T> newValues = new List<T>(newWidth * newHeight);
        for (int y = 0; y < newHeight; y++)
        {
            for (int x = 0; x < newWidth; x++)
            {
                if (x < width && y < height)
                {
                    int oldIndex = GetIndex(x, y);
                    newValues.Add(values[oldIndex]);
                }
                else
                {
                    newValues.Add(default(T));
                }
            }
        }
        width = newWidth;
        height = newHeight;
        values = newValues;
    }


    public void OnBeforeSerialize()
    {
        EnsureSize();
    }
    public void OnAfterDeserialize()
    {
        EnsureSize();
    }


}
