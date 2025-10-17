using System;

public class ArrayUtils
{
    public static T[] Shuffle<T>(T[] array)
    {
        System.Random rng = new System.Random();
        T[] newArray = new T[array.Length];
        Array.Copy(array, newArray, array.Length);

        int n = newArray.Length;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            T value = newArray[k];
            newArray[k] = newArray[n];
            newArray[n] = value;
        }

        return newArray;
    }

    public static int IndexOf<T>(T[] array, T item)
    {
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i].Equals(item)) return i;
        }

        return -1;
    }
    public static T GetPrevious<T>(T[] array, ref int currentIndex)
    {
        if (currentIndex - 1 < 0)
        {
            currentIndex = array.Length - 1;
        }
        else
        {
            currentIndex = currentIndex - 1;
        }

        return array[currentIndex];
    }

    public static T GetNext<T>(T[] array, ref int currentIndex)
    {
        if (currentIndex + 1 >= array.Length)
        {
            currentIndex = 0;
        }
        else
        {
            currentIndex = currentIndex + 1;
        }

        return array[currentIndex];
    }
}
