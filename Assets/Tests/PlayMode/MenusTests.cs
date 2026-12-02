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
        Assert.AreEqual("Intro_Nivel01", menu.FirstLevel);
        Assert.IsNotNull(MusicPlayer.Current, "El menú tiene música.");
        Assert.IsNotNull(MusicPlayer.Current.CurrentClip, "La música del menú tiene su pista.");
        Assert.IsNotNull(Object.FindFirstObjectByType<MenuCameraDrift>(), "El fondo del menú se mueve (cámara que flota).");
        MenuIntro intro = Object.FindFirstObjectByType<MenuIntro>();
        Assert.IsNotNull(intro, "El menú tiene su entrada animada.");
        Assert.IsFalse(intro.IsComplete, "Al abrir el menú, el título y los botones aún están apareciendo.");
        yield return new WaitForSecondsRealtime(3.8f);
        Assert.IsTrue(intro.IsComplete, "A los pocos segundos ya se ve todo el menú.");
        Assert.AreEqual(1, intro.TitleLineCount, "El título \"FRAGMENTO\" ocupa una sola línea (no se parte en \"FRAGMENT\" + \"O\").");

        PlayerProgress.Attempts = 5;
        menu.Play();
        yield return null;
        yield return null;
        Assert.AreEqual("Intro_Nivel01", SceneManager.GetActiveScene().name, "Jugar pasa primero por la secuencia introductoria.");
        Assert.AreEqual(0, PlayerProgress.Attempts, "Jugar empieza una partida nueva.");
        IntroNivel01Sequence introSeq = Object.FindFirstObjectByType<IntroNivel01Sequence>();
        Assert.IsNotNull(introSeq, "Intro_Nivel01 debe tener su controlador de secuencia.");
        Assert.AreEqual(5, introSeq.Lines.Length, "La intro debe tener los cinco diálogos iniciales.");
        Assert.AreEqual("Nivel01_Santuario", introSeq.NextSceneName, "Al terminar la intro debe cargar Nivel01_Santuario.");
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

    // Clic de verdad con un ratón simulado: pasa por el Input System, el módulo de UI, el raycaster y el botón.
    private IEnumerator ClickAt(Mouse mouse, Vector2 point)
    {
        Set(mouse.position, point);
        yield return null;
        yield return null;
        Press(mouse.leftButton);
        yield return null;
        Release(mouse.leftButton);
        yield return null;
        yield return null;
    }

    [UnityTest]
    public IEnumerator El_boton_Continuar_de_la_pausa_responde_al_raton()
    {
        yield return LoadLevel();
        Mouse mouse = InputSystem.AddDevice<Mouse>();
        PauseMenu pause = Object.FindFirstObjectByType<PauseMenu>();
        pause.Pause();
        yield return null;
        Assert.IsTrue(PauseMenu.IsPaused);

        yield return ClickAt(mouse, pause.ButtonScreenPoint(true));
        Assert.IsFalse(PauseMenu.IsPaused, "Clic en Continuar: el juego sigue.");
        Assert.AreEqual(1f, Time.timeScale);
    }

    [UnityTest]
    public IEnumerator El_boton_Volver_al_menu_de_la_pausa_responde_al_raton()
    {
        yield return LoadLevel();
        Mouse mouse = InputSystem.AddDevice<Mouse>();
        PauseMenu pause = Object.FindFirstObjectByType<PauseMenu>();
        pause.Pause();
        yield return null;

        yield return ClickAt(mouse, pause.ButtonScreenPoint(false));
        yield return null;
        Assert.IsTrue(pause.IsConfirming, "Clic en Volver al menú: primero avisa de que se pierde el progreso.");
        Assert.AreEqual("Nivel01_Santuario", SceneManager.GetActiveScene().name, "Sin confirmar no sale del nivel.");

        yield return ClickAt(mouse, pause.ConfirmScreenPoint());
        yield return null;
        Assert.AreEqual("MenuInicio", SceneManager.GetActiveScene().name, "Clic en Salir: carga el menú de inicio.");
        Assert.AreEqual(1f, Time.timeScale);
    }

    [UnityTest]
    public IEnumerator Cada_nivel_empieza_con_su_tarjeta_y_Espacio_la_cierra()
    {
        yield return LoadLevel(keepIntro: true, keepIntroCard: true);
        LevelIntroCard card = Object.FindFirstObjectByType<LevelIntroCard>();
        Assert.IsNotNull(card, "El nivel empieza con su tarjeta de presentación.");
        Assert.IsTrue(LevelIntroCard.IsShowing);
        Assert.AreEqual("La Puerta del Olvido", card.Title);
        Assert.IsTrue(player.IsInputLocked, "Con la tarjeta en pantalla el personaje no se mueve.");
        LevelHint intro = Object.FindFirstObjectByType<LevelHint>();
        Assert.IsFalse(intro.IsPlaying, "Los textos de inicio esperan a que se cierre la tarjeta.");

        yield return new WaitForSecondsRealtime(2f);
        Press(keyboard.spaceKey);
        yield return null;
        yield return null;
        Release(keyboard.spaceKey);
        yield return new WaitForSecondsRealtime(1.2f);
        Assert.IsFalse(LevelIntroCard.IsShowing, "Espacio cierra la tarjeta.");
        Assert.IsTrue(intro.IsPlaying, "Después de la tarjeta empiezan los textos de inicio.");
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
        Assert.IsTrue(pause.IsConfirming, "Antes de salir pregunta (se pierde el progreso del nivel).");
        pause.CancelGoToMenu();
        Assert.IsFalse(pause.IsConfirming, "Cancelar vuelve a la pausa.");
        Assert.IsTrue(PauseMenu.IsPaused, "Cancelar no reanuda el juego: sigue en pausa.");

        pause.GoToMenu();
        pause.ConfirmGoToMenu();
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
