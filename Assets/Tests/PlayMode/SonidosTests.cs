using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>
/// QUÉ HACE
///   Pruebas de los efectos de sonido en el Nivel 5 (bosque): Kael humano da pasos al caminar, los lobos tienen
///   aullidos y el árbol-puente sus sonidos, y los efectos bajan de volumen mientras habla una voz.
///
/// POR QUÉ EXISTE
///   Los sonidos se asignan en el constructor: si falta un clip o una fuente, el nivel se construye igual pero mudo.
///   Estas pruebas lo detectan. No comprueban que se oiga (en batchmode puede no haber audio), sino la lógica.
///
/// CÓMO SE USA
///   Test Runner > PlayMode, después de construir los niveles (Assets/Audio/Efectos debe estar completo).
/// </summary>
public class SonidosTests : LevelTestBase
{
    protected override string LevelScene => "Nivel05_Bosque";

    [UnityTest]
    public IEnumerator Kael_da_pasos_al_caminar()
    {
        yield return LoadLevel();
        Footsteps steps = player.GetComponent<Footsteps>();
        Assert.IsNotNull(steps, "Kael humano debe tener pasos.");

        yield return new WaitForSeconds(0.5f);
        Press(keyboard.wKey);
        yield return new WaitForSeconds(1.5f);
        Release(keyboard.wKey);

        Assert.Greater(steps.StepCount, 3, "Caminando 1.5 s (unos 10 m) debe dar varios pasos.");
    }

    [UnityTest]
    public IEnumerator Los_lobos_y_el_arbol_tienen_sonido()
    {
        yield return LoadLevel();
        foreach (ShadowWolf wolf in Object.FindObjectsByType<ShadowWolf>(FindObjectsSortMode.None))
        {
            Assert.IsNotNull(wolf.GetComponent<SfxSource>(), wolf.name + " sin fuente de sonido.");
        }

        FallingTreeBridge tree = Object.FindFirstObjectByType<FallingTreeBridge>();
        Assert.IsNotNull(tree.GetComponent<SfxSource>(), "El árbol-puente debe sonar al caer.");
        Assert.IsNotNull(Object.FindFirstObjectByType<GameSounds>(), "Cada nivel tiene los sonidos del juego (fragmento, pulso).");
    }

    [UnityTest]
    public IEnumerator Los_efectos_bajan_mientras_habla_una_voz()
    {
        yield return LoadLevel();
        SfxSource sfx = player.GetComponent<SfxSource>();
        Object.FindFirstObjectByType<VoicePlayer>().enabled = false; // que una voz real no cambie el estado a mitad

        GameEvents.RaiseVoiceSpeakingChanged(true);
        yield return new WaitForSeconds(0.5f);
        Assert.Less(sfx.CurrentDuck, 0.3f, "Con una voz sonando, los efectos se apartan.");

        GameEvents.RaiseVoiceSpeakingChanged(false);
        yield return new WaitForSeconds(0.5f);
        Assert.AreEqual(1f, sfx.CurrentDuck, 0.01f, "Al terminar la voz recuperan su volumen.");
    }
}
