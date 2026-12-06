using UnityEngine;

// Настройки рекламы в одном месте: ID блоков и числа. Лежит в Assets/Data/AdSettings.asset.
// ВАЖНО: здесь только ТЕСТОВЫЕ ID, которые Google выдаёт всем для проверки
// (developers.google.com/admob/unity/test-ads). Реальных ID в проекте нет.
// Тестовый App ID (ca-app-pub-3940256099942544~3347511713) записан в Assets > Google Mobile Ads > Settings.
[CreateAssetMenu(fileName = "AdSettings", menuName = "Shyraq/Ad Settings")]
public class AdSettings : ScriptableObject
{
    [Header("Тестовые ID блоков Google (Android)")]
    public string bannerId = "ca-app-pub-3940256099942544/6300978111";
    public string interstitialId = "ca-app-pub-3940256099942544/1033173712";
    public string rewardedId = "ca-app-pub-3940256099942544/5224354917";

    [Header("Правила показа")]
    [Tooltip("Между двумя полноэкранными рекламами проходит не меньше стольких секунд")]
    [Min(0f)] public float interstitialCooldownSeconds = 180f;
    [Tooltip("Сколько масла даёт реклама с наградой")]
    [Min(0f)] public float rewardOilAmount = 50f;
    [Tooltip("Если реклама не загрузилась, через сколько секунд пробуем ещё раз")]
    [Min(1f)] public float retrySeconds = 30f;
}
