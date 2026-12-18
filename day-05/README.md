# Day 05 — LibGDX и Kotlin

Учебный проект **CoinQuest**: небольшая 2D-игра «собери все монеты и не попадись врагу», написанная на LibGDX и Kotlin.

## Стек

- Kotlin, JDK 17
- LibGDX 1.14 (backend LWJGL3)
- Gradle (wrapper), IntelliJ IDEA
- Box2D, Scene2D, AssetManager, TextureAtlas

## Управление

| Клавиша | Действие |
| ------- | -------- |
| A / D или ← / → | движение |
| Space | прыжок |
| Esc | пауза |

## Как запустить

Нужен установленный JDK 17. В корне папки проекта:

```
gradlew.bat lwjgl3:run
```

## Структура

- `core/src/main/kotlin/ru/practice/coinquest/` — игровая логика (`CoinQuest`, `Level`, `Player`, `Enemy`, `Hud`, `Assets`, `Constants`, `GameState`)
- `lwjgl3/` — десктопный лаунчер
- `assets/images/` — атлас `game.atlas` / `game.png` (регионы `player_idle`, `enemy`, `coin`)
- `assets/ui/` — стандартный скин LibGDX для Scene2D

## Что применено

- жизненный цикл LibGDX (`create` / `render` / `resize` / `dispose`)
- `SpriteBatch` и `OrthographicCamera`, мир в метрах
- загрузка ресурсов через `AssetManager`, упаковка спрайтов в `TextureAtlas`
- физика Box2D: статические и динамические тела, сенсоры монет, `ContactListener`, фиксированный шаг
- интерфейс Scene2D: HUD со здоровьем и счётом, кнопка паузы, экран победы и поражения
- состояния игры через `sealed interface GameState`

## Статус

Основной прототип работает. В планах: анимации игрока, звук, меню паузы, сборка JAR и пакета Construo.
