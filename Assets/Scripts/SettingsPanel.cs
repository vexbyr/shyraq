using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

// Окно настроек: ползунки громкости Music и SFX (в меню и в паузе — один и тот же префаб).
// Ползунок (Min Value 0,0001, Max 1) двигается — громкость в микшере ShyraqMixer меняется сразу (в памяти). В файл пишем, когда палец отпустил
// ползунок (EventTrigger → PointerUp → SaveSettings) и когда окно закрывают.
// Рядом с ползунком подпись показывает значение в процентах: "Музыка 20%".
public class SettingsPanel : MonoBehaviour
{
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;
    [SerializeField] TMP_Text musicLabel;
    [SerializeField] TMP_Text sfxLabel;
    [SerializeField] AudioMixer mixer;
    // Что спрятать, пока открыты настройки. В главном меню — логотип и кнопки, в паузе — пусто.
    [SerializeField] GameObject hideWhileOpen;
    [SerializeField] string privacyUrl = "https://vexbyr.github.io/shyraq-privacy/";   // страница политики конфиденциальности

    // Язык сменили, пока окно открыто: подписи с процентами собираются в коде, перерисовываем их
    void OnEnable()
    {
        Loc.Changed += UpdateLabels;
    }

    void OnDisable()
    {
        Loc.Changed -= UpdateLabels;
    }

    public void Open()
    {
        gameObject.SetActive(true);
        if (hideWhileOpen != null) hideWhileOpen.SetActive(false);
        // Показываем сохранённые значения. SetValueWithoutNotify — чтобы не вызвать OnMusicChanged лишний раз
        musicSlider.SetValueWithoutNotify(SaveSystem.Current.musicVolume);
        sfxSlider.SetValueWithoutNotify(SaveSystem.Current.sfxVolume);
        UpdateLabels();
    }

    // Громкость 0..1 → проценты 0..100 в подписях
    void UpdateLabels()
    {
        musicLabel.text = Loc.Get("settings.music") + " " + Mathf.RoundToInt(musicSlider.value * 100) + "%";
        sfxLabel.text = Loc.Get("settings.sfx") + " " + Mathf.RoundToInt(sfxSlider.value * 100) + "%";
    }

    public void Close()
    {
        SaveSettings();
        gameObject.SetActive(false);
        if (hideWhileOpen != null) hideWhileOpen.SetActive(true);
    }

    // Slider → On Value Changed
    public void OnMusicChanged(float value)
    {
        SaveSystem.Current.musicVolume = value;
        AudioVolume.Apply(SaveSystem.Current, mixer);
        UpdateLabels();
    }

    public void OnSfxChanged(float value)
    {
        SaveSystem.Current.sfxVolume = value;
        AudioVolume.Apply(SaveSystem.Current, mixer);
        UpdateLabels();
    }

    // Кнопка Privacy policy: открывает страницу в браузере телефона
    public void OpenPrivacyPolicy()
    {
        Application.OpenURL(privacyUrl);
    }

    // Ползунок отпустили (EventTrigger → PointerUp)
    public void SaveSettings()
    {
        SaveSystem.Save();
    }
}
