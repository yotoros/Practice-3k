# День 10. Итоговый проект и защита

Четыре игры, сделанные за практику на Godot, LibGDX и Roblox.

## Сборки для показа

| Проект | Движок | Сборка | Как запустить |
| ------ | ------ | ------ | ------------- |
| Призрак в подземелье (день 2) | Godot 4.5, C# | [01-ghost-godot.zip](builds/01-ghost-godot.zip) | распаковать целиком, `Day-02.exe` |
| DungeonQuest (дни 3–4) | Godot 4.5, C# | [02-dungeonquest-godot.zip](builds/02-dungeonquest-godot.zip) | распаковать целиком, `DungeonQuest.exe` |
| CoinQuest (день 5) | LibGDX, Kotlin | [03-coinquest-libgdx.zip](builds/03-coinquest-libgdx.zip) | распаковать целиком, `CoinQuest.exe` |
| RobloxQuest (дни 6–7) | Roblox, Luau | [игра в Roblox](https://www.roblox.com/games/110134683797291/RobloxQuest), [файл места](builds/04-robloxquest.rbxl) | открыть ссылку или файл в Roblox Studio |

## Об играх

### Призрак в подземелье
Двигайся, уворачивайся, стреляй и собирай монеты. Есть меню, здоровье, шипы, враги и Game Over.
Управление: WASD, Space/Enter.

![Призрак в подземелье](../day-02/screenshots/game.png)

### DungeonQuest
Уничтожь слизней мечом и выживи. Сундуки лечат, кристаллы усиливают удар, бочки разбиваются.
Управление: WASD, ЛКМ/Space, Esc, R.

![DungeonQuest](screenshots/dungeonquest.png)

### CoinQuest
Платформер на два уровня: собери все монеты и не попадись врагам.
Управление: A/D или стрелки, Space, Esc, R, M.

![CoinQuest](../day-05/screenshot/gamat.png)

### RobloxQuest
Монеты и очки, магазин ускорения, NPC с поиском пути, сохранение через DataStore.
Управление: WASD, мышь, E.

![RobloxQuest](../day-07/screenshots/gameplay.png)

## Технические решения

| Решение | Где смотреть |
| ------- | ------------ |
| Состояния врага (State) | [states](../day-08/Godot/scripts/states/), [EnemyStanding.cs](../day-08/Godot/scripts/EnemyStanding.cs) |
| Object Pool и замер | [BulletPool.cs](../day-08/Godot/scripts/BulletPool.cs), [отчёт дня 8](../day-08/README.md) |
| Сеть на двоих (ENet, RPC) | [network_manager.gd](../day-09/Godot/scripts/network_manager.gd), [player.gd](../day-09/Godot/scripts/player.gd) |
| Физика Box2D | [Level.kt](../day-05/core/src/main/kotlin/ru/practice/coinquest/Level.kt) |
| Git: ветка, конфликт, PR, LFS | [Pull Request #1](https://github.com/yotoros/Practice-3k/pull/1) |

## Чему научился

- Собирать игровой цикл: управление, задача, победа и поражение.
- Применять State, Object Pool и Observer.
- Проверять оптимизацию замерами до и после.
- Не доверять клиенту: в Roblox проверки делает сервер.
- Работать с ветками, конфликтами и сборками.

## Ограничения

- Исходники в `day-02` соответствуют ранней версии; доработанный код прототипа находится в `day-08/Godot`.
- Дэш из дня 9 лежит в `.lua`-файлах и не подключён в сохранённом месте.
- Unreal Engine в мой вариант практики не входил.

## Авторы и материалы

Автор практики: yotoros. При написании кода, графики и документации использовались ИИ-ассистенты Claude и ChatGPT.

- [Журнал задач](journal.md)
- [План защиты](defense.md)
