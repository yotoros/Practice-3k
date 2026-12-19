package ru.practice.coinquest

import com.badlogic.gdx.math.Vector2

class GroundSpec(val x0: Float, val x1: Float)

class PlatformSpec(val x: Float, val top: Float, val width: Float)

class EnemySpec(val x: Float, val y: Float, val minX: Float, val maxX: Float)

class LevelData(
    val title: String,
    val width: Float,
    val start: Vector2,
    val ground: List<GroundSpec>,
    val platforms: List<PlatformSpec>,
    val coins: List<Vector2>,
    val enemies: List<EnemySpec>
)

object Levels {
    val all: List<LevelData> = listOf(level1(), level2())

    private fun level1() = LevelData(
        title = "Green Hills",
        width = 40f,
        start = Vector2(2f, 2f),
        ground = listOf(GroundSpec(0f, 40f)),
        platforms = listOf(
            PlatformSpec(8f, 3.0f, 4f),
            PlatformSpec(14f, 4.2f, 3f),
            PlatformSpec(20f, 3.2f, 4f),
            PlatformSpec(26.5f, 4.4f, 3f),
            PlatformSpec(32f, 3.0f, 5f),
            PlatformSpec(37f, 4.2f, 3f)
        ),
        coins = listOf(
            Vector2(8f, 3.8f), Vector2(14f, 5.0f), Vector2(20f, 4.0f),
            Vector2(26.5f, 5.2f), Vector2(32f, 3.8f), Vector2(37f, 5.0f),
            Vector2(11f, 1.8f), Vector2(23.5f, 1.8f), Vector2(34.5f, 1.8f)
        ),
        enemies = listOf(
            EnemySpec(17f, 1.7f, 12f, 23f),
            EnemySpec(30f, 1.7f, 26f, 38f),
            EnemySpec(32f, 3.7f, 30f, 34f)
        )
    )

    private fun level2() = LevelData(
        title = "Broken Bridges",
        width = 40f,
        start = Vector2(2f, 2f),
        ground = listOf(GroundSpec(0f, 12f), GroundSpec(15f, 24f), GroundSpec(27f, 40f)),
        platforms = listOf(
            PlatformSpec(6f, 3.0f, 3f),
            PlatformSpec(13.5f, 3.6f, 3f),
            PlatformSpec(19.5f, 4.6f, 4f),
            PlatformSpec(25.5f, 3.6f, 3f),
            PlatformSpec(31f, 3.2f, 4f),
            PlatformSpec(36f, 4.4f, 3f)
        ),
        coins = listOf(
            Vector2(6f, 3.8f), Vector2(13.5f, 4.4f), Vector2(19.5f, 5.4f),
            Vector2(25.5f, 4.4f), Vector2(31f, 4.0f), Vector2(36f, 5.2f),
            Vector2(4f, 1.8f), Vector2(22.5f, 1.8f), Vector2(38f, 1.8f)
        ),
        enemies = listOf(
            EnemySpec(8f, 1.7f, 3f, 11f),
            EnemySpec(19f, 1.7f, 16.5f, 23f),
            EnemySpec(33f, 1.7f, 28f, 39f),
            EnemySpec(31f, 3.9f, 29.6f, 32.4f)
        )
    )
}
