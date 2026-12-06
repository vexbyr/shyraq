using System;
using UnityEngine;

// Текущий язык и доступ к строкам. Язык хранится в save.json (поле language): "kk", "ru" или "en".
// Все тексты берут строки отсюда: Loc.Get("menu.play").
// Когда язык меняют, срабатывает событие Changed — LocalizedText и окна с текстом из кода перерисовываются.
public static class Loc
{
    public static event Action Changed;

    static LocalizationTable table;   // грузим один раз из Resources/Strings

    // В проекте выключена перезагрузка домена при входе в Play: забываем старое, чтобы не копились подписчики
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Forget()
    {
        table = null;
        Changed = null;
    }

    public static string Code
    {
        get { return SaveSystem.Current.language; }
    }

    // Строка по ключу на текущем языке. Нет ключа или перевода — видно сразу: [ключ]
    public static string Get(string key)
    {
        if (table == null) table = Resources.Load<LocalizationTable>("Strings");

        StringEntry entry = table != null ? table.Find(key) : null;
        if (entry == null)
        {
            Debug.LogWarning("Нет строки в таблице: " + key);
            return "[" + key + "]";
        }

        string text = entry.Get(Code);
        return string.IsNullOrEmpty(text) ? "[" + key + "]" : text;
    }

    // Строка с числом: в таблице "+{0} oil", здесь Loc.Format("ads.reward", 50)
    public static string Format(string key, params object[] args)
    {
        return string.Format(Get(key), args);
    }

    // Кнопки ҚАЗ / РУС / ENG: сменить язык, сохранить, перерисовать все тексты
    public static void SetLanguage(string code)
    {
        if (!SaveData.IsKnownLanguage(code) || code == Code) return;
        SaveSystem.Current.language = code;
        SaveSystem.Save();
        if (Changed != null) Changed();
    }
}
