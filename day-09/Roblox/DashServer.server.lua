-- Script в ServerScriptService. Сервер решает, можно ли делать дэш.
local ReplicatedStorage = game:GetService("ReplicatedStorage")
local Players = game:GetService("Players")

local requestDash = ReplicatedStorage:WaitForChild("RequestDash")
local COOLDOWN = 1
local lastDash = {}

local function reject(player, reason)
	warn(("[SERVER] %s: rejected (%s)"):format(player.Name, reason))
	requestDash:FireClient(player, false, reason)
end

requestDash.OnServerEvent:Connect(function(player, ...)
	local character = player.Character
	local humanoid = character and character:FindFirstChildOfClass("Humanoid")
	if not humanoid or humanoid.Health <= 0 then
		return reject(player, "no alive character")
	end
	-- Клиент не должен передавать никаких аргументов
	if select("#", ...) > 0 then
		return reject(player, "unexpected argument")
	end
	if humanoid.FloorMaterial == Enum.Material.Air then
		return reject(player, "not on ground")
	end
	local now = os.clock()
	if now - (lastDash[player.UserId] or -COOLDOWN) < COOLDOWN then
		return reject(player, "cooldown")
	end
	lastDash[player.UserId] = now

	print(("[SERVER] %s (%d): dash approved"):format(player.Name, player.UserId))
	requestDash:FireClient(player, true)
end)

Players.PlayerRemoving:Connect(function(player)
	lastDash[player.UserId] = nil
end)
