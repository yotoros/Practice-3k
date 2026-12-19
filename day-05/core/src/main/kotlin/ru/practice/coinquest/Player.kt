package ru.practice.coinquest

import com.badlogic.gdx.graphics.g2d.Animation
import com.badlogic.gdx.graphics.g2d.SpriteBatch
import com.badlogic.gdx.graphics.g2d.TextureAtlas
import com.badlogic.gdx.graphics.g2d.TextureRegion
import com.badlogic.gdx.math.Vector2
import com.badlogic.gdx.physics.box2d.Body
import com.badlogic.gdx.physics.box2d.BodyDef
import com.badlogic.gdx.physics.box2d.FixtureDef
import com.badlogic.gdx.physics.box2d.PolygonShape
import com.badlogic.gdx.physics.box2d.World
import kotlin.math.abs

class Player(world: World, atlas: TextureAtlas, start: Vector2) {
    val body: Body
    var footContacts = 0
    val grounded: Boolean
        get() = footContacts > 0

    var invulnerable = 0f
        private set

    private val idle = Animation<TextureRegion>(0.5f, atlas.frames("player_idle", 2), Animation.PlayMode.LOOP)
    private val run = Animation<TextureRegion>(0.1f, atlas.frames("player_run", 4), Animation.PlayMode.LOOP)
    private val jumpRegion: TextureRegion =
        atlas.findRegion("player_jump") ?: error("Нет региона player_jump")

    private var stateTime = 0f
    private var facingRight = true
    private var knockback = 0f
    private var coyote = 0f
    private var jumpBuffer = 0f
    private var jumping = false

    init {
        val def = BodyDef().apply {
            type = BodyDef.BodyType.DynamicBody
            position.set(start)
            fixedRotation = true
            allowSleep = false
        }
        body = world.createBody(def)

        val box = PolygonShape().apply { setAsBox(0.35f, 0.6f) }
        val mainDef = FixtureDef().apply {
            shape = box
            density = 1f
            friction = 0f
            restitution = 0f
        }
        body.createFixture(mainDef)
        box.dispose()

        val footBox = PolygonShape().apply { setAsBox(0.28f, 0.08f, Vector2(0f, -0.6f), 0f) }
        val footDef = FixtureDef().apply {
            shape = footBox
            isSensor = true
        }
        body.createFixture(footDef).userData = "foot"
        footBox.dispose()

        body.userData = this
    }

    /** Возвращает true в кадре, когда игрок прыгнул. */
    fun update(delta: Float, moveX: Float, jumpPressed: Boolean, jumpHeld: Boolean): Boolean {
        invulnerable = (invulnerable - delta).coerceAtLeast(0f)
        knockback = (knockback - delta).coerceAtLeast(0f)
        stateTime += delta
        coyote = if (grounded) 0.1f else coyote - delta
        jumpBuffer = if (jumpPressed) 0.12f else jumpBuffer - delta

        var vy = body.linearVelocity.y
        var jumped = false
        if (jumpBuffer > 0f && coyote > 0f) {
            vy = Constants.JUMP_SPEED
            coyote = 0f
            jumpBuffer = 0f
            jumping = true
            jumped = true
        } else if (jumping) {
            if (vy <= 0f) jumping = false
            else if (!jumpHeld) vy *= 0.6f
        }

        val vx = if (knockback > 0f) body.linearVelocity.x else moveX * Constants.PLAYER_SPEED
        body.setLinearVelocity(vx, vy)

        if (moveX > 0.1f) facingRight = true
        else if (moveX < -0.1f) facingRight = false
        return jumped
    }

    fun hit(fromX: Float): Boolean {
        if (invulnerable > 0f) return false
        invulnerable = 1.5f
        knockback = 0.3f
        jumping = false
        val dir = if (body.position.x >= fromX) 1f else -1f
        body.setLinearVelocity(dir * 5f, 6f)
        return true
    }

    fun bounce() {
        jumping = false
        body.setLinearVelocity(body.linearVelocity.x, Constants.BOUNCE_SPEED)
    }

    fun respawn(pos: Vector2) {
        body.setTransform(pos.x, pos.y, 0f)
        body.setLinearVelocity(0f, 0f)
        invulnerable = 1.5f
        knockback = 0f
        jumping = false
    }

    fun draw(batch: SpriteBatch) {
        if (invulnerable > 0f && (invulnerable * 12f).toInt() % 2 == 0) return
        val region: TextureRegion = when {
            !grounded -> jumpRegion
            abs(body.linearVelocity.x) > 0.2f -> run.getKeyFrame(stateTime)
            else -> idle.getKeyFrame(stateTime)
        }
        val w = 0.9f
        val h = 1.35f
        val x = body.position.x - w / 2f
        val y = body.position.y - 0.62f
        if (facingRight) batch.draw(region, x, y, w, h)
        else batch.draw(region, x + w, y, -w, h)
    }
}
