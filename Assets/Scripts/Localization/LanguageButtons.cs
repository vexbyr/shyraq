using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Три кнопки языка в окне настроек: ҚАЗ / РУС / ENG. Выбранная подсвечена.
// Button → On Click → LanguageButtons.Choose(0 / 1 / 2). Окно настроек общее для меню и паузы.
public class LanguageButtons : MonoBehaviour
{
    [SerializeField] Button[] buttons;     // по порядку: kk, ru, en
    [SerializeField] Color selectedColor = new Color(1f, 0.85f, 0.4f, 1f);   // вид выбранной кнопки
    [SerializeField] Color normalColor = new Color(1f, 1f, 1f, 0.6f);

    // Порядок кнопок = порядок в SaveData.Languages
    void OnEnable()
    {
        Loc.Changed += Show;
        Show();
    }

    void OnDisable()
    {
        Loc.Changed -= Show;
    }

    public void Choose(int index)
    {
        Loc.SetLanguage(SaveData.Languages[index]);
        Show();
    }

    void Show()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            bool selected = SaveData.Languages[i] == Loc.Code;
            buttons[i].image.color = selected ? selectedColor : normalColor;
            buttons[i].GetComponentInChildren<TMP_Text>().color = selected ? selectedColor : normalColor;
        }
    }
}
