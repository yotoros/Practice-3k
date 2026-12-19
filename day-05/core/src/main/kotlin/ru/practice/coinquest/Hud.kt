package ru.practice.coinquest

import com.badlogic.gdx.Gdx
import com.badlogic.gdx.graphics.Color
import com.badlogic.gdx.graphics.g2d.TextureAtlas
import com.badlogic.gdx.scenes.scene2d.Actor
import com.badlogic.gdx.scenes.scene2d.Stage
import com.badlogic.gdx.scenes.scene2d.Touchable
import com.badlogic.gdx.scenes.scene2d.ui.Image
import com.badlogic.gdx.scenes.scene2d.ui.Label
import com.badlogic.gdx.scenes.scene2d.ui.ProgressBar
import com.badlogic.gdx.scenes.scene2d.ui.Skin
import com.badlogic.gdx.scenes.scene2d.ui.Table
import com.badlogic.gdx.scenes.scene2d.ui.TextButton
import com.badlogic.gdx.scenes.scene2d.utils.ChangeListener
import com.badlogic.gdx.scenes.scene2d.utils.Drawable
import com.badlogic.gdx.scenes.scene2d.utils.TextureRegionDrawable

class Hud(private val skin: Skin, atlas: TextureAtlas, stage: Stage) : Table() {
    var onPause: () -> Unit = {}
    var onContinue: () -> Unit = {}
    var onRestart: () -> Unit = {}
    var onNext: () -> Unit = {}
    var onPlayAgain: () -> Unit = {}
    var onExit: () -> Unit = { Gdx.app.exit() }

    private val barBack = tinted(Color(0.08f, 0.1f, 0.16f, 0.85f))
    private val barGreen = tinted(Color(0.25f, 0.85f, 0.35f, 1f))
    private val barOrange = tinted(Color(0.98f, 0.7f, 0.15f, 1f))
    private val barRed = tinted(Color(0.92f, 0.22f, 0.22f, 1f))
    private val barStyle = ProgressBar.ProgressBarStyle().apply {
        background = barBack
        knobBefore = barGreen
    }
    private val healthBar = ProgressBar(0f, 1f, 0.01f, false, barStyle)
    private val hpLabel = Label("HP", skin)
    private val hpText = Label("", skin)
    private val coinsLabel = Label("0 / 0", skin)
    private val levelLabel = Label("", skin)
    private val overlay = Table()

    init {
        setFillParent(true)
        top().pad(14f)

        hpLabel.setFontScale(1.5f)
        hpLabel.color = Color.SCARLET
        hpText.setFontScale(1.3f)
        coinsLabel.setFontScale(1.5f)
        coinsLabel.color = Color.GOLD
        levelLabel.setFontScale(1.3f)

        val coinIcon = Image(TextureRegionDrawable(atlas.findRegion("coin_0")))

        add(hpLabel).left().padRight(10f)
        add(healthBar).width(220f).height(22f).left()
        add(hpText).left().padLeft(10f)
        add(levelLabel).expandX().center()
        add(coinIcon).size(30f).right()
        add(coinsLabel).right().padLeft(8f)
        row()
        val pause = TextButton("Pause", skin)
        pause.addListener(object : ChangeListener() {
            override fun changed(event: ChangeEvent?, actor: Actor?) = onPause()
        })
        add(pause).colspan(6).right().padTop(10f).width(90f).height(34f)

        overlay.setFillParent(true)
        overlay.touchable = Touchable.enabled
        overlay.background(tinted(Color(0f, 0f, 0f, 0.7f)))
        overlay.isVisible = false

        stage.addActor(this)
        stage.addActor(overlay)
    }

    private fun tinted(color: Color): Drawable {
        val drawable = skin.newDrawable("white", color)
        drawable.minHeight = 22f
        drawable.minWidth = 0f
        return drawable
    }

    fun setHealth(current: Int, max: Int) {
        val fraction = current.toFloat() / max
        healthBar.value = fraction.coerceIn(0f, 1f)
        barStyle.knobBefore = when {
            fraction > 0.5f -> barGreen
            fraction > 0.25f -> barOrange
            else -> barRed
        }
        hpText.setText("$current / $max")
    }

    fun setCoins(current: Int, total: Int) {
        coinsLabel.setText("$current / $total")
    }

    fun setLevel(text: String) {
        levelLabel.setText(text)
    }

    fun hideOverlay() {
        overlay.isVisible = false
    }

    fun showPause() {
        open("PAUSED", "", Color.WHITE, listOf(
            button("Continue") { onContinue() },
            button("Restart level") { onRestart() },
            button("Exit") { onExit() }
        ))
    }

    fun showWin(hasNext: Boolean) {
        if (hasNext) {
            open("LEVEL COMPLETE!", "All coins collected", Color.GOLD, listOf(
                button("Next level") { onNext() },
                button("Exit") { onExit() }
            ))
        } else {
            open("YOU WIN!", "All levels completed", Color.GOLD, listOf(
                button("Play again") { onPlayAgain() },
                button("Exit") { onExit() }
            ))
        }
    }

    fun showLose() {
        open("GAME OVER", "Try once more", Color.SCARLET, listOf(
            button("Try again") { onRestart() },
            button("Exit") { onExit() }
        ))
    }

    private fun button(text: String, action: () -> Unit): TextButton {
        val b = TextButton(text, skin)
        b.label.setFontScale(1.3f)
        b.addListener(object : ChangeListener() {
            override fun changed(event: ChangeEvent?, actor: Actor?) = action()
        })
        return b
    }

    private fun open(title: String, subtitle: String, titleColor: Color, buttons: List<TextButton>) {
        overlay.clear()
        val t = Label(title, skin)
        t.setFontScale(3f)
        t.color = titleColor
        overlay.add(t).padBottom(8f)
        overlay.row()
        if (subtitle.isNotEmpty()) {
            val s = Label(subtitle, skin)
            s.setFontScale(1.4f)
            overlay.add(s).padBottom(18f)
            overlay.row()
        }
        for (b in buttons) {
            overlay.add(b).width(260f).height(52f).padTop(10f)
            overlay.row()
        }
        overlay.isVisible = true
    }
}
