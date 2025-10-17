using System.Collections.Generic;
using UnityEngine;

public class TutorialCtrl : MonoBehaviour
{
    const string FIRST_PLAY_GAME_KEY = "FIRST_PLAY_GAME";
    [SerializeField] List<GameObject> _tutorialObjs = new List<GameObject>();
    [SerializeField] GameObject _gachaBtn, _dailyBtn;

    private void Awake()
    {
        if (!PlayerPrefs.HasKey(FIRST_PLAY_GAME_KEY))
        {
            _gachaBtn.SetActive(false);
            _dailyBtn.SetActive(false);
            LeanTween.delayedCall(2f, () =>
            {
                _tutorialObjs.ForEach(obj => obj.SetActive(true));
            });
        }
        else
        {
            Destroy(this);
        }
    }

    private void Update()
    {

    }

    public void SetDoneTutorial()
    {
        if (!PlayerPrefs.HasKey(FIRST_PLAY_GAME_KEY))
        {
            _gachaBtn.SetActive(true);
            _dailyBtn.SetActive(true);
            PlayerPrefs.SetInt(FIRST_PLAY_GAME_KEY, 1);
            _tutorialObjs.ForEach(obj => obj.SetActive(false));
        }

        Destroy(this);
    }

}
