using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>
/// QUÉ HACE
///   Pruebas de los niveles 3 y 4 (Observatorio y Las Raíces de la Granja).
///   Comunes: la escena tiene fragmentos con suelo, vidas y portal; Kael tiene la forma de su etapa; los siete
///   fragmentos abren el portal; y los saltos normales de la ruta son posibles.
///   Propias de cada nivel: su dinámica (órbitas e ingravidez, hongos y hojas) y su peligro
///   (haz que barre, zarzas), además de la capa visual de agua y cascadas en Nivel 4.
///
/// POR QUÉ EXISTE
///   Cada nivel tiene ahora su propio recorrido. Estas pruebas son la red de seguridad:
///   comprueban que las piezas funcionan y que ningún salto anotado pide más de lo que Kael salta.
///
/// CÓMO SE USA
///   Test Runner > PlayMode, después de Fragmento > Construir Nivel 3 / 4 (cada nivel con su menú).
/// </summary>
public abstract class NivelesTematicosTestsBase : LevelTestBase
{
    /// <summary>Partes de Kael (hijos de "Visual") que debe tener en este nivel.</summary>
    protected abstract string[] KaelParts { get; }

    /// <summary>Altura esperada del CharacterController de Kael.</summary>
    protected abstract float KaelHeight { get; }

    /// <summary>True si Kael conserva los anillos orbitales (solo el nivel 3).</summary>
    protected abstract bool ExpectRings { get; }

    [UnityTest]
    public IEnumerator La_escena_tiene_fragmentos_vidas_y_portal()
    {
        yield return LoadLevel();

        for (int id = 1; id <= 7; id++)
        {
            Fragment fragment = FindFragment(id);
            Assert.IsNotNull(fragment, "Falta el fragmento " + id);
            Assert.IsTrue(Physics.Raycast(fragment.transform.position, Vector3.down, 3f, ~0, QueryTriggerInteraction.Ignore),
                "El fragmento " + id + " flota: no hay suelo a menos de 3 m.");
        }

        Assert.IsNotNull(Object.FindFirstObjectByType<LivesManager>());
        Assert.IsNotNull(Object.FindFirstObjectByType<LivesDisplay>());
        Assert.IsNotNull(Object.FindFirstObjectByType<ExitPortal>());
    }

    [UnityTest]
    public IEnumerator Kael_tiene_la_forma_de_su_etapa()
    {
        yield return LoadLevel();

        foreach (string part in KaelParts)
        {
            Assert.IsNotNull(player.transform.Find("Visual/" + part), "A Kael le falta la parte '" + part + "'.");
        }

        Assert.AreEqual(KaelHeight, controller.height, 0.01f, "Altura del CharacterController de Kael.");
        Assert.AreEqual(ExpectRings, Object.FindFirstObjectByType<OrbitRings>() != null, "Anillos orbitales de Kael.");
    }

    [UnityTest]
    public IEnumerator Kael_empieza_sobre_suelo_firme()
    {
        yield return LoadLevel();
        yield return new WaitForSeconds(0.6f);
        Assert.IsTrue(player.IsGrounded, "Kael debe aparecer sobre el suelo de la primera zona.");
    }

    [UnityTest]
    public IEnumerator Los_siete_fragmentos_abren_el_portal()
    {
        yield return CollectAllFragments();

        ExitPortal portal = Object.FindFirstObjectByType<ExitPortal>();
        Assert.IsTrue(portal.IsOpen, "Con los siete fragmentos el portal debe abrirse.");
    }

    // El constructor anota cada salto normal del recorrido en Nivel/Ruta (Desde, Hasta). Con todos los eventos
    // ya ejecutados, los dos extremos deben tener suelo y el salto no debe pedir más de 3 m de largo ni 1.3 m de alto
    // (Kael salta 1.8 m de alto y unos 4.9 m de largo: queda margen).
    [UnityTest]
    public IEnumerator Los_saltos_de_la_ruta_son_posibles()
    {
        yield return CollectAllFragments();

        GameObject route = GameObject.Find("Nivel/Ruta");
        Assert.IsNotNull(route, "El nivel no tiene marcadores de ruta.");
        Assert.Greater(route.transform.childCount, 0, "La ruta no tiene saltos anotados.");

        foreach (Transform jump in route.transform)
        {
            Vector3 from = jump.Find("Desde").position;
            Vector3 to = jump.Find("Hasta").position;

            Assert.IsTrue(HasGround(from), jump.name + ": no hay suelo en el punto de despegue " + from);
            Assert.IsTrue(HasGround(to), jump.name + ": no hay suelo en el punto de aterrizaje " + to);

            float rise = to.y - from.y;
            Vector3 flat = to - from;
            flat.y = 0f;
            Assert.LessOrEqual(rise, 1.3f, jump.name + ": sube demasiado.");
            Assert.LessOrEqual(flat.magnitude, 3f, jump.name + ": el hueco es demasiado largo.");
        }
    }

    // ------------------------------------------------------------------ Ayudas

    protected IEnumerator CollectAllFragments()
    {
        yield return LoadLevel();

        for (int id = 1; id <= 7; id++)
        {
            CollectFragment(id);
            yield return WaitForControl(1.5f);
        }

        yield return new WaitForSeconds(5f); // las cadenas largas terminan de crecer
    }

    /// <summary>Recoge un fragmento y espera a que termine su evento y Kael recupere el control.</summary>
    protected IEnumerator CollectAndWait(int id)
    {
        CollectFragment(id);
        yield return WaitForControl(1.5f);
        yield return new WaitForSeconds(2f);
    }

    protected static bool HasGround(Vector3 point)
    {
        return Physics.Raycast(point + Vector3.up * 0.5f, Vector3.down, 1.2f, ~0, QueryTriggerInteraction.Ignore);
    }

    /// <summary>Apaga todos los peligros menos el que se llama "name". Usar con LoadLevel(true).</summary>
    protected static T OnlyHazard<T>(string name) where T : Hazard
    {
        T chosen = null;
        foreach (Hazard hazard in Object.FindObjectsByType<Hazard>(FindObjectsSortMode.None))
        {
            if (hazard.name == name && hazard is T typed)
            {
                chosen = typed;
            }
            else
            {
                hazard.enabled = false;
            }
        }

        Assert.IsNotNull(chosen, "No se encontró " + name);
        return chosen;
    }

    protected static T FindByName<T>(string name) where T : Component
    {
        foreach (T item in Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (item.name == name)
            {
                return item;
            }
        }

        Assert.Fail("No se encontró " + name);
        return null;
    }

    /// <summary>Cuenta las muertes de Kael durante "seconds" segundos (o hasta la primera, si stopAtFirst).</summary>
    protected IEnumerator CountDeaths(float seconds, bool stopAtFirst, System.Action<int> result)
    {
        int deaths = 0;
        System.Action counter = () => deaths++;
        GameEvents.PlayerDied += counter;

        float remaining = seconds;
        while (remaining > 0f && !(stopAtFirst && deaths > 0))
        {
            remaining -= Time.deltaTime;
            yield return null;
        }

        GameEvents.PlayerDied -= counter;
        result(deaths);
    }

    /// <summary>Altura máxima que alcanza Kael durante "seconds" segundos.</summary>
    protected IEnumerator MaxHeight(float seconds, System.Action<float> result)
    {
        float max = player.transform.position.y;
        float remaining = seconds;
        while (remaining > 0f)
        {
            remaining -= Time.deltaTime;
            max = Mathf.Max(max, player.transform.position.y);
            yield return null;
        }

        result(max);
    }
}

/// <summary>Nivel 3, Observatorio en ruinas: órbitas, campo de ingravidez y haces que barren.</summary>
public class Nivel03Tests : NivelesTematicosTestsBase
{
    protected override string LevelScene => "Nivel03_Observatorio";
    protected override string[] KaelParts => new[] { "Torso", "Cabeza" };
    protected override float KaelHeight => 1.25f;
    protected override bool ExpectRings => true;

    [UnityTest]
    public IEnumerator Las_orbitas_giran_solo_tras_el_fragmento_3()
    {
        yield return LoadLevel();
        OrbitPlatformActivate orbit = FindByName<OrbitPlatformActivate>("Orbita A");
        Vector3 start = orbit.transform.position;
        Assert.IsFalse(orbit.IsMoving);

        yield return CollectAndWait(3);

        Assert.IsTrue(orbit.IsMoving, "Tras el fragmento 3 la plataforma debe girar.");
        Assert.Greater(Vector3.Distance(start, orbit.transform.position), 1f, "La plataforma debe haberse movido.");
        Assert.AreEqual(start.y, orbit.transform.position.y, 0.05f, "La órbita no cambia de altura.");
    }

    [UnityTest]
    public IEnumerator El_campo_de_ingravidez_alarga_el_salto()
    {
        yield return LoadLevel();
        Assert.AreEqual(0, Object.FindObjectsByType<LowGravityZone>(FindObjectsSortMode.None).Length, "El campo está apagado hasta el fragmento 4.");

        yield return CollectAndWait(4);

        // Borde oeste de la Terraza norte (suelo en y = 5), dentro del campo.
        Teleport(new Vector3(-10.5f, 5.05f, 78f));
        yield return new WaitForSeconds(0.6f);
        Assert.IsTrue(player.IsGrounded);

        float max = 0f;
        Press(keyboard.spaceKey);
        yield return MaxHeight(2.5f, value => max = value);
        Release(keyboard.spaceKey);

        Assert.Greater(max - 5f, 3f, "Dentro del campo el salto debe superar los 3 m (el normal llega a 1.8 m).");
    }

    [UnityTest]
    public IEnumerator El_haz_mata_dentro_de_su_alcance()
    {
        yield return LoadLevel(true);
        OnlyHazard<SweepingBeam>("Haz de la terraza sur");

        Teleport(new Vector3(0f, 2.05f, 38f)); // a 5 m del centro: el haz (8 m) pasa por aquí una vez por vuelta
        int deaths = 0;
        yield return CountDeaths(13f, true, value => deaths = value);
        Assert.GreaterOrEqual(deaths, 1, "El haz debe matar a Kael si no lo salta.");
    }

    [UnityTest]
    public IEnumerator El_haz_no_mata_fuera_de_su_alcance()
    {
        yield return LoadLevel(true);
        OnlyHazard<SweepingBeam>("Haz de la terraza sur");

        Teleport(new Vector3(0f, 2.05f, 42.4f)); // a 9.4 m del centro: fuera del haz
        int deaths = 0;
        yield return CountDeaths(12f, false, value => deaths = value);
        Assert.AreEqual(0, deaths);
    }
}

/// <summary>Nivel 4, Las Raíces de la Granja: hongos de rebote, hojas que se derrumban, zarzas, agua inferior y cascadas.</summary>
public class Nivel04Tests : NivelesTematicosTestsBase
{
    protected override string LevelScene => "Nivel04_Jardin";
    protected override string[] KaelParts => new[] { "Torso", "Cabeza", "Brazo izquierdo", "Brazo derecho", "Pierna izquierda", "Pierna derecha" };
    protected override float KaelHeight => 1.55f;
    protected override bool ExpectRings => false;

    [UnityTest]
    public IEnumerator El_nivel_tiene_agua_cascadas_narrativa_y_enlaza_al_nivel_5_bosque()
    {
        yield return LoadLevel();

        GameObject water = GameObject.Find("Nivel/Agua del rio");
        Assert.IsNotNull(water, "Debe existir la lámina visual 'Agua del rio'.");
        Assert.IsNull(water.GetComponent<Collider>(), "El agua visual no debe tener collider.");
        Assert.IsNull(water.GetComponent<TideWater>(), "El Nivel 4 no debe tener marea letal (TideWater).");
        Assert.Less(water.transform.position.y, -1f, "El agua debe quedar claramente por debajo de las plataformas (y = 0).");
        Assert.AreEqual(0, Object.FindObjectsByType<TideWater>(FindObjectsSortMode.None).Length, "No debe haber TideWater en Nivel 4.");

        Assert.IsNotNull(GameObject.Find("Nivel/Gran cascada"), "Debe existir la gran cascada visual.");
        Assert.IsNotNull(GameObject.Find("Nivel/Cascada O 1"), "Debe existir al menos una cascada lateral.");
        Assert.IsNotNull(Object.FindFirstObjectByType<LevelHint>(), "Debe existir LevelHint ambiental.");

        EndScreen endScreen = Object.FindFirstObjectByType<EndScreen>();
        Assert.IsNotNull(endScreen);
        Assert.AreEqual("Las Raíces", Object.FindFirstObjectByType<LevelIntroCard>().Title, "El nombre del nivel sale al empezar, en la tarjeta.");
        Assert.AreEqual("Las Raíces", endScreen.Title);
        Assert.AreEqual("Ya sabes quién eres, Adán. Pero...", endScreen.Subtitle);
        Assert.AreEqual("Intro_Nivel05", endScreen.NextSceneName);

        Assert.IsNotNull(GameObject.Find("Nivel/Estatua de la plaza A"), "La escultura del padre al inicio debe conservarse.");
        GameObject family = GameObject.Find("Nivel/Esculturas de la familia");
        Assert.IsNotNull(family, "Deben existir las esculturas verdes de la madre y los 4 hermanos.");
        Assert.AreEqual(5, family.transform.childCount, "La madre y los 4 hermanos suman 5 esculturas.");
        Assert.AreEqual(0, family.GetComponentsInChildren<Collider>(true).Length, "Las esculturas familiares son solo visuales (sin colliders).");

        FragmentData f7 = FindFragment(7).Data;
        Assert.IsTrue(f7.HasSequence, "El fragmento 7 de Nivel 4 debe tener secuencia de diálogos.");
        Assert.AreEqual(3, f7.SequenceLines.Length, "El fragmento 7 debe tener 3 líneas (Adán, Mamá, Adán).");
        Assert.AreEqual(DialogueSpeaker.Mama, f7.SequenceLines[1].speaker);
        StringAssert.Contains("Adán", f7.SequenceLines[1].text);
    }

    [UnityTest]
    public IEnumerator Los_hongos_despiertan_con_el_fragmento_2_y_lanzan_a_Kael()
    {
        yield return LoadLevel();
        Assert.AreEqual(0, Object.FindObjectsByType<BouncePad>(FindObjectsSortMode.None).Length, "Los hongos están apagados hasta el fragmento 2.");

        yield return CollectAndWait(2);
        BouncePad pad = FindByName<BouncePad>("Hongo de rebote A");
        Assert.IsTrue(pad.gameObject.activeInHierarchy);

        Teleport(pad.transform.position + Vector3.up * 0.05f);
        float max = 0f;
        yield return MaxHeight(2f, value => max = value);

        Assert.GreaterOrEqual(pad.Bounces, 1);
        Assert.Greater(max, 5.5f, "El rebote debe superar la altura de la Terraza alta (5 m).");
    }

    [UnityTest]
    public IEnumerator La_hoja_de_piedra_se_derrumba_y_vuelve()
    {
        yield return LoadLevel();
        CrumblingPlatform leaf = FindByName<CrumblingPlatform>("Hoja de piedra 1");

        Teleport(leaf.transform.position + Vector3.up * 0.35f);
        yield return new WaitForSeconds(0.5f);
        Assert.IsTrue(leaf.IsShaking, "Al pisarla, la hoja debe temblar.");

        // Se mira cada fotograma: al caer la hoja, Kael cae al valle, muere y la hoja reaparece enseguida.
        bool fell = false;
        float timeout = 1.5f;
        while (!fell && timeout > 0f)
        {
            timeout -= Time.deltaTime;
            fell = !leaf.IsSolid;
            yield return null;
        }
        Assert.IsTrue(fell, "Tras el aviso, la hoja debe caer.");

        yield return new WaitForSeconds(3.3f);
        Assert.IsTrue(leaf.IsSolid, "La hoja debe volver a aparecer.");
    }

    [UnityTest]
    public IEnumerator Las_zarzas_matan_solo_a_quien_esta_encima()
    {
        yield return LoadLevel(true);
        ThornPatch patch = OnlyHazard<ThornPatch>("Zarzas fila A 2");

        // Al lado del parche (1.5 m fuera): un ciclo entero sin morir.
        Teleport(patch.transform.position + new Vector3(-3f, 0.05f, 0f));
        int deaths = 0;
        yield return CountDeaths(6f, false, value => deaths = value);
        Assert.AreEqual(0, deaths, "Fuera del parche las zarzas no matan.");

        // Encima: muere en cuanto brotan.
        Teleport(patch.transform.position + Vector3.up * 0.05f);
        yield return CountDeaths(6f, true, value => deaths = value);
        Assert.GreaterOrEqual(deaths, 1, "Encima del parche las zarzas deben matar al brotar.");
    }

    [UnityTest]
    public IEnumerator El_interludio_Intro_Nivel05_usa_voz_de_Conciencia_y_enlaza_a_Nivel05()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Intro_Nivel05");
        yield return null;
        yield return null;

        Camera cam = Camera.main;
        Assert.IsNotNull(cam, "Intro_Nivel05 debe tener Main Camera.");
        Assert.AreEqual(CameraClearFlags.SolidColor, cam.clearFlags);
        Assert.AreEqual(Color.black, cam.backgroundColor);

        VoicePlayer voicePlayer = Object.FindFirstObjectByType<VoicePlayer>();
        Assert.IsNotNull(voicePlayer, "Intro_Nivel05 debe usar VoicePlayer (voz de la Conciencia).");

        IntroNivel01Sequence sequence = Object.FindFirstObjectByType<IntroNivel01Sequence>();
        Assert.IsNotNull(sequence, "Intro_Nivel05 debe tener IntroNivel01Sequence.");
        Assert.IsTrue(sequence.UseVoiceInsteadOfBlip, "Intro_Nivel05 debe usar voz y no blips.");
        Assert.AreEqual(DialogueSpeaker.Conciencia, sequence.Speaker);
        Assert.AreEqual("Nivel05_Bosque", sequence.NextSceneName);
        Assert.AreEqual(3, sequence.Lines.Length);
        Assert.AreEqual("Ya sabes quién eras...", sequence.Lines[0]);
        Assert.AreEqual("Pero... ¿ya sabes quién eres realmente?", sequence.Lines[1]);
        Assert.AreEqual("Lo siento, Adán. De verdad lo siento... pero tienes que recordarlo.", sequence.Lines[2]);
    }
}
