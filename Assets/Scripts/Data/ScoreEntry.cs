using System;

// Одна запись онлайн-таблицы рекордов (узел shyraq_scores в Firebase Realtime Database).
// Отправляем через JsonUtility, читаем через Newtonsoft (ответ GET — словарь id → запись).
[Serializable]
public class ScoreEntry
{
    public string name;
    public int score;
    public int level;
    public long createdAt;      // Unix-время в миллисекундах
}
