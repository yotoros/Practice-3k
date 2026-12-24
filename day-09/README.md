# День 9. Сеть и Git

Unreal Engine (лабораторная 3) в мой вариант практики не входит.

## Лабораторная 1. Roblox: RemoteEvent с проверкой на сервере

Код в папке [Roblox](Roblox/). Клиент только просит дэш (Q), сервер проверяет персонажа, здоровье, отсутствие аргументов, положение на земле и кулдаун 1 с для каждого `UserId`. Клавиша G отправляет поддельный аргумент, сервер должен его отклонить.

![Roblox Output](screenshots/roblox.png)

## Лабораторная 2. Godot: два игрока по локальной сети

Проект в папке [Godot](Godot/) (Godot 4.5, GDScript).

- `network_manager.gd`: `host_game()`, `join_game(ip)` на `ENetMultiplayerPeer`; игроков спавнит и удаляет сервер
- `MultiplayerSpawner` и `MultiplayerSynchronizer` (позиция), authority у клиента-владельца
- Прыжок через `@rpc("any_peer", "call_local", "reliable")` с проверкой отправителя

Запуск: в двух копиях игры нажать Host и Join (или первую запустить с аргументом `-- --server`). Движение — стрелки, прыжок — Space. Порт 7777.

![Два игрока](screenshots/lan.png)

## Лабораторная 4. Git

Ветка `feature/network`, конфликт в `Godot/config/settings.cfg`, `.gitignore`, Git LFS для PNG, Pull Request, тег `v0.9.0` и Release со сборкой.

![Конфликт](screenshots/conflict.png)
![check-ignore и LFS](screenshots/git.png)
![Pull Request](screenshots/pr.png)

Для клонирования нужен Git LFS: `git lfs install`, затем `git lfs pull`.
