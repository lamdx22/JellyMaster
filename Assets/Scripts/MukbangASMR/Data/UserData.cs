using System;
using System.Linq;
using TT;
using UnityEngine;

[System.Serializable]
public class UserInfo
{
    public int Coin;
    public string UserName;
    public int Exp;
    public string[] PurchasedItems = new string[] { };
}

public class UserData : Singleton<UserData>
{
    #region Define
    public const string DefaultFileName = "user-data-default";
    public const string DataFileName = "user-data.json";
    #endregion

    public UserInfo Info { get; private set; } = new UserInfo();
    //JsonDataService _jsonDataService = new JsonDataService();

    public void LoadData()
    {
        //Info = _jsonDataService.LoadData<UserInfo>(DataFileName);
        //if (Info == null)
        //{
            //TextAsset textAsset = Resources.Load<TextAsset>(DefaultFileName);
            //Info = JsonUtility.FromJson<UserInfo>(textAsset.text);
            //_jsonDataService.SaveData(DataFileName, Info);
        //}
        Info.Coin = 5000;
    }

    public bool TakeCoin(int amount)
    {
        if (Info.Coin < amount)
        {
            return false;
        }
        else
        {
            Info.Coin -= amount;
            SaveUserData();
            return true;
        }
    }

    public bool CanTakeCoin(int amount)
    {
        return Info.Coin >= amount;
    }

    public void AddCoin(int amount)
    {
        Info.Coin += amount;
        SaveUserData();
    }

    public bool AddItem(string itemId)
    {
        if (IsOwnedItem(itemId)) return false;
        //Info.PurchasedItems.Add(itemId);
        Array.Resize(ref Info.PurchasedItems, Info.PurchasedItems.Length + 1);
        Info.PurchasedItems[Info.PurchasedItems.Length - 1] = itemId;
        SaveUserData();
        return true;
    }

    public bool IsOwnedItem(string itemId)
    {
        if (Info == null || Info.PurchasedItems == null) return false;
        return Info.PurchasedItems.Any(item => item.Equals(itemId));
    }

    public void AddExp(int exp)
    {
        int fExp = Info.Exp;
        Info.Exp += exp;
        if (LevelUtils.IsLevelUp(fExp, fExp + exp))
            Observer.Instance.NotifyWithData(ObserverTopic.OnLvUp, LevelUtils.GetUserLevel());
        SaveUserData();
    }

    public void SaveUserData()
    {
        //_jsonDataService.SaveData(DataFileName, Info);
    }

    public void ChangeUserName(string userName)
    {
        this.Info.UserName = userName;
    }
}
