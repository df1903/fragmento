using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

/// <summary>
/// QUÉ HACE
///   Pruebas del menú de inicio, del menú de pausa (con el tema de cada nivel) y de la música de cada escena.
///
/// POR QUÉ EXISTE
///   El menú es la puerta del juego y la pausa está en los nueve niveles: un fallo aquí deja el juego sin entrada
///   o congelado.
///
/// CÓMO SE USA
///   Requiere Fragmento > Construir Menu de Inicio y los nueve niveles construidos.
/// </summary>
public class MenuInicioTests : InputTestFixture
{
    public override void TearDown()
    {
        Time.timeScale = 1f;
        base.TearDown();
    }

    [UnityTest]
    public IEnumerator El_juego_empieza_en_el_menu_y_Jugar_carga_el_nivel_1()
    {
        StringAssert.EndsWith("MenuInicio.unity", SceneUtility.GetScenePathByBuildIndex(0), "La primera escena del juego es el menú de inicio.");

        yield return SceneManager.LoadSceneAsync("MenuInicio");
        yield return null;
        MainMenu menu = Object.FindFirstObjectByType<MainMenu>();
        Assert.IsNotNull(menu, "El menú de inicio tiene su MainMenu.");
        Assert.AreEqual("Nivel01_Santuario", menu.FirstLevel);
        Assert.IsNotNull(MusicPlayer.Current, "El menú tiene música.");
        Assert.IsNotNull(MusicPlayer.Current.CurrentClip, "La música del menú tiene su pista.");

        PlayerProgress.Attempts = 5;
        menu.Play();
        yield return null;
        yield return null;
        Assert.AreEqual("Nivel01_Santuario", SceneManager.GetActiveScene().name, "Jugar empieza en el primer nivel.");
        Assert.AreEqual(0, PlayerProgress.Attempts, "Jugar empieza una partida nueva.");
    }

    [UnityTest]
    public IEnumerator Cada_nivel_tiene_su_pausa_con_tema_propio_y_su_musica()
    {
        string[] levels =
        {
            "Nivel01_Santuario", "Nivel02_Cavernas", "Nivel03_Observatorio", "Nivel04_Jardin", "Nivel05_Bosque",
            "Nivel06_Ciudad", "Nivel07_Aldea", "Nivel08_Hogar", "Nivel09_SaltoDeFe",
        };
        var themes = new HashSet<string>();
        var clips = new HashSet<string>();
        foreach (string level in levels)
        {
            yield return SceneManager.LoadSceneAsync(level);
            yield return null;
            PauseMenu pause = Object.FindFirstObjectByType<PauseMenu>();
            Assert.IsNotNull(pause, level + " debe tener menú de pausa.");
            Assert.IsFalse(string.IsNullOrEmpty(pause.ThemeName), level + ": la pausa tiene su tema.");
            Assert.IsTrue(themes.Add(pause.ThemeName), level + ": el tema de la pausa no se repite (" + pause.ThemeName + ").");
            Assert.IsNotNull(MusicPlayer.Current, level + " debe tener música.");
            Assert.IsNotNull(MusicPlayer.Current.CurrentClip, level + ": la música tiene su pista.");
            Assert.IsTrue(clips.Add(MusicPlayer.Current.CurrentClip.name), level + ": cada nivel tiene su propia pista.");
            Assert.IsTrue(pause.HasEventSystem, level + ": los botones necesitan EventSystem.");
        }

        Assert.IsTrue(themes.Contains("Neón"), "El Santuario tiene la pausa de neón.");
        Assert.IsTrue(themes.Contains("Lluvia"), "El pueblo de la madre tiene la pausa de lluvia.");
    }
}

/// <summary>Pausa en el nivel 1: congela el juego, el personaje no se mueve y "Volver al menú" lleva al inicio.</summary>
public class MenuPausaTests : LevelTestBase
{
    [UnityTest]
    public IEnumerator Esc_pausa_el_juego_y_vuelve_a_continuar()
    {
        yield return LoadLevel();
        PauseMenu pause = Object.FindFirstObjectByType<PauseMenu>();
        Assert.AreEqual("Neón", pause.ThemeName);
        yield return new WaitForSeconds(0.5f);

        Press(keyboard.escapeKey);
        yield return null;
        Release(keyboard.escapeKey);
        yield return null;
        Assert.IsTrue(PauseMenu.IsPaused, "Esc abre la pausa.");
        Assert.AreEqual(0f, Time.timeScale, "En pausa el juego se congela.");

        Vector3 start = player.transform.position;
        Press(keyboard.wKey);
        yield return new WaitForSecondsRealtime(0.6f);
        Release(keyboard.wKey);
        Assert.Less(Vector3.Distance(start, player.transform.position), 0.01f, "En pausa el personaje no se mueve.");

        Press(keyboard.escapeKey);
        yield return null;
        Release(keyboard.escapeKey);
        yield return null;
        Assert.IsFalse(PauseMenu.IsPaused, "Esc otra vez continúa.");
        Assert.AreEqual(1f, Time.timeScale);
    }

    [UnityTest]
    public IEnumerator Volver_al_menu_desde_la_pausa_lleva_al_menu_de_inicio()
    {
        yield return LoadLevel();
        PauseMenu pause = Object.FindFirstObjectByType<PauseMenu>();
        pause.Pause();
        Assert.IsTrue(PauseMenu.IsPaused);

        pause.GoToMenu();
        yield return null;
        yield return null;
        Assert.AreEqual("MenuInicio", SceneManager.GetActiveScene().name);
        Assert.AreEqual(1f, Time.timeScale, "Al volver al menú el tiempo corre otra vez.");
        Assert.IsFalse(PauseMenu.IsPaused);
    }

    [UnityTest]
    public IEnumerator Los_creditos_finales_vuelven_al_menu_de_inicio()
    {
        yield return SceneManager.LoadSceneAsync("Nivel09_SaltoDeFe");
        yield return null;
        Assert.AreEqual("MenuInicio", Object.FindFirstObjectByType<FinalCredits>().ReturnSceneName);
    }
}
