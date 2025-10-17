using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LevelUtils
{
    public const string UserType = "User";

    static Dictionary<string, ArrayIntSO> _data = new Dictionary<string, ArrayIntSO>();

    public static int[] GetLevelExp(string type)
    {
        if (!_data.ContainsKey(type))
        {
            var so = Resources.Load<ArrayIntSO>("SO/LevelSO/" + type);
            if (so == null)
            {
                Debug.Log($"ArrayIntSO: {type} doesn't exists!");
                return null;
            }
            _data.Add(type, so);
        }

        return _data[type].Arrays;
    }

    public static int GetLevel(string type, int exp)
    {
        int[] expPoints = GetLevelExp(type);
        if (expPoints == null) return 0;

        int level = 0;

        for (int i = 0; i < expPoints.Length; ++i)
        {
            if (expPoints[i] > exp)
                break;
            level++;
        }

        return level;
    }

    public static int GetUserLevel()
    {
        int exp = UserData.Instance.Info.Exp;
        int level = LevelUtils.GetLevel("User", exp);
        return level;
    }

    public static bool IsLevelUp(int firstExp, int lastExp)
    {
        int fLv = LevelUtils.GetLevel("User", firstExp);
        int lLv = LevelUtils.GetLevel("User", lastExp);
        return fLv != lLv;
    }

    public static Tuple<int, int> GetRangeExp(string type, int level)
    {
        int[] expPoints = GetLevelExp(type);
        if (expPoints == null) return null;
        if (level >= expPoints.Length) return new Tuple<int, int>(expPoints[expPoints.Length - 2], expPoints.Last());

        int min, max;

        min = expPoints[level - 1];
        max = expPoints[level];

        Tuple<int, int> result = new Tuple<int, int>(min, max);

        return result;
    }
}
