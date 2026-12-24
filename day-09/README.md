# День 9. Сеть и Git

Unreal Engine (лабораторная 3) в мой вариант практики не входит.

## Лабораторная 1. Roblox: RemoteEvent с проверкой на сервере

Код находится в папке [Roblox](Roblox/).

Клиент отправляет запрос на дэш клавишей Q. Сервер проверяет персонажа, здоровье, положение на земле и кулдаун. Клавиша G отправляет поддельный аргумент для проверки серверной валидации.

![Roblox Output](screenshots/roblox.png)

## Лабораторная 2. Godot: два игрока по локальной сети

Проект находится в папке [Godot](Godot/). Используется Godot 4.5 и GDScript.

- `network_manager.gd` — создание сервера и подключение клиента через ENet.
- `MultiplayerSpawner` — создание и удаление игроков.
- `MultiplayerSynchronizer` — синхронизация положения игроков.
- RPC — передача прыжка с проверкой отправителя.

Для проверки запускаются две копии игры: одна создаёт сервер, вторая подключается к нему. Порт — 7777.

![Два игрока](screenshots/lan.png)

**Windows-сборка:** [Build09.zip](Godot/Build09/Build09.zip).

## Лабораторная 4. Git

- Создана ветка `feature/network`.
- Изменения в `settings.cfg` привели к конфликту слияния. Конфликт разрешён вручную.
- Настроен `.gitignore`, проверена работа Git LFS.
- Создан и объединён Pull Request: [Feature/network](https://github.com/yotoros/Practice-3k/pull/1).
- Создан тег `v0.9.0`.

![Проверка Git и Git LFS](screenshots/git.png)

![Объединённый Pull Request](screenshots/pr.png)

Для клонирования проекта требуется Git LFS:

```bash
git lfs install
git lfs pull
```
