# Copies ready builds into day-10/builds. Run from the Practice-3k folder.
New-Item -ItemType Directory -Force day-10/builds | Out-Null
$files = @{
  "day-02/Game2Build.zip" = "01-ghost-godot.zip"
  "day-04/DungeonQuest_Build.zip" = "02-dungeonquest-godot.zip"
  "day-05/dist/CoinQuest-winX64.zip" = "03-coinquest-libgdx.zip"
  "day-07/RobloxQuest_Day7/RobloxQuest_Day7.rbxl" = "04-robloxquest.rbxl"
}
foreach ($f in $files.Keys) {
  if (Test-Path $f) { Copy-Item $f "day-10/builds/$($files[$f])" -Force; Write-Host "OK  $($files[$f])" }
  else { Write-Host "NOT FOUND  $f" -ForegroundColor Red }
}
