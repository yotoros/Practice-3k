package ru.practice.coinquest

import com.badlogic.gdx.assets.AssetManager
import com.badlogic.gdx.audio.Music
import com.badlogic.gdx.audio.Sound
import com.badlogic.gdx.graphics.g2d.TextureAtlas
import com.badlogic.gdx.graphics.g2d.TextureRegion
import com.badlogic.gdx.scenes.scene2d.ui.Skin
import com.badlogic.gdx.utils.Array
import com.badlogic.gdx.utils.Disposable

class Assets : Disposable {
    private val manager = AssetManager()

    val atlas: TextureAtlas
        get() = manager.get("images/game.atlas", TextureAtlas::class.java)

    val skin: Skin
        get() = manager.get("ui/uiskin.json", Skin::class.java)

    val coin: Sound
        get() = manager.get("sounds/coin.wav", Sound::class.java)
    val jump: Sound
        get() = manager.get("sounds/jump.wav", Sound::class.java)
    val hit: Sound
        get() = manager.get("sounds/hit.wav", Sound::class.java)
    val stomp: Sound
        get() = manager.get("sounds/stomp.wav", Sound::class.java)
    val win: Sound
        get() = manager.get("sounds/win.wav", Sound::class.java)
    val lose: Sound
        get() = manager.get("sounds/lose.wav", Sound::class.java)

    val music: Music
        get() = manager.get("music/theme.wav", Music::class.java)

    fun load() {
        manager.load("images/game.atlas", TextureAtlas::class.java)
        manager.load("ui/uiskin.json", Skin::class.java)
        for (name in listOf("coin", "jump", "hit", "stomp", "win", "lose")) {
            manager.load("sounds/$name.wav", Sound::class.java)
        }
        manager.load("music/theme.wav", Music::class.java)
        manager.finishLoading()
    }

    override fun dispose() = manager.dispose()
}

fun TextureAtlas.frames(prefix: String, count: Int): Array<TextureRegion> {
    val result = Array<TextureRegion>()
    for (i in 0 until count) {
        result.add(findRegion("${prefix}_$i") ?: error("Нет региона ${prefix}_$i"))
    }
    return result
}
