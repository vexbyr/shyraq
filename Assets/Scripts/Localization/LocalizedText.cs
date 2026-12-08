using UnityEngine;
using TMPro;

// Вешается на TMP-текст: показывает строку из таблицы по ключу и сам обновляется, когда меняют язык.
// Тексты, которые собираются в коде (очки, время), этот скрипт не нужен: они берут Loc.Get сами.
[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    [SerializeField] string key;

    TMP_Text label;

    void Awake()
    {
        label = GetComponent<TMP_Text>();
    }

    void OnEnable()
    {
        Loc.Changed += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        Loc.Changed -= Refresh;
    }

    void Refresh()
    {
        label.text = Loc.Get(key);
    }
}
