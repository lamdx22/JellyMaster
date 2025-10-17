using Assets.SimpleLocalization.Scripts;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public enum GameLanguage
{
    English, Vietnamese, France, Russia, Chinese, Korean
}

public class GameManager : SingletonDontDestroy<GameManager>
{
    public const string LANGUAGE_KEY = "language-key";
    public const string FIRST_PLAY_GAME = "FIRST_PLAY_GAME";
    [SerializeField] GameRewardDataSO _gameReward;
    [SerializeField] CharacterSoundSO _mukbangSound;
    [SerializeField] GameSoundSO _gameSound;

    public GameRewardDataSO RewardSO => _gameReward;
    public CharacterSoundSO CharSound => _mukbangSound;
    public GameSoundSO GameSound => _gameSound;

    public GameObject endPanel;
    bool isEnd = false;
    [SerializeField] CanvasScaler canvasScaler;
    float width, height;

    private void Awake()
    {
        LocalizationManager.Read();
        if (!PlayerPrefs.HasKey(FIRST_PLAY_GAME))
        {
            switch (Application.systemLanguage)
            {
                case SystemLanguage.Korean:
                    LocalizationManager.Language = "Korean";
                    break;
                case SystemLanguage.Vietnamese:
                    LocalizationManager.Language = "Vietnamese";
                    break;
                case SystemLanguage.French:
                    LocalizationManager.Language = "France";
                    break;
                case SystemLanguage.Russian:
                    LocalizationManager.Language = "Russia";
                    break;
                case SystemLanguage.Chinese:
                    LocalizationManager.Language = "Chinese";
                    break;
                default:
                    LocalizationManager.Language = "English";
                    break;
            }
            PlayerPrefs.SetInt(FIRST_PLAY_GAME, 1);
        }

        LocalizationManager.Language = PlayerPrefs.GetString(LANGUAGE_KEY, "English");
        UserData.Instance.LoadData();

        //var bg = GameObject.FindObjectsOfType<FitToScreen>(true);
        var bg = Resources.FindObjectsOfTypeAll<FitToScreen>()
            .Where(t => t.gameObject.scene.isLoaded)
            .ToArray();
        for (int i = 0; i < bg.Length; i++)
        {
            bg[i].Fit(UIManager.Instance.GameCanvas);
        }

        Application.targetFrameRate = 60;
        OnChangeSize();
    }

    private void Update()
    {
        if (width != Screen.width || height != Screen.height)
        {
            OnChangeSize();
        }


    }

    public void EndGame()
    {
        if (!isEnd)
        {
            isEnd = true;
            Luna.Unity.LifeCycle.GameEnded();
            //endPanel.SetActive(true);
        }
    }

    public void OpenStore()
    {
        Luna.Unity.Playable.InstallFullGame();
    }

    void OnChangeSize()
    {
        Debug.Log("change size");
        width = Screen.width;
        height = Screen.height;
        if (width / height >= 0.5625f)
        {
            canvasScaler.matchWidthOrHeight = 1;
            Camera.main.backgroundColor = new Color(250f / 255f, 227f / 255f, 189f / 255f);
        }
        else
        {
            canvasScaler.matchWidthOrHeight = 0;
            Camera.main.backgroundColor = new Color(90f / 255f, 199f / 255f, 252f / 255f);
        }
    }

    public static Texture2D Screenshot()
    {
        float width, height = 0;
        if (Screen.width / Screen.height >= 0.5625f)
        {
            height = 1920f;
            width = height * ((float)Screen.width / (float)Screen.height);
        }
        else
        {
            width = 1080f;
            height = width * ((float)Screen.height / (float)Screen.width);
        }

        RenderTexture renderTexture = new RenderTexture((int)width, (int)height, 24);
        Camera.main.targetTexture = renderTexture;
        Texture2D screenShot = new Texture2D((int)width, (int)height, TextureFormat.RGBA32, false);

        Camera.main.Render();
        RenderTexture.active = renderTexture;
        screenShot.ReadPixels(new Rect(0, 0, (int)width, (int)height), 0, 0);
        screenShot.Apply();

        Camera.main.targetTexture = null;
        RenderTexture.active = null;
        Destroy(renderTexture);

        return screenShot;
    }
}
