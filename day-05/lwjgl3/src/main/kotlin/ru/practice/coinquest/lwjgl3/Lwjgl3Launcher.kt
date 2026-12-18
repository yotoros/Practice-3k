@file:JvmName("Lwjgl3Launcher")

package ru.practice.coinquest.lwjgl3

import com.badlogic.gdx.backends.lwjgl3.Lwjgl3Application
import com.badlogic.gdx.backends.lwjgl3.Lwjgl3ApplicationConfiguration
import com.badlogic.gdx.scenes.scene2d.utils.UIUtils
import org.lwjgl.glfw.GLFW
import ru.practice.coinquest.CoinQuest

/** Launches the desktop (LWJGL3) application. */
fun main() {
    if (StartupHelper.startNewJvmIfRequired())
        return

    if (UIUtils.isLinux && !System.getenv("DISPLAY").isNullOrEmpty()) {
        GLFW.glfwInitHint(GLFW.GLFW_PLATFORM, GLFW.GLFW_PLATFORM_X11)
    }

    Lwjgl3Application(CoinQuest(), Lwjgl3ApplicationConfiguration().apply {
        setTitle("CoinQuest")
        useVsync(true)
        setForegroundFPS(Lwjgl3ApplicationConfiguration.getDisplayMode().refreshRate + 1)
        setWindowedMode(1280, 720)
        setResizable(true)
        setWindowIcon(*(arrayOf(128, 64, 32, 16).map { "libgdx$it.png" }.toTypedArray()))
    })
}
