package ru.practice.coinquest

import com.badlogic.gdx.graphics.g2d.Animation
import com.badlogic.gdx.graphics.g2d.SpriteBatch
import com.badlogic.gdx.graphics.g2d.TextureAtlas
import com.badlogic.gdx.graphics.g2d.TextureRegion
import com.badlogic.gdx.physics.box2d.Body
import com.badlogic.gdx.physics.box2d.BodyDef
import com.badlogic.gdx.physics.box2d.FixtureDef
import com.badlogic.gdx.physics.box2d.PolygonShape
import com.badlogic.gdx.physics.box2d.World

class Enemy(
    world: World,
    atlas: TextureAtlas,
    x: Float,
    y: Float,
    private val minX: Float,
    private val maxX: Float
) {
    val body: Body
    var alive = true

    private val walk = Animation<TextureRegion>(0.25f, atlas.frames("enemy", 2), Animation.PlayMode.LOOP)
    private var direction = -1f
    private var stateTime = 0f

    init {
        val def = BodyDef().apply {
            type = BodyDef.BodyType.DynamicBody
            position.set(x, y)
            fixedRotation = true
            allowSleep = false
        }
        body = world.createBody(def)
        val box = PolygonShape().apply { setAsBox(0.35f, 0.6f) }
        val fixtureDef = FixtureDef().apply {
            shape = box
            density = 1f
            friction = 0f
            restitution = 0f
        }
        body.createFixture(fixtureDef)
        box.dispose()
        body.userData = this
    }

    fun update(delta: Float) {
        stateTime += delta
        val px = body.position.x
        if (px <= minX) direction = 1f
        if (px >= maxX) direction = -1f
        body.setLinearVelocity(direction * SPEED, body.linearVelocity.y)
    }

    fun draw(batch: SpriteBatch) {
        val region = walk.getKeyFrame(stateTime)
        val w = 0.9f
        val h = 1.35f
        val x = body.position.x - w / 2f
        val y = body.position.y - 0.62f
        // рисунок смотрит влево
        if (direction < 0f) batch.draw(region, x, y, w, h)
        else batch.draw(region, x + w, y, -w, h)
    }

    companion object {
        const val SPEED = 1.6f
    }
}
