package ru.practice.coinquest

import com.badlogic.gdx.ApplicationAdapter
import com.badlogic.gdx.Gdx
import com.badlogic.gdx.Input
import com.badlogic.gdx.InputAdapter
import com.badlogic.gdx.InputMultiplexer
import com.badlogic.gdx.graphics.OrthographicCamera
import com.badlogic.gdx.graphics.g2d.SpriteBatch
import com.badlogic.gdx.physics.box2d.Box2D
import com.badlogic.gdx.scenes.scene2d.Stage
import com.badlogic.gdx.utils.ScreenUtils
import com.badlogic.gdx.utils.viewport.FitViewport
import com.badlogic.gdx.utils.viewport.ScreenViewport

class CoinQuest : ApplicationAdapter() {
    private lateinit var batch: SpriteBatch
    private lateinit var camera: OrthographicCamera
    private lateinit var worldViewport: FitViewport
    private lateinit var assets: Assets
    private lateinit var level: Level
    private lateinit var stage: Stage
    private lateinit var hud: Hud

    private var levelIndex = 0
    private var paused = false
    private var jumpPressed = false

    private val input = object : InputAdapter() {
        override fun keyDown(keycode: Int): Boolean {
            when (keycode) {
                Input.Keys.ESCAPE, Input.Keys.P -> {
                    togglePause()
                    return true
                }
                Input.Keys.SPACE, Input.Keys.W, Input.Keys.UP -> {
                    jumpPressed = true
                    return true
                }
                Input.Keys.R -> {
                    startLevel(levelIndex)
                    return true
                }
                Input.Keys.M -> {
                    toggleMusic()
                    return true
                }
            }
            return false
        }
    }

    override fun create() {
        batch = SpriteBatch()
        camera = OrthographicCamera().apply {
            setToOrtho(false, Constants.WORLD_WIDTH, Constants.WORLD_HEIGHT)
            update()
        }
        worldViewport = FitViewport(Constants.WORLD_WIDTH, Constants.WORLD_HEIGHT, camera)
        assets = Assets().apply { load() }
        stage = Stage(ScreenViewport())
        Box2D.init()

        hud = Hud(assets.skin, assets.atlas, stage)
        hud.onPause = { togglePause() }
        hud.onContinue = { togglePause() }
        hud.onRestart = { startLevel(levelIndex) }
        hud.onNext = { startLevel(levelIndex + 1) }
        hud.onPlayAgain = { startLevel(0) }
        hud.onExit = { Gdx.app.exit() }

        Gdx.input.inputProcessor = InputMultiplexer(stage, input)
        startLevel(0)

        val music = assets.music
        music.isLooping = true
        music.volume = 0.35f
        music.play()
    }

    private fun startLevel(index: Int) {
        levelIndex = index.coerceIn(0, Levels.all.size - 1)
        if (::level.isInitialized) level.dispose()
        level = Level(assets, camera, Levels.all[levelIndex])
        level.onStatsChanged = { refreshHud() }
        paused = false
        jumpPressed = false
        hud.hideOverlay()
        hud.setLevel("Level ${levelIndex + 1}: ${Levels.all[levelIndex].title}")
        refreshHud()
    }

    private fun refreshHud() {
        hud.setHealth(level.health, Constants.MAX_HEALTH)
        hud.setCoins(level.collected, level.totalCoins)
        when (level.state) {
            GameState.Won -> hud.showWin(levelIndex < Levels.all.size - 1)
            GameState.Lost -> hud.showLose()
            GameState.Playing -> {}
        }
    }

    private fun togglePause() {
        if (level.state != GameState.Playing) return
        paused = !paused
        if (paused) hud.showPause() else hud.hideOverlay()
    }

    private fun toggleMusic() {
        val music = assets.music
        if (music.isPlaying) music.pause() else music.play()
    }

    override fun render() {
        val delta = Gdx.graphics.deltaTime.coerceAtMost(0.05f)

        if (!paused && level.state == GameState.Playing) {
            var moveX = 0f
            if (Gdx.input.isKeyPressed(Input.Keys.A) || Gdx.input.isKeyPressed(Input.Keys.LEFT)) moveX -= 1f
            if (Gdx.input.isKeyPressed(Input.Keys.D) || Gdx.input.isKeyPressed(Input.Keys.RIGHT)) moveX += 1f
            val jumpHeld = Gdx.input.isKeyPressed(Input.Keys.SPACE) ||
                Gdx.input.isKeyPressed(Input.Keys.W) ||
                Gdx.input.isKeyPressed(Input.Keys.UP)
            level.update(delta, moveX, jumpPressed, jumpHeld)
        }
        jumpPressed = false

        ScreenUtils.clear(0.05f, 0.07f, 0.12f, 1f)
        worldViewport.apply()
        camera.update()
        batch.projectionMatrix = camera.combined
        batch.begin()
        level.draw(batch)
        batch.end()

        stage.viewport.apply()
        stage.act(delta)
        stage.draw()
    }

    override fun resize(width: Int, height: Int) {
        worldViewport.update(width, height, false)
        stage.viewport.update(width, height, true)
    }

    override fun dispose() {
        level.dispose()
        stage.dispose()
        assets.dispose()
        batch.dispose()
    }
}
