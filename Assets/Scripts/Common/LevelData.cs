using System.Collections.Generic;
using UnityEngine;

public class LevelData
{
    static Dictionary<string, ArrayIntSO> _data = new Dictionary<string, ArrayIntSO>();

    public static int[] GetLevelExp(string type)
    {
        if (!_data.ContainsKey(type))
        {
            var so = Resources.Load<ArrayIntSO>("SO/LevelSO/");
            if (so == null)
            {
                Debug.Log($"ArrayIntSO: {type} doesn't exists!");
                return null;
            }
            _data.Add(type, so);
        }

        return _data[type].Arrays;
    }
}
