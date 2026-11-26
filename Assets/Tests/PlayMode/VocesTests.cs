using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>
/// QUÉ HACE
///   Pruebas de las voces: cada nivel tiene su reproductor con la librería, los textos que salen en pantalla
///   tienen voz y suenan al publicarse, otro personaje espera su turno sin cortar al que habla, y los coros (los
///   cuatro hermanos, "Aún no quieres irte") son un único audio ya mezclado.
///
/// POR QUÉ EXISTE
///   La voz se busca por el texto exacto: si alguien cambia una frase en el constructor y no regenera las voces,
///   la frase se queda muda sin avisar. Estas pruebas lo detectan.
///
/// CÓMO SE USA
///   Test Runner > PlayMode, después de construir los niveles y la librería (Fragmento > Voces).
///   No comprueba que se oiga (en batchmode puede no haber dispositivo de audio), sino qué se reproduce.
/// </summary>
public class VocesTests : LevelTestBase
{
    protected override string LevelScene => "Nivel09_SaltoDeFe";

    [UnityTest]
    public IEnumerator Los_textos_del_nivel_tienen_voz_y_suenan_al_mostrarse()
    {
        yield return LoadLevel();
        VoicePlayer voices = Object.FindFirstObjectByType<VoicePlayer>();
        Assert.IsNotNull(voices, "Cada nivel debe tener su objeto Voces.");
        Assert.IsNotNull(voices.Library, "El reproductor debe tener la librería de voces.");

        var texts = new List<string>();
        foreach (Fragment fragment in Object.FindObjectsByType<Fragment>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            texts.Add(fragment.Data.Message);
        }
        texts.Add("Aún no quieres irte");
        texts.Add("El portal está abierto.");

        foreach (string text in texts)
        {
            Assert.IsTrue(voices.Library.TryGet(text, out _), "Sin voz (regenerar con Fragmento > Voces): " + text);
        }

        GameEvents.RaiseMessageRequested(texts[0]);
        yield return null;
        Assert.AreEqual(VoiceLibrary.Normalize(texts[0]), voices.LastSpoken, "El mensaje del HUD debe sonar con su voz.");

        voices.Stop(); // otro personaje esperaría su turno: se corta para probarlo enseguida
        GameEvents.RaiseSubtitleShown("Mi niño…");
        yield return null;
        Assert.AreEqual("Mi niño…", voices.LastSpoken, "Los subtítulos de los recuerdos también tienen voz.");
    }

    [UnityTest]
    public IEnumerator Otro_personaje_espera_su_turno_y_no_corta_al_que_habla()
    {
        yield return LoadLevel();
        VoicePlayer voices = Object.FindFirstObjectByType<VoicePlayer>();
        voices.Stop();
        string narrator = Object.FindFirstObjectByType<Fragment>().Data.Message;

        GameEvents.RaiseMessageRequested(narrator);
        yield return null;
        Assume.That(voices.IsSpeaking, "Sin dispositivo de audio no suena nada: no se puede probar el turno.");

        GameEvents.RaiseMessageRequested("Ahí estaban. Siempre estuvieron ahí."); // Adán
        yield return null;
        Assert.AreEqual(VoiceLibrary.Normalize(narrator), voices.LastSpoken, "El narrador no debe cortarse.");
        Assert.AreEqual(1, voices.QueuedCount, "Adán espera su turno.");
    }

    [UnityTest]
    public IEnumerator Los_coros_son_una_sola_voz_ya_mezclada_y_sincronizada()
    {
        yield return LoadLevel();
        VoiceLibrary library = Object.FindFirstObjectByType<VoicePlayer>().Library;

        // Los hermanos y "Aún no quieres irte…" vienen del generador como un solo audio estéreo (cuatro copias de
        // la misma voz con distinto tono y la misma duración): en Unity son una capa a tono normal.
        foreach (string text in new[] { "¡Adán! ¡Ven a jugar al río!", "Aún no quieres irte…", "Aún no quieres irte" })
        {
            Assert.IsTrue(library.TryGet(text, out VoiceEntry chorus), "Sin voz: " + text);
            Assert.AreEqual(1, chorus.layers.Length, "Un solo audio, ya mezclado: " + text);
            Assert.AreEqual(1f, chorus.layers[0].pitch, 0.001f, "Sin cambiar el tono en Unity (cambiaría la velocidad): " + text);
            Assert.AreEqual(2, chorus.layers[0].clip.channels, "El coro se reparte en estéreo: " + text);
        }
    }
}
