using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Кнопка «Реклама: +50 масла» в окне паузы. Button → On Click → RewardOilButton.OnClick.
// Один раз за прохождение уровня: после получения кнопка выключена до перезапуска уровня
// (сцена загружается заново — скрипт создаётся заново, used снова false).
// Нет рекламы — кнопка выключена и подписана «Реклама загружается…».
public class RewardOilButton : MonoBehaviour
{
    [SerializeField] Button button;
    [SerializeField] TMP_Text label;
    [SerializeField] Lantern lantern;

    bool used;

    // Работает и на паузе (Update не зависит от timeScale): реклама может загрузиться, пока окно открыто
    void Update()
    {
        AdsManager ads = AdsManager.Instance;
        if (used)
        {
            Show(false, Loc.Get("ads.used"));
        }
        else if (ads == null || !ads.RewardedReady)
        {
            Show(false, Loc.Get("ads.loading"));
        }
        else
        {
            Show(true, Loc.Format("ads.reward", Mathf.RoundToInt(ads.RewardOilAmount)));
        }
    }

    void Show(bool canClick, string text)
    {
        button.interactable = canClick;
        label.text = text;
    }

    public void OnClick()
    {
        if (used || AdsManager.Instance == null) return;
        AdsManager.Instance.ShowRewarded(GiveOil);
    }

    // Вызывается из колбэка «награда заслужена»
    void GiveOil()
    {
        used = true;
        lantern.AddOil(AdsManager.Instance.RewardOilAmount);
    }
}
