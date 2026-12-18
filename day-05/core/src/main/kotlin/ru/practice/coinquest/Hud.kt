package ru.practice.coinquest

import com.badlogic.gdx.scenes.scene2d.Actor
import com.badlogic.gdx.scenes.scene2d.Stage
import com.badlogic.gdx.scenes.scene2d.ui.*
import com.badlogic.gdx.scenes.scene2d.utils.ChangeListener

class Hud(private val skin: Skin, stage: Stage) : Table() {
    private val health = ProgressBar(0f, 1f, 0.01f, false, skin)
    private val coins = Label("Coins: 0 / 5", skin)
    private val overlay = Table().apply { isVisible = false }

    var onRestart: () -> Unit = {}
    var onPauseToggle: () -> Unit = {}

    init {
        setFillParent(true)
        top().pad(16f)
        health.value = 1f
        add(health).width(220f).height(18f).left()
        add(coins).expandX().right()
        row()
        val pause = TextButton("Pause", skin)
        pause.addListener(object : ChangeListener() {
            override fun changed(event: ChangeEvent?, actor: Actor?) = onPauseToggle()
        })
        add(pause).colspan(2).right().padTop(8f)
        stage.addActor(this)
        stage.addActor(overlay)
    }

    fun setHealth(current: Int, max: Int) {
        health.value = current.toFloat() / max
    }

    fun setCoins(current: Int, total: Int) {
        coins.setText("Coins: $current / $total")
    }

    fun showResult(won: Boolean) {
        overlay.clear()
        overlay.setFillParent(true)
        overlay.add(Label(if (won) "You win!" else "Game over", skin))
        overlay.row()
        val again = TextButton("Restart", skin)
        again.addListener(object : ChangeListener() {
            override fun changed(event: ChangeEvent?, actor: Actor?) {
                overlay.isVisible = false
                onRestart()
            }
        })
        overlay.add(again).padTop(12f)
        overlay.isVisible = true
    }
}
