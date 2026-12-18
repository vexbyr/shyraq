# Шырақ (Shyraq)

2D-платформер для мобильных (landscape) на Unity 6. Девочка **Ару** с фонарём деда идёт через ночную казахскую степь, чтобы вернуть на небо звёзды, которые сорвали семь разбойников **Жеті қарақшы**. Сюжет основан на легенде о Темірқазық (Полярной звезде) и небесных конях Ақбозат и Көкбозат.

- **Жанр:** 2D-платформер с механикой света.
- **Платформа:** мобильные устройства (Android / iOS), только альбомная ориентация. В редакторе можно играть с клавиатуры или геймпада.

Курс Game Development Fundamentals (Narxoz). Автор: Алмасбек.

## Как играть
- Главная механика — **свет фонаря**:
  - **луч** (удерживать, наводится стиком) открывает тайные тропы (они твёрдые только в свете) и замораживает духов;
  - **Жарқыл** (FIRE) — снаряд света;
  - на луч и Жарқыл тратится **масло**; бутылки масла можно подбирать на уровне.
- Цель уровня — собрать все **звёзды**, тогда открываются ворота на следующий уровень.
- У Ару 3 HP, после урона она мигает. Двойной прыжок.
- Уровни: Main Menu → Level 1 «Дала» (степь) → Level 2 «Сай» (ущелье и мазар) → Level 3 «Темірқазық» (босс — вожак Жеті қарақшы) → Win.
- Босс прячется в тени: сначала сними тень лучом, потом бей Жарқылом. Во второй фазе он зовёт малых духов.

## Управление
| Действие | Мобильный (кнопки на экране) | Клавиатура (тест) | Геймпад |
|---|---|---|---|
| Ходьба / наведение луча | стик | A / D, стрелки (W / S — наведение) | левый стик |
| Прыжок (двойной) | JUMP | Space | нижняя кнопка (A / Cross) |
| Луч | LIGHT (удержание) | E / Left Shift | верхняя кнопка (Y / Triangle) |
| Жарқыл | FIRE | J / X | левая кнопка (X / Square) |
| Пауза | кнопка паузы справа вверху | — | — |

Ввод сделан на Input System, раскладка — `Assets/PlayerControls.inputactions`.

## Как открыть проект
1. Установить Unity **6000.6.9f1** (Unity 6) через Unity Hub.
2. Склонировать репозиторий: `git clone https://github.com/vexbyr/shyraq.git`
3. Unity Hub → Add → Add project from disk → выбрать папку проекта.
4. Открыть сцену `Assets/Scenes/MainMenu.unity` (она первая в Build Settings) и нажать Play.

Шаблон проекта — Universal 2D (URP 2D). Для проверки мобильного экрана: Game view → разрешение landscape, например 1920x1080, или Device Simulator.

## Data and saves
Числа баланса и расстановка уровней лежат в ассетах ScriptableObject (`Assets/Data/`), а не в коде. Скрипты только читают ассеты и читают числа в момент использования, поэтому правку ассета во время Play видно сразу. Ассет при этом нельзя менять из кода: текущее HP, масло и таймеры хранятся в самих объектах.

### Ассеты данных
| Ассет | Класс | Что задаёт |
|---|---|---|
| `Data/Stats/Player_Stats` | `PlayerStats` | Бег, прыжок, число прыжков, HP, неуязвимость, отскок от удара, максимум и расход масла, Жарқыл (цена, урон, скорость, время жизни, пауза) |
| `Data/Stats/Wolf_Stats` | `ShadowWolfStats` | HP, урон, патруль, зрение, угол обзора, погоня, дальность замаха, замах, укус, отдых |
| `Data/Stats/Albasty_Stats` | `AlbastyStats` | HP, урон снаряда, зрение, прицел, перезарядка, скорость и время жизни снаряда |
| `Data/Stats/Bura_Stats` | `BuraStats` | HP, урон, зрение, допуск по высоте, замах, скорость и длина разбега, оглушение |
| `Data/Stats/Boss_Stats` | `BossStats` | HP, урон аркана, патруль в тени, проявление после луча, порог фазы 2, паузы между бросками в фазе 1 и 2, длина аркана, призыв духов |
| `Data/Stats/Spirit_Stats` | `EnemyStats` | HP, скорость и урон духа и малого духа |
| `Data/Stats/Item_Values` | `ItemValues` | Масло из бутылочки и из малого духа, возрождение бутылочки на арене, урон шипов, сколько держится тайная тропа |
| `Data/Stats/Score_Settings` | `ScoreSettings` | Очки за звезду, бонус за время, сколько бонуса теряется за секунду сверх целевого времени |
| `Data/Levels/Level_01..03` | `LevelData` | Номер, название, сцена, следующий уровень, сколько звёзд нужно для ворот, масло на старте, целевое время, точка старта Ару, враги (префаб, позиция, маршрут) и предметы (звёзды, масло) |

`EnemyStats` содержит общие числа врагов. `ShadowWolfStats`, `AlbastyStats`, `BuraStats` и `BossStats` — его наследники и добавляют только свои числа.

Геометрия уровня (земля, платформы, тайные тропы, ворота, шипы, лодка) остаётся в сценах. Врагов, звёзды и масло создаёт `LevelLoader`: это один скрипт, одинаковый во всех трёх сценах. Уровень выбирается в меню и передаётся через `GameSession.CurrentLevel`. Если сцену уровня запустить прямо в редакторе, берётся её собственный `LevelData`.

### Очки
`очки = звёзды × 100 + бонус за время`. Бонус равен 500, если уровень пройден не дольше целевого времени (`parTimeSeconds`: 90 / 150 / 180 с). За каждую лишнюю секунду бонус уменьшается на 5, но не ниже 0. Все множители лежат в `Score_Settings`.

### Файл save.json
Сохранение — JSON-файл (`JsonUtility`) в `Application.persistentDataPath`:
- Windows (редактор): `%USERPROFILE%\AppData\LocalLow\vexbyr\Shyraq\save.json` (до A14 папка называлась `DefaultCompany`: после смены Company Name на `vexbyr` редактор читает новую папку, старый файл можно скопировать вручную)
- Android: `/storage/emulated/0/Android/data/com.vexbyr.shyraq/files/save.json`

```json
{
    "version": 1,
    "unlockedLevels": [1, 2],
    "levelRecords": [
        { "levelNumber": 1, "bestStars": 6, "bestScore": 1100, "bestTimeSeconds": 74.5 }
    ],
    "totalBestScore": 1100,
    "musicVolume": 0.8,
    "sfxVolume": 0.8,
    "showFps": false,
    "effectsOn": true,
    "language": "ru"
}
```

| Поле | Значение |
|---|---|
| `version` | Версия формата. Если версия незнакомая, начинается новая игра |
| `unlockedLevels` | Открытые уровни. Уровень 1 открыт всегда |
| `levelRecords` | Лучший результат каждого пройденного уровня: звёзды, очки, время в секундах |
| `totalBestScore` | Сумма лучших очков (при загрузке пересчитывается) |
| `language` | Язык: `kk`, `ru` или `en`. Нет поля (старый файл) или язык незнакомый — по умолчанию `ru`, если язык системы русский, иначе `en` |
| `musicVolume`, `sfxVolume` | Громкость 0..1. Пока звука в игре нет, обе применяются через `AudioListener.volume` (среднее двух). Раздельная громкость через AudioMixer появится в A12 |

Новая игра (значения по умолчанию задаются в одном месте — конструкторе `SaveData`): открыт только уровень 1, рекордов нет, громкость 0,8.

Безопасная загрузка (`SaveSystem`):
- файла нет — новая игра;
- файл пустой, не JSON или читается с ошибкой — предупреждение в Console, копия плохого файла в `save_broken.json`, новая игра. Игра не падает;
- файл читается, но данные неправильные — они исправляются: номера уровней вне 1..3 удаляются, уровень 1 открывается, громкость обрезается до 0..1, сумма очков пересчитывается.

Запись идёт сначала в `save.tmp`, потом этот файл заменяет `save.json`. Если запись прервётся, старое сохранение останется целым.

### Когда игра сохраняет
- уровень пройден (ворота или победа над боссом): обновляется рекорд и открывается следующий уровень;
- настройки: палец отпустил ползунок Music или SFX, и при закрытии окна Settings (в главном меню и в паузе);
- игру свернули (`OnApplicationPause(true)`) или закрыли (`OnApplicationQuit`).

Прогресс внутри незаконченного уровня (собранные звёзды, позиция, масло) **не сохраняется**: после выхода уровень начинается заново.

### Меню
- **Play** открывает выбор уровня. Открытые уровни показывают лучшие звёзды и очки. Закрытые кнопки тусклые, не нажимаются и подписаны «Locked».
- В конце уровня показывается экран итогов: звёзды, время, очки, «New best!» при новом рекорде, кнопки **Next level** и **Level select**. После босса — экран Win, как раньше.
- **Settings** (главное меню и окно паузы) — ползунки музыки и звуков, три кнопки языка (ҚАЗ / РУС / ENG), «Эффекты», «Счётчик FPS» и кнопка «Политика конфиденциальности».

### Как сбросить прогресс
- В игре: Play → **Reset Progress** → «Reset all progress? Settings are kept.» → **Yes**. Открытые уровни и рекорды сбрасываются, громкость остаётся.
- В редакторе: меню **Shyraq → Delete Save File** удаляет `save.json`, **Shyraq → Open Save Folder** открывает папку сохранения.

## Localization
Игра на трёх языках: казахский, русский, английский. Язык выбирается в Settings (кнопки ҚАЗ / РУС / ENG), меняется сразу и хранится в `save.json` (поле `language`).

Как устроено (без пакета Unity Localization):
- `Assets/Resources/Strings.asset` — таблица строк (`LocalizationTable`): ключ → kk, ru, en. Открыть в Inspector и править.
- `Loc` — статический класс: `Loc.Get("ключ")`, `Loc.Format("ключ", число)`, `Loc.SetLanguage("kk")`, событие `Loc.Changed`.
- `LocalizedText` — вешается на любой TMP-текст, в `key` пишется ключ. Текст сам обновляется при смене языка.
- Тексты, собранные в коде (очки, время, подписи кнопок уровней), берут строки через `Loc.Get`.
- Шрифт: LiberationSans (SIL OFL). TMP-атлас `LiberationSans SDF` пересобран: латиница, кириллица U+0400–04FF (в ней казахские ә ғ қ ң ө ұ ү һ і), цифры и знаки, 456 символов, 2048x2048.

Как добавить строку: 1) открыть `Strings.asset`, в списке Entries добавить элемент, заполнить key, kk, ru, en; 2) на TMP-тексте добавить компонент `LocalizedText` и вписать ключ (или в коде вызвать `Loc.Get`). Все строки таблицей: `KOK_notes/a14_translations.md`.

## Ads
Реклама Google AdMob, плагин Google Mobile Ads for Unity 11.7.0 (официальный релиз `googleads/googleads-mobile-unity`). В проекте **только тестовые ID Google** ([developers.google.com/admob/unity/test-ads](https://developers.google.com/admob/unity/test-ads)); реальных ID нет.

| Что | Тестовый ID |
|---|---|
| App ID (Android), в Assets → Google Mobile Ads → Settings | `ca-app-pub-3940256099942544~3347511713` |
| Banner | `ca-app-pub-3940256099942544/6300978111` |
| Interstitial | `ca-app-pub-3940256099942544/1033173712` |
| Rewarded | `ca-app-pub-3940256099942544/5224354917` |

ID блоков и числа лежат в одном месте: `Assets/Data/AdSettings.asset`. `AdsManager` — один объект на игру (стоит в MainMenu, живёт между сценами), события рекламы приходят в главном потоке (`MobileAds.RaiseAdEventsOnUnityMainThread = true`).

Правила показа:
- **Banner** — только в главном меню (и в выборе уровня, и в настройках из меню), внизу. Кнопки поднимаются над ним (`SafeArea` учитывает высоту баннера). На уровнях, в паузе и на итогах баннера нет.
- **Interstitial** — только между уровнями: на экране итогов при нажатии Next level или Level select. Не чаще раза в 180 секунд (`interstitialCooldownSeconds`). Не после смерти и не во время игры. Реклама не загрузилась или закрылась — игра идёт дальше.
- **Rewarded** — кнопка «Реклама: +50 масла» в окне паузы, один раз за прохождение уровня (до перезапуска уровня). Масло выдаётся только в колбэке «награда заслужена», не при закрытии рекламы. Рекламы нет — кнопка неактивна и подписана «Реклама загружается…».
- На время показа игра на паузе (`timeScale = 0`) и звук выключен (`AudioListener.pause`); после рекламы всё возвращается.

Android-зависимости (play-services-ads и др.) прописаны в `Assets/Plugins/Android/mainTemplate.gradle` (Custom Main Gradle Template) и `gradleTemplate.properties`, поэтому `.aar` и `.jar` из Maven в репозиторий не попадают. В репозитории только собственный `googlemobileads-unity.aar` плагина. Папки плагина помечены в `.gitattributes` как `linguist-vendored`. Пакет External Dependency Manager плагин ставит в `Packages/manifest.json` на компьютере (этот файл у меня локальный и в репозиторий не идёт).

Политика конфиденциальности: https://vexbyr.github.io/shyraq-privacy/ (кнопка в Settings открывает её).

## Build
- Android, **IL2CPP**, только **ARM64**, Build App Bundle (Google Play), Package Name `com.vexbyr.shyraq`, Version `1.0.0`, Bundle Version Code `1`, Minimum API 26, Target API 36 (Android 16: этого требует Google Play для новых приложений с 31.08.2026), Company Name `vexbyr`.
- Иконка: `AppIcon_512` (адаптивная: фон и передний слой сделаны из неё: `AppIcon_adaptive_bg` / `AppIcon_adaptive_fg`).
- Тестовый APK: File → Build Profiles → Android → снять Build App Bundle → Build, файл сохранить в `KOK_builds/` (папка в `.gitignore`).
- **Подписанный AAB:** keystore создаётся в Unity (Project Settings → Player → Publishing Settings → Keystore Manager) и хранится **вне папки проекта**, например `C:\Users\sabri\Downloads\almasDOWNLOADS\Unity\KOK_keys\shyraq-release.keystore`. Пароль и alias записываются в менеджер паролей, **не в файлы проекта**. В `.gitignore`: `*.keystore`, `*.jks`, `KOK_keys/`. Потом: Custom Keystore → выбрать файл → ввести пароль → включить Build App Bundle → Build.
- Сборки и кэш (`KOK_builds/`, `Library/`, `Build/`) в репозиторий не попадают.

## Object pooling
Пулы сделаны на `UnityEngine.Pool.ObjectPool`: так не создаются и не удаляются объекты на каждый выстрел и каждую вспышку (меньше работы сборщика мусора и просадок кадров):
- **Жарқыл:** `Lantern` создаёт пул снарядов `Flash` (6 в начале уровня, максимум 20). Выстрел берёт снаряд из пула, попадание или конец времени жизни возвращает его.
- **Частицы:** `Fx.Spawn(prefab, position)` берёт эффект из `FxPool` (на объекте GameController, по одному пулу на каждый префаб эффекта). `PooledFx` перезапускает частицы и сам возвращает объект в пул, когда все частицы кончились.
- Пулы лежат в полях объектов сцены (не `static`): исчезают вместе со сценой.

## Онлайн-рекорды

Таблица рекордов хранится в Firebase Realtime Database и работает через REST API (`UnityWebRequest`, без Firebase SDK).

- **Отправка:** после прохождения уровня `LevelResults.Show` запускает `ScoreApi.PostScore`, а та делает `POST {base}/shyraq_scores.json` с телом `{name, score, level, createdAt}` (JSON через `JsonUtility`).
- **Имя игрока:** поле ввода в правом верхнем углу главного меню. Имя сохраняется в `save.json` (поле `playerName`).
- **Экран «Рекорды»:** кнопка в главном меню. Он делает `GET {base}/shyraq_scores.json?orderBy=%22score%22&limitToLast=20`. Firebase отвечает словарём `id → запись`, `JsonUtility` словари не читает, поэтому ответ разбирает Newtonsoft (`JObject`, пакет `com.unity.nuget.newtonsoft-json`). Поле `score` читается безопасно (число, дробь или строка, иначе 0), список сортируется по убыванию очков.
- **Состояния:** спиннер «Загрузка...» → список, либо «Нет соединения с интернетом» и кнопка «Повторить». Таймаут запроса 10 с. Без сети игра не падает: ошибка запроса и плохой JSON (`try/catch`) приводят к экрану ошибки.
- **Сборка из командной строки:** `Unity.exe -batchmode -quit -projectPath . -executeMethod BuildScript.BuildAndroid` → `Builds/Shyraq.apk`.

### Пункт рубрики → файл

| Пункт рубрики | Файл |
|---|---|
| Сеть / REST API (GET, POST, таймаут, обработка ошибок) | `Assets/Scripts/Network/ScoreApi.cs` |
| Парсинг JSON-ответа (Newtonsoft, словарь) | `Assets/Scripts/Network/ScoreApi.cs` (`Parse`) |
| Модель данных сети | `Assets/Scripts/Data/ScoreEntry.cs` |
| UI состояний: загрузка / список / ошибка + «Повторить» | `Assets/Scripts/Network/RecordsScreen.cs` |
| Отправка рекорда после уровня | `Assets/Scripts/LevelResults.cs` |
| Сохранение прогресса (JSON, persistentDataPath) | `Assets/Scripts/Save/SaveSystem.cs`, `Assets/Scripts/Save/SaveData.cs` |
| Сохранение при сворачивании | `Assets/Scripts/Save/SaveOnPause.cs` |
| Настройки (громкость, AudioMixer) | `Assets/Scripts/Save/AudioVolume.cs`, `Assets/Scripts/SettingsPanel.cs` |
| ScriptableObject-данные | `Assets/Scripts/Data/*.cs` |
| Локализация | `Assets/Scripts/Localization/Loc.cs` |
| Реклама | `Assets/Scripts/Ads/AdsManager.cs` |
| Object pooling | `Assets/Scripts/FxPool.cs` |
| Сборка APK | `Assets/Scripts/Editor/BuildScript.cs` |

## Assets and licenses
**Арт.** Весь арт сделан для этого проекта: спрайты героини, босса, врагов A10 и духов сгенерированы в [PixelLab](https://pixellab.ai) и доработаны скриптами Python + Pillow, остальное нарисовано своим кодом на Python + Pillow. PixelLab: пробный тариф, использование по [Terms of Service](https://pixellab.ai/termsofservice).

| Что | Файлы | Источник | Доработка |
|---|---|---|---|
| Ару: idle, ходьба, прыжок, падение, урон, поза с фонарём | `Assets/Art/Hero/Aru_*`, `Aru_sheet.png` | PixelLab (Create Image Pro, animate_image_pixminimax, edit_image_pixen) | Pillow: только сдвиг, нарезка, сборка листа; пиксели не перерисовывались |
| Босс: idle, замах, бросок аркана | `Assets/Art/Boss/Boss_idle_0..1`, `Boss_attack_0..1` | PixelLab: дизайн — create_image_pixen, кадры — animate_image_pixminimax (один клип, 8 кадров) | Pillow: перекраска палитры, контур как у Ару, сдвиг ступнями вниз, 1 px ауры замаха |
| Босс: урон, тень, вторая фаза | `Assets/Art/Boss/Boss_hurt_0`, `Boss_shadow`, `Boss_phase2` | Перекраска `Boss_idle_0` скриптом Pillow | Урон и тень — только цвет; фаза 2 — красные глаза и звёзды, осколки-звёзды вокруг (Pillow) |
| Көлеңке-қасқыр: обычный, замах, укус, заморожен | `Assets/Art/Enemies/ShadowWolf_*` | PixelLab: дизайн — create_image_pixen, замах и укус — animate_image_pixminimax | Pillow: перекраска, контур как у Ару, аура замаха, сдвиг; заморозка — перекраска обычного кадра |
| Албасты: обычная, прицел, заморожена | `Assets/Art/Enemies/Albasty_*` | PixelLab: дизайн — create_image_pixen, прицел — animate_image_pixminimax | Pillow: перекраска глаз и свечения, аура прицела; заморозка — перекраска обычного кадра |
| Қара бура: обычный, подготовка, разбег, оглушён, заморожен | `Assets/Art/Enemies/Bura_*` | PixelLab: дизайн — create_image_pixen, подготовка и разбег — animate_image_pixminimax | Pillow: перекраска глаза, аура, полосы скорости; оглушён и заморожен — Pillow поверх обычного кадра |
| Снаряд Албасты (2 кадра) | `Assets/Art/Enemies/AlbastyProjectile_0..1` | Свой код Python + Pillow, без генеративных моделей | — |
| Духи: обычный, малый, заморожены | `Assets/Art/Enemies/Spirit_normal`, `Spirit_frozen`, `Spirit_small`, `Spirit_small_frozen` | PixelLab: дух — create_image_pixen, малый дух — edit_image_pixen (перерисован в 32x32) | Pillow: полупрозрачный низ, багровая палитра малого духа, заморозка — перекраска |
| Иконка приложения | `Assets/Art/UI/AppIcon_512` | Свой код Python + Pillow; фигура Ару — кадр `Aru_aim_0` (PixelLab) | — |
| Слои адаптивной иконки | `Assets/Art/UI/AppIcon_adaptive_bg`, `AppIcon_adaptive_fg` | Из `AppIcon_512` скриптом Pillow, без новых генераций | Фон — градиент из цветов краёв иконки, передний слой — иконка в 66% холста |
| Тайлы всех уровней, фоны, декор (юрта, балбал, кулпытас, мазар, кол Темірқазық, кони) | `Assets/Art/Tiles`, `Backgrounds`, `Props` | Свой код Python + Pillow, без генеративных моделей | — |
| Звёзды, масло, ворота, луч, Жарқыл, эффекты | `Assets/Art/Props`, `Light`, `FX` | Свой код Python + Pillow, без генеративных моделей | — |
| Частицы A13: искра, блик звезды, пыль, уголёк, свечение | `Assets/Art/FX/spark`, `star_sparkle`, `star_sparkle_16`, `dust`, `ember`, `glow` | Свой код Python + Pillow, без генеративных моделей | Цвета из палитры игры |
| UI: кнопки, стик, полоски масла и HP босса, панель паузы, логотип, свой пиксельный шрифт 5x7 | `Assets/Art/UI` | Свой код Python + Pillow, без генеративных моделей | — |
| Общий стилевой проход врагов, духов и босса | `Assets/Art/Enemies`, `Assets/Art/Boss` | Скрипт Pillow | Контур как у Ару, одна палитра на персонажа (median cut, без дизеринга) |
| Лодка Level2 | `Assets/Art/Props/Boat` | Свой код Python + Pillow, без генеративных моделей (PixelLab не использовался) | — |
| Вода реки Level2 (2 кадра) | `Assets/Art/Tiles/River_Water`, `River_Water_1` | Свой код Python + Pillow, без генеративных моделей | Второй кадр — тот же рисунок, сдвинутый по кругу на 16 px |
| Шипы | `Assets/Art/Props/Thorn` | Свой код Python + Pillow, без генеративных моделей | Трава из палитры `Ground_top` |
| Greybox: физический материал `NoFriction` (на Ару) и старые спрайты-заглушки | `Assets/Greybox/` | Созданы в проекте (см. `AI_LOG.txt`) | Заглушки в игре больше не используются (кроме `Square` — красная подсветка зоны аркана босса); папка оставлена из-за физического материала |
| `circle.png`, `square.png` | `Assets/Art/` | Из шаблона Unity (Universal 2D), мной не менялись | — |

- Для эскизов Ару в PixelLab использовался референс `Assets/Art/Reference/Aru_reference.png` (в репозиторий не входит, папка в `.gitignore`). Референс сгенерирован в Gemini c ChatGPT и использован только как ориентир при создании эскизов, в игре его нет.
- Папка Assets/TextMesh Pro импортирована из Unity (Import TMP Essentials), шейдеры оттуда не мои.

**Шрифт.** LiberationSans из TextMesh Pro Essentials, лицензия SIL OFL 1.1 (`Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt`).

**Музыка и звуки.** См. раздел [Audio](#audio).

## Audio
**Как устроен звук.** Микшер `Assets/Audio/ShyraqMixer.mixer`: Master → Music → MusicPlay и Master → SFX. Громкость Music и SFX в настройках — параметры `MusicVol` и `SfxVol` (ползунок 0,0001..1, в микшер идёт `Log10(v) * 20` дБ), сохраняются в `save.json`. На паузе снапшот Paused (музыка −10 дБ и Lowpass 800 Гц), после паузы — Normal. Музыку играет `MusicPlayer` (сцена MainMenu, живёт между сценами): меню и Win — `music_menu`, уровни — `music_level`, переход 1 с; на следующем уровне и после перезапуска трек не начинается заново. Звуки играет `SfxPlayer`: случайный клип из списка и высота 0,92..1,08.

**Звуки:** ElevenLabs Sound Effects (тариф Free, 25.11.2026), обработаны скриптом Python: моно, обрезка, фейды, пик −1 dBFS, WAV 24 кГц. **Sound effects: ElevenLabs (elevenlabs.io).** На бесплатном тарифе — только некоммерческое использование, учебный проект подходит. **Музыка:** ElevenLabs Music v2.5 через Higgsfield (тариф Ultra, 25.11.2026), по 30 с, MP3. **Music: ElevenLabs Music via Higgsfield (higgsfield.ai).**

| Файл (`Assets/Audio/`) | Для чего | Источник | Лицензия |
|---|---|---|---|
| `SFX/jump_01.wav, jump_02.wav, jump_03.wav` | Прыжок Ару (случайный из трёх) | [ElevenLabs](https://elevenlabs.io) Sound Effects, generated from my text prompt | ElevenLabs Free plan: non-commercial use only ([Terms of Use](https://elevenlabs.io/terms-of-use) §1(c)); credited anyway |
| `SFX/hit_01.wav, hit_02.wav` | Урон по Ару (без вскрика) | [ElevenLabs](https://elevenlabs.io) Sound Effects, generated from my text prompt | ElevenLabs Free plan: non-commercial use only ([Terms of Use](https://elevenlabs.io/terms-of-use) §1(c)); credited anyway |
| `SFX/pickup_star_01.wav … pickup_star_03.wav` | Звезда собрана | [ElevenLabs](https://elevenlabs.io) Sound Effects, generated from my text prompt | ElevenLabs Free plan: non-commercial use only ([Terms of Use](https://elevenlabs.io/terms-of-use) §1(c)); credited anyway |
| `SFX/windup_wolf.wav` | Замах Көлеңке-қасқыр | [ElevenLabs](https://elevenlabs.io) Sound Effects, generated from my text prompt | ElevenLabs Free plan: non-commercial use only ([Terms of Use](https://elevenlabs.io/terms-of-use) §1(c)); credited anyway |
| `SFX/windup_albasty.wav` | Прицел Албасты | [ElevenLabs](https://elevenlabs.io) Sound Effects, generated from my text prompt | ElevenLabs Free plan: non-commercial use only ([Terms of Use](https://elevenlabs.io/terms-of-use) §1(c)); credited anyway |
| `SFX/windup_bura.wav` | Замах Қара бура | [ElevenLabs](https://elevenlabs.io) Sound Effects, generated from my text prompt | ElevenLabs Free plan: non-commercial use only ([Terms of Use](https://elevenlabs.io/terms-of-use) §1(c)); credited anyway |
| `SFX/windup_boss.wav` | Замах аркана босса | [ElevenLabs](https://elevenlabs.io) Sound Effects, generated from my text prompt | ElevenLabs Free plan: non-commercial use only ([Terms of Use](https://elevenlabs.io/terms-of-use) §1(c)); credited anyway |
| `SFX/windup_spirit.wav` | Не используется: дух не замахивается, кусает касанием | [ElevenLabs](https://elevenlabs.io) Sound Effects, generated from my text prompt | ElevenLabs Free plan: non-commercial use only ([Terms of Use](https://elevenlabs.io/terms-of-use) §1(c)); credited anyway |
| `SFX/death_bruh.mp3` | Смерть Ару — «bruh» (без изменения высоты) | own voice recording by Almasbek | own work, CC0 |
| `SFX/win.wav` | Уровень пройден, босс побеждён | [ElevenLabs](https://elevenlabs.io) Sound Effects, generated from my text prompt | ElevenLabs Free plan: non-commercial use only ([Terms of Use](https://elevenlabs.io/terms-of-use) §1(c)); credited anyway |
| `SFX/ui_click.wav` | Нажатие любой кнопки | [ElevenLabs](https://elevenlabs.io) Sound Effects, generated from my text prompt | ElevenLabs Free plan: non-commercial use only ([Terms of Use](https://elevenlabs.io/terms-of-use) §1(c)); credited anyway |
| `SFX/beam_glow.wav` | Луч фонаря включился | [ElevenLabs](https://elevenlabs.io) Sound Effects, generated from my text prompt | ElevenLabs Free plan: non-commercial use only ([Terms of Use](https://elevenlabs.io/terms-of-use) §1(c)); credited anyway |
| `SFX/zharqyl_flash.wav` | Выстрел Жарқылом | [ElevenLabs](https://elevenlabs.io) Sound Effects, generated from my text prompt | ElevenLabs Free plan: non-commercial use only ([Terms of Use](https://elevenlabs.io/terms-of-use) §1(c)); credited anyway |
| `SFX/beam_attack.wav` | Жарқыл попал во врага, враг ещё жив | [ElevenLabs](https://elevenlabs.io) Sound Effects, generated from my text prompt | ElevenLabs Free plan: non-commercial use only ([Terms of Use](https://elevenlabs.io/terms-of-use) §1(c)); credited anyway |
| `SFX/enemy_dispel.wav` | Враг побеждён Жарқылом и растворился | [ElevenLabs](https://elevenlabs.io) Sound Effects, generated from my text prompt | ElevenLabs Free plan: non-commercial use only ([Terms of Use](https://elevenlabs.io/terms-of-use) §1(c)); credited anyway |
| `SFX/platform_appear.wav` | Тайная тропа появилась в свете | [ElevenLabs](https://elevenlabs.io) Sound Effects, generated from my text prompt | ElevenLabs Free plan: non-commercial use only ([Terms of Use](https://elevenlabs.io/terms-of-use) §1(c)); credited anyway |
| `SFX/oil_pickup.wav` | Масло подобрано | [ElevenLabs](https://elevenlabs.io) Sound Effects, generated from my text prompt | ElevenLabs Free plan: non-commercial use only ([Terms of Use](https://elevenlabs.io/terms-of-use) §1(c)); credited anyway |
| `SFX/boss_lasso_snap.wav` | Босс бросил аркан | [ElevenLabs](https://elevenlabs.io) Sound Effects, generated from my text prompt | ElevenLabs Free plan: non-commercial use only ([Terms of Use](https://elevenlabs.io/terms-of-use) §1(c)); credited anyway |
| `Music/music_menu.mp3` | Музыка меню и экрана Win (петля) | ElevenLabs Music v2.5 via Higgsfield (higgsfield.ai), generated from my text prompt | Higgsfield Terms of Use §4.4: no ownership claimed, commercial use not restricted; credited anyway |
| `Music/music_level.mp3` | Музыка уровней (петля) | ElevenLabs Music v2.5 via Higgsfield (higgsfield.ai), generated from my text prompt | Higgsfield Terms of Use §4.4: no ownership claimed, commercial use not restricted; credited anyway |

## Процесс разработки с ИИ-ассистентом
Каждая сессия записана в [`AI_LOG.txt`](AI_LOG.txt): что я просил, что сделал ИИ, что проверено и что поправлено.
