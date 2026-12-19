# Day 05 — LibGDX и Kotlin

Учебный проект **CoinQuest**: 2D-платформер на LibGDX и Kotlin. Нужно собрать все монеты на уровне, прыгать по платформам и не попасться врагам. В игре два уровня.

![CoinQuest](screenshot/gamat.png)

## Стек

- Kotlin, JDK 17
- LibGDX 1.14 (backend LWJGL3)
- Gradle (wrapper), IntelliJ IDEA
- Box2D, Scene2D, AssetManager, TextureAtlas

## Управление

| Клавиша | Действие |
| ------- | -------- |
| A / D или ← / → | движение |
| Space / W / ↑ | прыжок (чем дольше держишь, тем выше) |
| Esc / P | пауза |
| R | перезапуск уровня |
| M | музыка вкл/выкл |

## Возможности

- два уровня: «Green Hills» и «Broken Bridges» (с ямами)
- анимации призрака (стоит, бежит, прыгает), врага и монет
- прыжок на врага убивает его, удар врага отбрасывает игрока
- HUD: здоровье с цветной полоской, счётчик монет, название уровня
- меню паузы, экраны победы и поражения
- параллакс-фон (небо, облака, холмы), звуковые эффекты и музыка

## Как запустить

Нужен установленный JDK 17. В корне папки проекта:

```
gradlew.bat lwjgl3:run
```

Сборка исполняемого JAR:

```
gradlew.bat lwjgl3:jar
```

Готовый файл появится в `lwjgl3/build/libs/`.

## Видео и готовые сборки

- [Видео с игрой](GameDemo/demo.mp4)
- [CoinQuest-winX64.zip](dist/CoinQuest-winX64.zip): распаковать и запустить `CoinQuest.exe`, Java не нужна
- [CoinQuest-1.0.0.jar](dist/CoinQuest-1.0.0.jar): запуск командой `java -jar CoinQuest-1.0.0.jar` (нужна Java 17+)

## Структура

- `core/src/main/kotlin/ru/practice/coinquest/` — игровая логика
  - `CoinQuest.kt` — главный класс, цикл игры, ввод, переключение уровней
  - `Level.kt` — мир Box2D, столкновения, отрисовка карты и фона
  - `LevelData.kt` — описание уровней (земля, платформы, монеты, враги)
  - `Player.kt`, `Enemy.kt` — персонажи и их анимации
  - `Hud.kt` — интерфейс Scene2D
  - `Assets.kt` — загрузка ресурсов через `AssetManager`
  - `Constants.kt`, `GameState.kt`
- `lwjgl3/` — десктопный лаунчер
- `assets/images/` — атлас `game.atlas` / `game.png`
- `assets/sounds/`, `assets/music/` — звуки и музыка
- `assets/ui/` — стандартный скин LibGDX для Scene2D

## Что применено

- жизненный цикл LibGDX (`create` / `render` / `resize` / `dispose`)
- `SpriteBatch`, `OrthographicCamera` и `FitViewport`, мир в метрах
- загрузка ресурсов через `AssetManager`, `TextureAtlas`, `Animation`
- физика Box2D: статические и динамические тела, сенсоры (монеты и датчик земли), `ContactListener`, фиксированный шаг
- интерфейс Scene2D: HUD, кнопки, оверлеи паузы и результата
- состояния игры через `sealed interface GameState`
- данные уровней отделены от логики (`LevelData`)
