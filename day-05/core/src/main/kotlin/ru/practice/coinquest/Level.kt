package ru.practice.coinquest

import com.badlogic.gdx.graphics.OrthographicCamera
import com.badlogic.gdx.graphics.g2d.Animation
import com.badlogic.gdx.graphics.g2d.SpriteBatch
import com.badlogic.gdx.graphics.g2d.TextureRegion
import com.badlogic.gdx.math.MathUtils
import com.badlogic.gdx.math.Vector2
import com.badlogic.gdx.physics.box2d.Body
import com.badlogic.gdx.physics.box2d.BodyDef
import com.badlogic.gdx.physics.box2d.CircleShape
import com.badlogic.gdx.physics.box2d.Contact
import com.badlogic.gdx.physics.box2d.ContactImpulse
import com.badlogic.gdx.physics.box2d.ContactListener
import com.badlogic.gdx.physics.box2d.Manifold
import com.badlogic.gdx.physics.box2d.PolygonShape
import com.badlogic.gdx.physics.box2d.World
import com.badlogic.gdx.utils.Array
import com.badlogic.gdx.utils.Disposable
import kotlin.math.exp
import kotlin.math.sin

class Level(
    private val assets: Assets,
    private val camera: OrthographicCamera,
    private val data: LevelData
) : Disposable {
    private val atlas = assets.atlas
    val world = World(Vector2(0f, Constants.GRAVITY), true)
    val player = Player(world, atlas, data.start)

    private val coins = Array<Coin>()
    private val enemies = Array<Enemy>()
    private val pendingCoins = Array<Coin>()
    private val pendingStomps = Array<Enemy>()
    private val pendingHits = Array<Enemy>()
    private val pops = Array<Pop>()

    private val sky = region("bg_sky")
    private val sun = region("sun")
    private val hills = region("bg_hills")
    private val clouds = region("bg_clouds")
    private val groundTile = region("ground")
    private val platformTile = region("platform")
    private val coinAnim = Animation<TextureRegion>(0.12f, atlas.frames("coin", 4), Animation.PlayMode.LOOP)
    private val enemyPop = region("enemy_0")

    private val lastSafe = Vector2(data.start)
    private var safeTimer = 0f
    private var accumulator = 0f
    private var time = 0f

    var state: GameState = GameState.Playing
    var health = Constants.MAX_HEALTH
    var collected = 0
    val totalCoins = data.coins.size
    var onStatsChanged: (() -> Unit)? = null

    init {
        for (g in data.ground) {
            staticBox((g.x0 + g.x1) / 2f, 0.5f, (g.x1 - g.x0) / 2f, 0.5f, "ground")
        }
        for (p in data.platforms) {
            staticBox(p.x, p.top - 0.25f, p.width / 2f, 0.25f, "ground")
        }
        staticBox(-0.5f, 10f, 0.5f, 20f, "wall")
        staticBox(data.width + 0.5f, 10f, 0.5f, 20f, "wall")
        buildCoins()
        for (e in data.enemies) {
            enemies.add(Enemy(world, atlas, e.x, e.y, e.minX, e.maxX))
        }
        setupContacts()
        camera.position.x = data.start.x.coerceIn(
            Constants.WORLD_WIDTH / 2f,
            data.width - Constants.WORLD_WIDTH / 2f
        )
        camera.update()
    }

    private fun region(name: String): TextureRegion =
        atlas.findRegion(name) ?: error("Нет региона $name")

    private fun staticBox(cx: Float, cy: Float, hx: Float, hy: Float, tag: String) {
        val def = BodyDef().apply {
            type = BodyDef.BodyType.StaticBody
            position.set(cx, cy)
        }
        val body = world.createBody(def)
        val box = PolygonShape().apply { setAsBox(hx, hy) }
        body.createFixture(box, 0f).friction = 0f
        body.userData = tag
        box.dispose()
    }

    private fun buildCoins() {
        for ((index, p) in data.coins.withIndex()) {
            val def = BodyDef().apply {
                type = BodyDef.BodyType.StaticBody
                position.set(p)
            }
            val body = world.createBody(def)
            val circle = CircleShape().apply { radius = 0.35f }
            body.createFixture(circle, 0f).isSensor = true
            circle.dispose()
            val coin = Coin(body, index * 0.7f)
            body.userData = coin
            coins.add(coin)
        }
    }

    private fun setupContacts() {
        world.setContactListener(object : ContactListener {
            override fun beginContact(contact: Contact?) {
                val c = contact ?: return
                val fa = c.fixtureA
                val fb = c.fixtureB
                val ua = fa.body.userData
                val ub = fb.body.userData

                if (fa.userData == "foot" && ub == "ground") player.footContacts++
                if (fb.userData == "foot" && ua == "ground") player.footContacts++

                val isPlayer = ua === player || ub === player
                if (!isPlayer) return

                val coin = (ua as? Coin) ?: (ub as? Coin)
                if (coin != null) pendingCoins.add(coin)

                val enemy = (ua as? Enemy) ?: (ub as? Enemy)
                if (enemy != null && enemy.alive) {
                    val playerFixture = if (ua === player) fa else fb
                    if (playerFixture.userData != "foot") {
                        val above = player.body.position.y - enemy.body.position.y > 0.8f
                        val falling = player.body.linearVelocity.y <= 1f
                        if (above && falling) {
                            enemy.alive = false
                            pendingStomps.add(enemy)
                        } else {
                            pendingHits.add(enemy)
                        }
                    }
                }
            }

            override fun endContact(contact: Contact?) {
                val c = contact ?: return
                val fa = c.fixtureA
                val fb = c.fixtureB
                val ua = fa.body.userData
                val ub = fb.body.userData
                if (fa.userData == "foot" && ub == "ground" && player.footContacts > 0) player.footContacts--
                if (fb.userData == "foot" && ua == "ground" && player.footContacts > 0) player.footContacts--
            }

            override fun preSolve(contact: Contact?, oldManifold: Manifold?) {}
            override fun postSolve(contact: Contact?, impulse: ContactImpulse?) {}
        })
    }

    fun update(delta: Float, moveX: Float, jumpPressed: Boolean, jumpHeld: Boolean) {
        if (state != GameState.Playing) return
        time += delta
        var changed = false

        if (player.update(delta, moveX, jumpPressed, jumpHeld)) assets.jump.play(0.5f)
        for (i in 0 until enemies.size) enemies[i].update(delta)

        accumulator += delta.coerceAtMost(0.25f)
        while (accumulator >= Constants.TIME_STEP) {
            world.step(Constants.TIME_STEP, Constants.VELOCITY_ITERATIONS, Constants.POSITION_ITERATIONS)
            accumulator -= Constants.TIME_STEP
        }

        for (i in 0 until pendingCoins.size) {
            val coin = pendingCoins[i]
            if (!coins.removeValue(coin, true)) continue
            pops.add(Pop(coin.body.position.x, coin.body.position.y, false))
            world.destroyBody(coin.body)
            collected++
            assets.coin.play(0.6f)
            changed = true
        }
        pendingCoins.clear()

        for (i in 0 until pendingStomps.size) {
            val enemy = pendingStomps[i]
            if (!enemies.removeValue(enemy, true)) continue
            pops.add(Pop(enemy.body.position.x, enemy.body.position.y, true))
            world.destroyBody(enemy.body)
            player.bounce()
            assets.stomp.play(0.7f)
        }
        pendingStomps.clear()

        for (i in 0 until pendingHits.size) {
            val enemy = pendingHits[i]
            if (!enemy.alive) continue
            if (player.hit(enemy.body.position.x)) {
                health--
                assets.hit.play(0.7f)
                changed = true
            }
        }
        pendingHits.clear()

        if (player.grounded) {
            safeTimer += delta
            if (safeTimer > 0.3f) lastSafe.set(player.body.position.x, player.body.position.y)
        } else {
            safeTimer = 0f
        }
        if (player.body.position.y < -3f) {
            health--
            assets.hit.play(0.7f)
            player.respawn(Vector2(lastSafe.x, lastSafe.y + 0.1f))
            changed = true
        }

        var i = pops.size - 1
        while (i >= 0) {
            val pop = pops[i]
            pop.t += delta
            if (pop.t > POP_TIME) pops.removeIndex(i)
            i--
        }

        val follow = 1f - exp(-6f * delta)
        camera.position.x = MathUtils.lerp(camera.position.x, player.body.position.x, follow)
            .coerceIn(Constants.WORLD_WIDTH / 2f, data.width - Constants.WORLD_WIDTH / 2f)
        camera.update()

        if (health <= 0) {
            state = GameState.Lost
            assets.lose.play(0.8f)
            changed = true
        } else if (collected >= totalCoins) {
            state = GameState.Won
            assets.win.play(0.8f)
            changed = true
        }
        if (changed) onStatsChanged?.invoke()
    }

    fun draw(batch: SpriteBatch) {
        drawBackground(batch)
        drawTiles(batch)

        for (i in 0 until coins.size) {
            val coin = coins[i]
            val bob = sin(time * 3f + coin.phase) * 0.06f
            val frame = coinAnim.getKeyFrame(time + coin.phase)
            batch.draw(frame, coin.body.position.x - 0.3f, coin.body.position.y - 0.3f + bob, 0.6f, 0.6f)
        }
        for (i in 0 until enemies.size) enemies[i].draw(batch)
        player.draw(batch)

        for (i in 0 until pops.size) {
            val pop = pops[i]
            val k = pop.t / POP_TIME
            batch.setColor(1f, 1f, 1f, 1f - k)
            if (pop.squash) {
                val w = 0.9f * (1f + k * 0.5f)
                val h = 1.35f * (1f - k * 0.8f)
                batch.draw(enemyPop, pop.x - w / 2f, pop.y - 0.62f, w, h)
            } else {
                val s = 0.6f * (1f + k)
                batch.draw(coinAnim.getKeyFrame(0f), pop.x - s / 2f, pop.y - s / 2f, s, s)
            }
        }
        batch.setColor(1f, 1f, 1f, 1f)
    }

    private fun drawBackground(batch: SpriteBatch) {
        val left = camera.position.x - Constants.WORLD_WIDTH / 2f
        batch.draw(sky, left, 0f, Constants.WORLD_WIDTH, Constants.WORLD_HEIGHT)
        batch.draw(sun, left + 15.2f, 7.6f, 3.2f, 3.2f)
        drawLayer(batch, clouds, 20f, 6.8f, 3f, 0.15f, time * 0.25f)
        drawLayer(batch, hills, 20f, 0f, 5f, 0.4f, 0f)
    }

    private fun drawLayer(
        batch: SpriteBatch,
        region: TextureRegion,
        w: Float,
        y: Float,
        h: Float,
        factor: Float,
        drift: Float
    ) {
        val base = camera.position.x * (1f - factor) + drift
        val left = camera.position.x - Constants.WORLD_WIDTH / 2f
        val right = left + Constants.WORLD_WIDTH
        var k = MathUtils.floor((left - base) / w)
        while (base + k * w < right) {
            batch.draw(region, base + k * w, y, w + 0.02f, h)
            k++
        }
    }

    private fun drawTiles(batch: SpriteBatch) {
        for (g in data.ground) {
            var x = g.x0
            while (x < g.x1) {
                batch.draw(groundTile, x, 0f, 1f, 1f)
                x += 1f
            }
        }
        for (p in data.platforms) {
            val left = p.x - p.width / 2f
            for (i in 0 until p.width.toInt()) {
                batch.draw(platformTile, left + i, p.top - 0.5f, 1f, 0.5f)
            }
        }
    }

    override fun dispose() {
        world.dispose()
    }

    class Coin(val body: Body, val phase: Float)

    class Pop(val x: Float, val y: Float, val squash: Boolean) {
        var t = 0f
    }

    companion object {
        const val POP_TIME = 0.4f
    }
}
