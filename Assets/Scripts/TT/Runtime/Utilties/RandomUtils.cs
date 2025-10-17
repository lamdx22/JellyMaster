using System.Collections.Generic;

public class RandomUtils
{
    public List<int> RandomFrequence(int getCount, List<int> source)
    {
        List<int> result = new List<int>();


        return result;
    }

    public static T Random<T>(T[] array)
    {
        int randIndex = UnityEngine.Random.Range(0, array.Length);
        return array[randIndex];
    }
}
