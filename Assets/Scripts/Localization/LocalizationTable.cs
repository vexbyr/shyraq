using System;
using System.Collections.Generic;
using UnityEngine;

// Таблица всех текстов игры: ключ → казахский, русский, английский.
// Лежит в Assets/Resources/Strings.asset (папка Resources — чтобы Loc мог загрузить её по имени).
// Новая строка: добавить элемент в список entries в Inspector и заполнить три языка.
[CreateAssetMenu(fileName = "Strings", menuName = "Shyraq/Localization Table")]
public class LocalizationTable : ScriptableObject
{
    public List<StringEntry> entries = new List<StringEntry>();

    Dictionary<string, StringEntry> lookup;   // быстрый поиск по ключу, строится при первом обращении

    public StringEntry Find(string key)
    {
        if (lookup == null)
        {
            lookup = new Dictionary<string, StringEntry>();
            for (int i = 0; i < entries.Count; i++) lookup[entries[i].key] = entries[i];
        }
        StringEntry entry;
        lookup.TryGetValue(key, out entry);
        return entry;   // null, если ключа нет
    }

    // Список в Inspector могли поменять — при следующем обращении словарь построится заново
    void OnValidate()
    {
        lookup = null;
    }
}

[Serializable]
public class StringEntry
{
    public string key;
    [TextArea(1, 4)] public string kk;
    [TextArea(1, 4)] public string ru;
    [TextArea(1, 4)] public string en;

    // code: "kk", "ru" или "en"
    public string Get(string code)
    {
        if (code == "kk") return kk;
        if (code == "ru") return ru;
        return en;
    }
}
