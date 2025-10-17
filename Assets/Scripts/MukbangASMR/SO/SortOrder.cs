using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "SO/Order")]
public class SortOrder : ScriptableObject
{
    public List<DecorItemSO> Items;
}
