-- LocalScript в StarterPlayer > StarterPlayerScripts.
-- Q - дэш, G - попытка отправить поддельный аргумент.
local ReplicatedStorage = game:GetService("ReplicatedStorage")
local Players = game:GetService("Players")
local UserInputService = game:GetService("UserInputService")
local SoundService = game:GetService("SoundService")

local requestDash = ReplicatedStorage:WaitForChild("RequestDash")
local player = Players.LocalPlayer

local sound = Instance.new("Sound")
sound.SoundId = "rbxasset://sounds/electronicpingshort.wav"
sound.Parent = SoundService

UserInputService.InputBegan:Connect(function(input, processed)
	if processed then return end
	if input.KeyCode == Enum.KeyCode.Q then
		print("[CLIENT] " .. player.Name .. ": request dash")
		requestDash:FireServer()
	elseif input.KeyCode == Enum.KeyCode.G then
		print("[CLIENT] " .. player.Name .. ": sending fake argument")
		requestDash:FireServer(999999)
	end
end)

requestDash.OnClientEvent:Connect(function(approved, reason)
	if not approved then
		print("[CLIENT] rejected: " .. tostring(reason))
		return
	end
	local character = player.Character
	local root = character and character:FindFirstChild("HumanoidRootPart")
	if not root then return end

	-- Физикой своего персонажа управляет клиент, поэтому рывок делается здесь
	root.AssemblyLinearVelocity = root.CFrame.LookVector * 100
	sound:Play()

	local flash = Instance.new("Highlight")
	flash.FillColor = Color3.fromRGB(80, 200, 255)
	flash.Parent = character
	task.delay(0.2, function() flash:Destroy() end)
	print("[CLIENT] dash done")
end)
