using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

/// <summary>
/// QUÉ HACE
///   Pruebas de los arreglos de diciembre: cinemáticas anidadas, fichas de botón (teclado y mando), barra de recarga
///   del Pulso, el pueblo sin correr, el panel de controles y el selector de niveles del menú.
///
/// POR QUÉ EXISTE
///   Son reglas nuevas que otros sistemas dan por hechas (p. ej. el portal confía en que una cámara de evento no
///   devuelva el control antes de tiempo).
///
/// CÓMO SE USA
///   Requiere los niveles y el menú generados (BuildAllLevelsFromCommandLine).
/// </summary>
public class ArreglosDiciembreTests : LevelTestBase
{
    [UnityTest]
    public IEnumerator Una_cinematica_que_acaba_no_desbloquea_si_otra_sigue_abierta()
    {
        yield return LoadLevel();
        GameEvents.RaiseCinematicStarted();
        GameEvents.RaiseCinematicStarted();
        Assert.IsTrue(player.IsInputLocked);

        GameEvents.RaiseCinematicEnded();
        Assert.IsTrue(player.IsInputLocked, "Sigue abierta la otra cinemática: Kael no se mueve todavía.");

        GameEvents.RaiseCinematicEnded();
        Assert.IsFalse(player.IsInputLocked, "Al cerrarse la última, Kael recupera el control.");
        Assert.AreEqual(0, GameEvents.CinematicDepth);
    }

    [Test]
    public void Las_fichas_de_boton_cambian_con_el_dispositivo_y_la_voz_no_las_dice()
    {
        const string text = "Pulsa {luz} para lanzar un Pulso.||Lanza un Pulso.";
        StringAssert.Contains("kb_f", InputPrompts.Display(text, false));
        StringAssert.Contains("xb_x", InputPrompts.Display(text, true));
        StringAssert.DoesNotContain("||", InputPrompts.Display(text, false), "Lo hablado no se muestra.");
        Assert.AreEqual("Lanza un Pulso.", InputPrompts.Spoken(text));
        Assert.AreEqual("Lanza un Pulso.", VoiceLibrary.Normalize(text), "La voz se busca por la parte hablada.");
        Assert.AreEqual("Hola.", InputPrompts.Display("Hola.", true), "Un texto sin fichas no cambia.");
    }

    [Test]
    public void El_panel_de_controles_de_cada_nivel_usa_fichas_conocidas()
    {
        foreach (string text in new[] { "{luz}", "{correr}", "{saltar}", "{camara}", "{mover}", "{continuar}", "{pausa}", "{mano}", "{confirmar}", "{atras}", "{navegar}" })
        {
            StringAssert.Contains("<sprite", InputPrompts.Display(text, false), "Ficha sin icono de teclado: " + text);
            StringAssert.Contains("<sprite", InputPrompts.Display(text, true), "Ficha sin icono de mando: " + text);
        }
    }
}

public class ArreglosPuebloTests : LevelTestBase
{
    protected override string LevelScene => "Nivel07_Aldea";

    [UnityTest]
    public IEnumerator En_el_pueblo_Adan_camina_cansado_y_no_corre()
    {
        yield return LoadLevel();
        Assert.IsFalse(player.CanSprint, "En el pueblo no se puede correr.");
        Assert.AreEqual(0.6f, player.LevelSpeedMultiplier, 0.001f, "Camina al 60 % de la velocidad normal.");
        Assert.IsNotNull(Object.FindFirstObjectByType<ControlsPanel>(), "El nivel muestra su panel de controles.");
    }
}

public class ArreglosBosqueTests : LevelTestBase
{
    protected override string LevelScene => "Nivel05_Bosque";

    [UnityTest]
    public IEnumerator La_barra_del_Pulso_se_vacia_al_usarlo_y_se_llena_con_la_recarga()
    {
        yield return LoadLevel();
        LightPulseMeter meter = Object.FindFirstObjectByType<LightPulseMeter>();
        Assert.IsNotNull(meter, "Los niveles con Pulso tienen la barra de recarga.");
        Assert.IsTrue(meter.IsReady, "Al empezar está llena.");

        LightPulse pulse = player.GetComponent<LightPulse>();
        Assert.IsTrue(pulse.Trigger());
        yield return null;
        Assert.Less(meter.Fill, 0.2f, "Al usar el Pulso la barra se vacía.");
        Assert.IsFalse(meter.IsReady);

        yield return new WaitForSeconds(pulse.Cooldown + 0.2f);
        Assert.IsTrue(meter.IsReady, "Tras la recarga vuelve a estar llena y encendida.");
    }

    [UnityTest]
    public IEnumerator La_barra_y_el_panel_se_esconden_cuando_una_cinematica_oculta_el_HUD()
    {
        yield return LoadLevel();
        LightPulseMeter meter = Object.FindFirstObjectByType<LightPulseMeter>();
        ControlsPanel panel = Object.FindFirstObjectByType<ControlsPanel>();
        GameEvents.RaiseHudHidden(); // lo lanza la caída final del nivel 9
        yield return null;
        Assert.IsFalse(meter.gameObject.activeSelf, "La barra del Pulso desaparece con el resto del HUD.");
        Assert.IsFalse(panel.gameObject.activeSelf, "El panel de controles también.");
    }

    [UnityTest]
    public IEnumerator El_bosque_tiene_NavMesh_para_los_lobos()
    {
        yield return LoadLevel();
        ShadowWolf wolf = Object.FindFirstObjectByType<ShadowWolf>();
        Assert.IsNotNull(wolf);
        Assert.IsTrue(UnityEngine.AI.NavMesh.SamplePosition(wolf.transform.position, out _, 2.5f, UnityEngine.AI.NavMesh.AllAreas),
            "La guarida del lobo está sobre la NavMesh horneada (rodea troncos y rocas).");
    }
}

public class SelectorNivelesTests : InputTestFixture
{
    [UnityTest]
    public IEnumerator El_menu_tiene_selector_con_los_nueve_niveles()
    {
        yield return SceneManager.LoadSceneAsync("MenuInicio");
        yield return null;
        MainMenu menu = Object.FindFirstObjectByType<MainMenu>();
        Assert.AreEqual(9, menu.LevelScenes.Length, "Nueve niveles en el selector.");
        Assert.AreEqual("Intro_Nivel01", menu.LevelScenes[0], "El nivel 1 entra por su introducción.");
        Assert.AreEqual("Nivel09_SaltoDeFe", menu.LevelScenes[8]);

        menu.OpenLevelSelect();
        Assert.IsTrue(menu.IsLevelSelectOpen);
        menu.CloseLevelSelect();
        Assert.IsFalse(menu.IsLevelSelectOpen);

        PlayerProgress.Attempts = 3;
        menu.PlayLevel("Nivel03_Observatorio");
        yield return null;
        yield return null;
        Assert.AreEqual("Nivel03_Observatorio", SceneManager.GetActiveScene().name, "La tarjeta carga su nivel.");
        Assert.AreEqual(0, PlayerProgress.Attempts, "Elegir un nivel empieza una partida nueva.");
    }
}
