using System;
using System.Collections;
using GoogleMobileAds.Api;
using UnityEngine;
using UnityEngine.SceneManagement;

// Вся реклама игры. Один объект на игру, живёт между сценами (DontDestroyOnLoad), как MusicPlayer.
// Стоит в MainMenu (первая сцена). Если уровень запустили прямо из редактора, Instance = null,
// и тогда реклама просто не показывается: игра работает как обычно.
//  - Banner: внизу, только в главном меню (там же выбор уровня и настройки).
//  - Interstitial: между уровнями (экран итогов), не чаще interstitialCooldownSeconds.
//  - Rewarded: бонус масла в паузе. Награда выдаётся ТОЛЬКО в колбэке «пользователь заслужил награду».
// На время показа рекламы: игра на паузе (timeScale = 0) и звук выключен, потом всё возвращается.
public class AdsManager : MonoBehaviour
{
    public static AdsManager Instance;

    [SerializeField] AdSettings settings;

    BannerView banner;
    InterstitialAd interstitial;
    RewardedAd rewarded;

    float lastInterstitialTime;      // когда последний раз показывали полноэкранную рекламу (realtime)
    bool interstitialShownBefore;
    Action afterInterstitial;        // что сделать, когда реклама закрылась
    bool adOnScreen;                 // сейчас идёт показ
    float savedTimeScale;

    // Высота баннера в пикселях (0, если баннера нет). SafeArea поднимает кнопки над ним.
    public static float BannerHeightPx;

    public bool RewardedReady
    {
        get { return rewarded != null && rewarded.CanShowAd() && !adOnScreen; }
    }

    public float RewardOilAmount
    {
        get { return settings.rewardOilAmount; }
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        BannerHeightPx = 0f;           // static переживает перезапуск Play в редакторе — обнуляем
        DontDestroyOnLoad(gameObject);

        // События рекламы приходят из другого потока. С этим флагом они приходят в главном потоке Unity,
        // и в колбэках можно спокойно трогать объекты сцены
        MobileAds.RaiseAdEventsOnUnityMainThread = true;
        MobileAds.Initialize(status =>
        {
            LoadInterstitial();
            LoadRewarded();
            UpdateBanner(SceneManager.GetActiveScene().name);
        });
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateBanner(scene.name);
    }

    // ---------- Banner ----------

    // Баннер нужен только в главном меню. В других сценах убираем
    void UpdateBanner(string sceneName)
    {
        if (sceneName == "MainMenu") ShowBanner();
        else HideBanner();
    }

    void ShowBanner()
    {
        if (banner == null) banner = new BannerView(settings.bannerId, AdSize.Banner, AdPosition.Bottom);
        banner.LoadAd(new AdRequest());
        banner.Show();
        BannerHeightPx = banner.GetHeightInPixels();
    }

    void HideBanner()
    {
        BannerHeightPx = 0f;
        if (banner == null) return;
        banner.Destroy();      // уничтожаем: в следующий раз в меню создадим заново
        banner = null;
    }

    // ---------- Interstitial ----------

    void LoadInterstitial()
    {
        if (interstitial != null)
        {
            interstitial.Destroy();
            interstitial = null;
        }
        InterstitialAd.Load(settings.interstitialId, new AdRequest(), (InterstitialAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                StartCoroutine(RetryLater(LoadInterstitial));
                return;
            }
            interstitial = ad;
        });
    }

    // Вызывается с экрана итогов. next — что делать дальше (загрузить уровень).
    // Реклама не готова, ещё рано или она не показалась — next выполняется сразу, игра не ждёт.
    public void ShowInterstitialThen(Action next)
    {
        bool cooledDown = !interstitialShownBefore || Time.realtimeSinceStartup - lastInterstitialTime >= settings.interstitialCooldownSeconds;
        if (!cooledDown || interstitial == null || !interstitial.CanShowAd() || adOnScreen)
        {
            next();
            return;
        }

        afterInterstitial = next;
        interstitial.OnAdFullScreenContentClosed += InterstitialFinished;
        interstitial.OnAdFullScreenContentFailed += InterstitialFailed;
        BeginAd();
        lastInterstitialTime = Time.realtimeSinceStartup;
        interstitialShownBefore = true;
        interstitial.Show();
    }

    void InterstitialFinished()
    {
        EndAd(false);
        LoadInterstitial();
        RunAfterInterstitial();
    }

    void InterstitialFailed(AdError error)
    {
        EndAd(false);
        LoadInterstitial();
        RunAfterInterstitial();
    }

    void RunAfterInterstitial()
    {
        Action next = afterInterstitial;
        afterInterstitial = null;     // чтобы закрытие и ошибка вместе не вызвали next дважды
        if (next != null) next();
    }

    // ---------- Rewarded ----------

    void LoadRewarded()
    {
        if (rewarded != null)
        {
            rewarded.Destroy();
            rewarded = null;
        }
        RewardedAd.Load(settings.rewardedId, new AdRequest(), (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                StartCoroutine(RetryLater(LoadRewarded));
                return;
            }
            rewarded = ad;
        });
    }

    // Кнопка «+масло» в паузе. onReward вызывается ТОЛЬКО когда пользователь заслужил награду.
    // Если закрыть рекламу раньше времени, колбэк награды не придёт и бонуса не будет.
    public void ShowRewarded(Action onReward)
    {
        if (!RewardedReady) return;

        RewardedAd ad = rewarded;
        ad.OnAdFullScreenContentClosed += RewardedFinished;
        ad.OnAdFullScreenContentFailed += RewardedFailed;
        BeginAd();
        ad.Show(reward => onReward());
    }

    void RewardedFinished()
    {
        EndAd(true);
        LoadRewarded();      // следующая реклама грузится заранее
    }

    void RewardedFailed(AdError error)
    {
        EndAd(true);
        LoadRewarded();
    }

    // ---------- Пауза и звук на время рекламы ----------

    void BeginAd()
    {
        adOnScreen = true;
        savedTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        AudioListener.pause = true;
    }

    // Возвращаем то, что было: в паузе timeScale остаётся 0, на экране итогов тоже.
    // Снапшот микшера мы не трогали, поэтому он правильный сам.
    // restoreAgain: после рекламы в паузе возвращаем время ещё раз в следующем кадре.
    // Заглушка рекламы в редакторе сама ставит timeScale = 1 уже после события закрытия, и пауза бы «слетела».
    void EndAd(bool restoreAgain)
    {
        if (!adOnScreen) return;
        adOnScreen = false;
        AudioListener.pause = false;
        Time.timeScale = savedTimeScale;
        if (restoreAgain) StartCoroutine(RestoreTime(savedTimeScale));
    }

    IEnumerator RestoreTime(float timeScale)
    {
        yield return null;
        if (!adOnScreen) Time.timeScale = timeScale;
    }

    // Ждём настоящее время: при паузе обычный WaitForSeconds не отсчитывался бы
    IEnumerator RetryLater(Action load)
    {
        yield return new WaitForSecondsRealtime(settings.retrySeconds);
        load();
    }
}
