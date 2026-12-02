using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>
/// QUÉ HACE
///   Pruebas de los niveles 5, 6 y 7 (Bosque del Crepúsculo, Ciudad Dormida y Aldea de Brumavieja) y los niveles finales.
///   Comunes: fragmentos con suelo, Kael humano con sus articulaciones, los siete fragmentos abren el portal y el
///   camino principal se puede caminar. Propias: el Pulso de luz, los faros, la hierba alta, los lobos, las
///   lianas y el arroyo (nivel 5); tirolinas, reflectores, montacargas y grúa (nivel 6); el puente levadizo, los faroles,
///   los Ecos, la escalera, el montacargas y el velorio de la iglesia con sus escalones al tejado (nivel 7).
///
/// POR QUÉ EXISTE
///   Estos niveles ya no son islas con saltos medidos sino terreno continuo: la red de seguridad cambia de
///   "¿el salto es posible?" a "¿hay suelo y la pendiente se puede caminar a lo largo del camino?".
///
/// CÓMO SE USA
///   Test Runner > PlayMode, después de Fragmento > Construir Nivel 5, Construir Nivel 6 y Construir Nivel 7.
/// </summary>
public abstract class NivelesRealesTestsBase : LevelTestBase
{
    /// <summary>Partes propias de la etapa (rutas bajo "Visual").</summary>
    protected abstract string[] KaelParts { get; }

    /// <summary>True en los niveles donde Adán usa un modelo 3D Humanoid (Y Bot en 5 y 6, extranjero en 7, niño en 8, salto en 9).</summary>
    protected virtual bool UsesYBotMannequin => false;

    /// <summary>Nombre del modelo 3D bajo "Visual" y cuántas mallas trae como mínimo.</summary>
    protected virtual string HumanoidModelName => "Adan_Maniqui";
    protected virtual int HumanoidMinRenderers => 2;

    /// <summary>Dónde probar la carrera (x, z) si al norte del inicio hay un fragmento (lo recogería y bloquearía el control).</summary>
    protected virtual Vector2? SprintTestStart => null;

    /// <summary>Fragmentos que flotan a propósito en el aire (se atrapan saltando): no se les exige suelo debajo.</summary>
    protected virtual int[] AirborneFragments => new int[0];

    /// <summary>True si el nivel cierra con un Portal de Salida estándar; false si cierra con secuencia especial (Nivel 9).</summary>
    protected virtual bool HasExitPortal => true;

    /// <summary>Cuántos fragmentos activan los tramos caminables antes de probar Nivel/Camino.</summary>
    protected virtual int WalkableFragmentsCount => 7;

    [UnityTest]
    public IEnumerator La_escena_tiene_fragmentos_vidas_y_portal()
    {
        yield return LoadLevel();

        for (int id = 1; id <= 7; id++)
        {
            Fragment fragment = FindFragment(id);
            Assert.IsNotNull(fragment, "Falta el fragmento " + id);
            if (System.Array.IndexOf(AirborneFragments, id) >= 0)
            {
                continue;
            }

            Assert.IsTrue(Physics.Raycast(fragment.transform.position, Vector3.down, 3f, ~0, QueryTriggerInteraction.Ignore),
                "El fragmento " + id + " flota: no hay suelo a menos de 3 m.");
        }

        Assert.IsNotNull(Object.FindFirstObjectByType<LivesManager>());
        if (HasExitPortal)
        {
            Assert.IsNotNull(Object.FindFirstObjectByType<ExitPortal>());
        }
        else
        {
            Assert.IsNotNull(Object.FindFirstObjectByType<FallFinaleSequence>(), "El nivel sin portal debe tener FallFinaleSequence.");
            Assert.IsNotNull(Object.FindFirstObjectByType<FinalCredits>(), "El nivel final debe tener FinalCredits.");
        }
    }

    [UnityTest]
    public IEnumerator Kael_es_humano_y_tiene_sus_habilidades()
    {
        yield return LoadLevel();

        if (UsesYBotMannequin)
        {
            Transform mannequin = player.transform.Find("Visual/" + HumanoidModelName);
            Assert.IsNotNull(mannequin, "Adán debe usar el modelo 3D Visual/" + HumanoidModelName + ".");
            Assert.AreEqual(0, mannequin.GetComponentsInChildren<Collider>(true).Length, "El modelo visual no debe tener Colliders propios.");
            Animator anim = mannequin.GetComponentInChildren<Animator>(true);
            Assert.IsNotNull(anim, "Adán debe tener Animator Humanoid.");
            Assert.AreEqual(1, player.GetComponentsInChildren<Animator>(true).Length, "No debe haber Animators duplicados en el jugador.");
            Assert.IsNotNull(anim.avatar, "El Animator debe tener Avatar asignado.");
            Assert.IsTrue(anim.avatar.isHuman, "El Avatar de Adán debe ser Humanoid.");
            Assert.IsFalse(anim.applyRootMotion, "applyRootMotion debe estar desactivado.");
            Assert.IsNotNull(anim.runtimeAnimatorController, "El Animator debe tener Adan_Locomotion asignado.");
            Assert.IsNotNull(player.GetComponent<PlayerVisualAnimator>(), "Adán debe tener PlayerVisualAnimator.");

            Renderer[] renderers = mannequin.GetComponentsInChildren<Renderer>(true);
            Assert.GreaterOrEqual(renderers.Length, HumanoidMinRenderers, "Al modelo le faltan mallas.");
            foreach (Renderer r in renderers)
            {
                foreach (Material m in r.sharedMaterials)
                {
                    Assert.IsNotNull(m);
                    Assert.AreEqual("Universal Render Pipeline/Lit", m.shader.name, "Cero shaders no-URP en Adán.");
                }
            }

            // Todos los fragmentos del nivel deben tener FragmentData asignado; recoger F1 suma al contador y muestra diálogo.
            FragmentManager fragmentManager = Object.FindFirstObjectByType<FragmentManager>();
            HUDController hud = Object.FindFirstObjectByType<HUDController>();
            for (int id = 1; id <= 7; id++)
            {
                Fragment f = FindFragment(id);
                Assert.IsNotNull(f, "Debe existir Fragmento " + id);
                Assert.IsNotNull(f.Data, "Fragmento " + id + " no debe tener FragmentData == null.");
            }
            string expectedF1Message = FindFragment(1).Data.Message;
            CollectFragment(1);
            yield return WaitForControl(1.5f);
            Assert.AreEqual(1, fragmentManager.CollectedCount, "Recoger F1 debe incrementar el contador.");
            StringAssert.Contains(expectedF1Message, hud.CurrentMessage, "Recoger F1 debe mostrar su diálogo en el HUD.");
        }
        else
        {
            string[] common =
            {
                "Cadera/Torso/Cabeza/Cara", "Cadera/Torso/Cabeza/Pelo", "Cadera/Torso/Brazo izquierdo/Antebrazo izquierdo",
                "Cadera/Muslo izquierdo/Pantorrilla izquierda", "Cadera/Muslo derecho/Pantorrilla derecha",
            };
            foreach (string part in common)
            {
                Assert.IsNotNull(player.transform.Find("Visual/" + part), "A Kael le falta '" + part + "'.");
            }

            foreach (string part in KaelParts)
            {
                Assert.IsNotNull(player.transform.Find("Visual/" + part), "A Kael le falta '" + part + "'.");
            }

            Assert.IsNotNull(player.GetComponent<KaelAnimator>(), "Kael debe tener su animación.");
        }

        Assert.AreEqual(1.75f, controller.height, 0.01f);
        Assert.IsNotNull(player.GetComponent<LightPulse>(), "Kael debe tener el Pulso de luz.");
    }

    [UnityTest]
    public IEnumerator Adan_corre_in_place_sin_separarse_de_su_centro()
    {
        yield return LoadLevel();
        if (!UsesYBotMannequin)
        {
            yield break;
        }

        if (SprintTestStart.HasValue)
        {
            yield return DropAt(SprintTestStart.Value.x, SprintTestStart.Value.y);
        }

        Animator anim = player.GetComponentInChildren<Animator>(true);
        Transform hips = anim.GetBoneTransform(HumanBodyBones.Hips);
        Assert.IsNotNull(hips, "El Avatar Humanoid debe resolver HumanBodyBones.Hips.");

        Press(keyboard.wKey);
        yield return null;
        Press(keyboard.leftShiftKey);

        float maxDrift = 0f;
        for (float t = 0f; t < 1.5f; t += Time.deltaTime)
        {
            float drift = FlatDistance(hips.position, player.transform.position);
            if (drift > maxDrift)
            {
                maxDrift = drift;
            }
            yield return null;
        }

        Release(keyboard.leftShiftKey);
        Release(keyboard.wKey);
        Assert.Less(maxDrift, 0.35f, "Al correr 1.5 s, la cadera de Adán debe mantenerse In Place (< 0.35 m de su centro).");
    }

    [UnityTest]
    public IEnumerator Kael_empieza_en_el_suelo_y_corre_con_shift()
    {
        yield return LoadLevel();
        yield return new WaitForSeconds(0.8f);
        Assert.IsTrue(player.IsGrounded, "Kael debe aparecer sobre el suelo.");
        if (SprintTestStart.HasValue)
        {
            yield return DropAt(SprintTestStart.Value.x, SprintTestStart.Value.y);
        }

        Press(keyboard.wKey);
        yield return new WaitForSeconds(1f);
        float walking = player.HorizontalSpeed;
        Press(keyboard.leftShiftKey);
        yield return new WaitForSeconds(1f);
        float running = player.HorizontalSpeed;
        if (!player.CanSprint)
        {
            // El pueblo: Adán va cansado, no corre aunque se pulse Shift.
            Release(keyboard.leftShiftKey);
            Release(keyboard.wKey);
            Assert.IsFalse(player.IsSprinting, "En este nivel no se puede correr.");
            Assert.AreEqual(walking, running, 0.3f, "Shift no cambia la velocidad.");
            yield break;
        }

        Assert.IsTrue(player.IsSprinting);
        Release(keyboard.leftShiftKey);
        Release(keyboard.wKey);

        Assert.Greater(running, walking * 1.3f, "Con Shift Kael debe ir claramente más rápido.");
    }

    [UnityTest]
    public IEnumerator Los_siete_fragmentos_abren_el_portal()
    {
        if (!HasExitPortal)
        {
            yield return LoadLevel();
            FallFinaleSequence finale = Object.FindFirstObjectByType<FallFinaleSequence>();
            Assert.IsNotNull(finale);
            finale.SetFallDurationForTest(0.5f);
            for (int id = 1; id <= 6; id++)
            {
                CollectFragment(id);
                yield return WaitForControl(1.5f);
            }
            CollectFragment(7);
            yield return new WaitForSeconds(1.2f);
            Assert.IsTrue(finale.IsCompleted, "Tras cumplirse el tiempo de caída debe completarse la secuencia final.");
            Assert.IsTrue(Object.FindFirstObjectByType<FinalCredits>().IsShown, "Al terminar la caída deben mostrarse los créditos finales.");
            yield break;
        }

        yield return CollectAllFragments();
        Assert.IsTrue(Object.FindFirstObjectByType<ExitPortal>().IsOpen, "Con los siete fragmentos el portal debe abrirse.");
    }

    // El constructor deja en Nivel/Camino un punto cada 3 m de cada tramo andable. Con todos los eventos hechos,
    // en cada punto debe haber suelo a su altura y entre dos puntos seguidos la pendiente no pasa de 45 grados.
    [UnityTest]
    public IEnumerator El_camino_principal_se_puede_caminar()
    {
        yield return CollectFragmentsUpTo(WalkableFragmentsCount);

        GameObject path = GameObject.Find("Nivel/Camino");
        Assert.IsNotNull(path, "El nivel no tiene puntos de camino.");
        foreach (Transform stretch in path.transform)
        {
            Vector3 previous = Vector3.zero;
            for (int i = 0; i < stretch.childCount; i++)
            {
                Vector3 point = stretch.GetChild(i).position;
                bool hit = Physics.Raycast(point + Vector3.up * 2f, Vector3.down, out RaycastHit ground, 5f, ~0, QueryTriggerInteraction.Ignore);
                Assert.IsTrue(hit, stretch.name + ": no hay suelo en " + point);
                Assert.AreEqual(point.y, ground.point.y, 0.7f, stretch.name + ": algo tapa el camino en " + point);

                if (i > 0)
                {
                    Vector3 flat = point - previous;
                    float rise = Mathf.Abs(flat.y);
                    flat.y = 0f;
                    Assert.LessOrEqual(rise, flat.magnitude + 0.05f, stretch.name + ": pendiente demasiado fuerte en " + point);
                }

                previous = point;
            }
        }
    }

    // ------------------------------------------------------------------ Ayudas

    protected IEnumerator CollectAllFragments()
    {
        return CollectFragmentsUpTo(7);
    }

    protected IEnumerator CollectFragmentsUpTo(int maxId)
    {
        yield return LoadLevel();
        for (int id = 1; id <= maxId; id++)
        {
            CollectFragment(id);
            yield return WaitForControl(1.5f);
        }

        yield return new WaitForSeconds(maxId >= 7 ? 5f : 2.5f);
    }

    protected IEnumerator CollectAndWait(int id, float extraSeconds = 3f)
    {
        CollectFragment(id);
        yield return WaitForControl(1.5f);
        yield return new WaitForSeconds(extraSeconds);
    }

    /// <summary>Deja a Kael sobre el suelo en (x, z): lo suelta desde arriba y espera a que aterrice.</summary>
    protected IEnumerator DropAt(float x, float z)
    {
        Assert.IsTrue(Physics.Raycast(new Vector3(x, 60f, z), Vector3.down, out RaycastHit ground, 120f, ~0, QueryTriggerInteraction.Ignore), "No hay suelo en " + x + ", " + z);
        Teleport(ground.point + Vector3.up * 0.1f);
        yield return new WaitForSeconds(0.5f);
    }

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

    protected IEnumerator CountDeaths(float seconds, System.Action<int> result)
    {
        int deaths = 0;
        System.Action counter = () => deaths++;
        GameEvents.PlayerDied += counter;
        yield return new WaitForSeconds(seconds);
        GameEvents.PlayerDied -= counter;
        result(deaths);
    }

    protected static float FlatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f;
        b.y = 0f;
        return Vector3.Distance(a, b);
    }
}

/// <summary>Nivel 5 (antes 6), Bosque del Crepúsculo: Pulso, faros, hierba alta, lobos, lianas y arroyo.</summary>
public class Nivel05Tests : NivelesRealesTestsBase
{
    protected override string LevelScene => "Nivel05_Bosque";
    protected override string[] KaelParts => new string[0];
    protected override bool UsesYBotMannequin => true;

    [UnityTest]
    public IEnumerator La_camara_de_evento_ve_las_lianas_y_la_escalera_de_raices_sin_nada_delante()
    {
        yield return LoadLevel();
        CameraEventShot shot = Object.FindFirstObjectByType<CameraEventShot>();
        Assert.IsNotNull(shot);

        // Desde donde Kael recoge cada fragmento, la cámara debe encontrar un ángulo libre hacia lo que aparece.
        string[] events = { "Lianas", "Escalera de raices", "Arbol puente" };
        int[] fragments = { 3, 6, 1 };
        for (int i = 0; i < events.Length; i++)
        {
            Transform focus = GameObject.Find(events[i]).transform.Find("Foco de camara");
            Assert.IsNotNull(focus, events[i] + " debe tener su foco de cámara con el tamaño final.");
            CameraFocusFrame frame = focus.GetComponent<CameraFocusFrame>();
            Assert.IsNotNull(frame);

            Teleport(FindFragment(fragments[i]).transform.position + Vector3.down * 1.3f + Vector3.back * 2.5f);
            yield return new WaitForSeconds(0.3f);
            shot.Frame(focus, player, out Vector3 look, out Vector3 position);
            Assert.IsTrue(shot.LastShotClear, events[i] + ": la cámara de evento no debe quedar detrás de un árbol o un tronco.");
            Assert.Greater(look.y, focus.position.y, events[i] + ": la cámara mira hacia la parte alta de lo que aparece.");
        }
    }

    [UnityTest]
    public IEnumerator El_arbol_cae_y_hace_de_puente_sobre_el_rio()
    {
        yield return LoadLevel();
        Vector3 overRiver = new Vector3(-22f, 8f, 84f);
        Physics.Raycast(overRiver, Vector3.down, out RaycastHit before, 20f, ~0, QueryTriggerInteraction.Ignore);
        Assert.Less(before.point.y, -1f, "Antes del fragmento 1, sobre el río solo está el cauce.");

        yield return CollectAndWait(1, 4f);

        Assert.IsTrue(Physics.Raycast(overRiver, Vector3.down, out RaycastHit after, 20f, ~0, QueryTriggerInteraction.Ignore));
        Assert.Greater(after.point.y, 0.5f, "El tronco caído debe quedar sobre el río.");
    }

    [UnityTest]
    public IEnumerator El_pulso_enciende_el_faro_y_Kael_reaparece_en_el()
    {
        yield return LoadLevel();
        Beacon beacon = FindByName<Beacon>("Faro del rio");
        Assert.IsFalse(beacon.IsLit);

        yield return DropAt(beacon.transform.position.x + 2f, beacon.transform.position.z - 3f);
        Assert.IsTrue(player.GetComponent<LightPulse>().Trigger());
        yield return null;
        Assert.IsTrue(beacon.IsLit, "El Pulso debe encender el faro cercano.");
        Assert.IsFalse(player.GetComponent<LightPulse>().Trigger(), "El Pulso tiene recarga.");

        yield return DropAt(0f, 0f);
        GameEvents.RaisePlayerDied();
        yield return new WaitForSeconds(0.5f);
        Assert.Less(FlatDistance(player.transform.position, beacon.transform.position), 4f, "Kael debe reaparecer junto al faro encendido.");
    }

    [UnityTest]
    public IEnumerator La_hierba_alta_esconde_a_Kael_si_no_corre()
    {
        yield return LoadLevel();

        yield return DropAt(13f, 40f); // dentro del segundo parche de hierba alta
        Assert.IsTrue(PlayerStealth.IsHidden, "Quieto en la hierba alta, Kael está escondido.");

        Press(keyboard.wKey);
        yield return null; // cada tecla en su fotograma: dos pulsaciones simuladas a la vez se pisan
        Press(keyboard.leftShiftKey);
        yield return new WaitForSeconds(0.4f);
        bool hiddenWhileSprinting = PlayerStealth.IsHidden;
        Release(keyboard.leftShiftKey);
        Release(keyboard.wKey);
        Assert.IsFalse(hiddenWhileSprinting, "Corriendo, la hierba no esconde.");

        yield return DropAt(0f, -10f); // claro inicial, sin hierba alta
        Assert.IsFalse(PlayerStealth.IsHidden);
    }

    [UnityTest]
    public IEnumerator El_lobo_persigue_a_Kael_y_el_pulso_lo_aturde()
    {
        yield return LoadLevel(true);
        ShadowWolf wolf = OnlyHazard<ShadowWolf>("Lobo de sombra 2"); // guarida en (14, 42)

        yield return DropAt(1f, 42f); // a campo abierto, a la vista
        float timeout = 10f;
        while (!wolf.IsChasing && timeout > 0f)
        {
            timeout -= Time.deltaTime;
            yield return null;
        }
        Assert.IsTrue(wolf.IsChasing, "El lobo debe perseguir a Kael si lo ve.");

        timeout = 6f;
        while (FlatDistance(wolf.transform.position, player.transform.position) > 7f && timeout > 0f)
        {
            timeout -= Time.deltaTime;
            yield return null;
        }

        player.GetComponent<LightPulse>().Trigger();
        yield return null;
        Assert.IsTrue(wolf.IsStunned, "El Pulso de luz debe aturdir al lobo.");
    }

    [UnityTest]
    public IEnumerator El_lobo_no_trepa_escalones_ni_se_sube_encima_de_Kael()
    {
        yield return LoadLevel(true);
        ShadowWolf wolf = OnlyHazard<ShadowWolf>("Lobo de sombra 2"); // guarida en (14, 42)

        // Un bloque de 1.5 m en campo abierto (como un escalón de la escalera de raíces) y Kael encima, a la vista.
        Assert.IsTrue(Physics.Raycast(new Vector3(1f, 60f, 42f), Vector3.down, out RaycastHit ground, 120f, ~0, QueryTriggerInteraction.Ignore));
        GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.transform.position = ground.point + Vector3.up * 0.75f;
        block.transform.localScale = new Vector3(2.5f, 1.5f, 2.5f);
        yield return new WaitForFixedUpdate();
        yield return DropAt(1f, 42f);
        float blockTop = ground.point.y + 1.5f;

        int deaths = 0;
        yield return CountDeaths(5f, d => deaths = d);
        Assert.IsTrue(wolf.IsChasing, "El lobo debe ver a Kael encima del bloque.");
        Assert.Less(wolf.transform.position.y, blockTop - 0.8f, "El lobo no debe subirse al bloque ni encima de Kael.");
        Assert.AreEqual(0, deaths, "Desde el suelo el lobo no alcanza a Kael subido al bloque.");
        Object.Destroy(block);
    }

    [UnityTest]
    public IEnumerator Las_lianas_suben_a_Kael_a_la_meseta()
    {
        yield return LoadLevel();
        Assert.AreEqual(0, Object.FindObjectsByType<ClimbZone>(FindObjectsSortMode.None).Length, "Las lianas no existen hasta el fragmento 3.");
        yield return CollectAndWait(3);

        Teleport(new Vector3(28f, 1.4f, 147.4f)); // al pie del barranco, pegado a las lianas
        yield return new WaitForSeconds(0.4f);
        Press(keyboard.wKey);
        yield return new WaitForSeconds(3.5f);
        Release(keyboard.wKey);
        yield return new WaitForSeconds(0.6f);

        Assert.Greater(player.transform.position.y, 6.5f, "Caminando contra las lianas, Kael debe llegar arriba (la meseta está a 8 m).");
    }

    [UnityTest]
    public IEnumerator El_arroyo_ahoga_hasta_que_el_fragmento_4_lo_seca()
    {
        yield return LoadLevel();
        int deaths = 0;

        Teleport(new Vector3(-14f, 7.2f, 174f)); // en mitad del arroyo
        yield return CountDeaths(2f, value => deaths = value);
        Assert.GreaterOrEqual(deaths, 1, "Con agua, caer al arroyo mata.");

        yield return CollectAndWait(4, 4f);
        Teleport(new Vector3(-14f, 7.2f, 174f));
        yield return CountDeaths(2f, value => deaths = value);
        Assert.AreEqual(0, deaths, "Con el arroyo seco se puede bajar al cauce.");
    }

    [UnityTest]
    public IEnumerator La_narrativa_y_la_escultura_de_la_madre_llorando_estan_configuradas()
    {
        yield return LoadLevel();

        LevelIntroCard card = Object.FindFirstObjectByType<LevelIntroCard>(FindObjectsInactive.Include);
        Assert.IsNotNull(card, "Nivel 5 debe tener tarjeta de presentación.");
        Assert.AreEqual("La Sombra", card.Title);

        EndScreen endScreen = Object.FindFirstObjectByType<EndScreen>(FindObjectsInactive.Include);
        Assert.IsNotNull(endScreen, "Nivel 5 debe tener pantalla final.");
        Assert.AreEqual("La Sombra", endScreen.Title);
        Assert.AreEqual("La sombra se quedó viviendo contigo.", endScreen.Subtitle);

        GameObject statue = GameObject.Find("Nivel/Escultura de la madre llorando");
        Assert.IsNotNull(statue, "Debe existir la escultura de la madre llorando en el claro alto.");
        Assert.AreEqual(0, statue.GetComponentsInChildren<Collider>(true).Length, "La escultura debe ser solo visual (sin colliders).");

        Fragment f2 = FindFragment(2);
        Assert.IsNotNull(f2.Data);
        Assert.IsTrue(f2.Data.HasSequence && f2.Data.SequenceLines.Length == 2, "F2 debe tener secuencia de 2 líneas.");
        Assert.AreEqual(DialogueSpeaker.Padre, f2.Data.SequenceLines[0].speaker);
        Assert.AreEqual(DialogueSpeaker.Conciencia, f2.Data.SequenceLines[1].speaker);

        Fragment f4 = FindFragment(4);
        Assert.IsNotNull(f4.Data);
        Assert.IsTrue(f4.Data.HasSequence && f4.Data.SequenceLines.Length == 2, "F4 debe tener secuencia de 2 líneas.");
        Assert.AreEqual(DialogueSpeaker.Padre, f4.Data.SequenceLines[0].speaker);
        Assert.AreEqual(DialogueSpeaker.Adan, f4.Data.SequenceLines[1].speaker);

        Fragment f7 = FindFragment(7);
        Assert.IsNotNull(f7.Data);
        Assert.IsTrue(f7.Data.HasSequence && f7.Data.SequenceLines.Length == 3, "F7 debe tener secuencia de 3 líneas.");
        Assert.AreEqual(DialogueSpeaker.Mama, f7.Data.SequenceLines[0].speaker);
        Assert.AreEqual(DialogueSpeaker.Mama, f7.Data.SequenceLines[1].speaker);
        Assert.AreEqual(DialogueSpeaker.Adan, f7.Data.SequenceLines[2].speaker);

        // Al recoger F7, el aviso "El portal está abierto." no debe pisar la secuencia mientras sigue activa.
        CollectFragment(7);
        yield return new WaitForSeconds(2.2f);
        HUDController hud = Object.FindFirstObjectByType<HUDController>();
        FragmentManager manager = Object.FindFirstObjectByType<FragmentManager>();
        Assert.IsTrue(manager.IsPlayingDialogueSequence, "La secuencia de 3 líneas de F7 sigue en curso a los 2.2 s.");
        Assert.AreNotEqual("El portal está abierto.", hud.CurrentMessage, "El aviso del portal no debe pisar las líneas de F7.");
    }
}

/// <summary>Nivel 6 (antes 8), Ciudad Dormida: tirolinas, reflectores, montacargas y grúa.</summary>
public class Nivel06Tests : NivelesRealesTestsBase
{
    protected override string LevelScene => "Nivel06_Ciudad";
    protected override string[] KaelParts => new string[0];
    protected override bool UsesYBotMannequin => true;

    [UnityTest]
    public IEnumerator Adan_maniqui_en_nivel_6_es_blanco_mate_sin_emision_ni_luz()
    {
        yield return LoadLevel();
        Transform mannequin = player.transform.Find("Visual/Adan_Maniqui");
        Assert.IsNotNull(mannequin);
        Assert.IsNull(player.transform.Find("Visual/Halo"), "En Nivel 6 no debe haber halo sobre Adán.");
        Assert.IsNull(player.transform.Find("Luz"), "En Nivel 6 no debe haber luz puntual sobre Adán.");
        foreach (Renderer r in mannequin.GetComponentsInChildren<Renderer>(true))
        {
            foreach (Material m in r.sharedMaterials)
            {
                Assert.IsFalse(m.IsKeywordEnabled("_EMISSION"), "En Nivel 6 el material de Adán debe tener la emisión apagada.");
            }
        }
    }

    [UnityTest]
    public IEnumerator La_tirolina_lleva_a_Kael_de_la_azotea_A_a_la_B()
    {
        yield return LoadLevel();
        yield return CollectAndWait(2, 3f);
        ZipLine zip = FindByName<ZipLine>("Tirolina A-B");

        Teleport(new Vector3(13.5f, 12.1f, 56.5f)); // junto al poste de la azotea A
        bool rode = false;
        float timeout = 8f;
        while (timeout > 0f)
        {
            timeout -= Time.deltaTime;
            rode |= zip.IsRiding;
            if (rode && !zip.IsRiding)
            {
                break;
            }
            yield return null;
        }
        yield return new WaitForSeconds(1f);

        Assert.IsTrue(rode, "Kael debe colgarse de la tirolina.");
        Assert.Less(player.transform.position.x, -11f, "Kael debe acabar en la azotea B (al oeste de la avenida).");
        Assert.AreEqual(8f, player.transform.position.y, 0.6f, "Kael debe quedar de pie sobre la azotea B.");
    }

    [UnityTest]
    public IEnumerator El_reflector_mata_si_ve_a_Kael_y_no_si_esta_a_cubierto()
    {
        yield return LoadLevel(true);
        Searchlight searchlight = OnlyHazard<Searchlight>("Reflector de la avenida");
        searchlight.HoldStill = true;
        yield return null;

        Transform head = searchlight.transform.Find("Cabeza");
        Assert.IsTrue(Physics.Raycast(head.position + head.forward, head.forward, out RaycastHit spot, 60f, ~0, QueryTriggerInteraction.Ignore));
        Vector3 lit = spot.point;

        // A cubierto: un muro entre el foco y Kael.
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.transform.position = Vector3.Lerp(head.position, lit + Vector3.up, 0.6f);
        wall.transform.rotation = Quaternion.LookRotation(lit - head.position);
        wall.transform.localScale = new Vector3(6f, 6f, 0.5f);
        Teleport(lit + Vector3.up * 0.1f);
        int deaths = 0;
        yield return CountDeaths(2.5f, value => deaths = value);
        Assert.AreEqual(0, deaths, "A cubierto, el reflector no ve a Kael.");

        Object.Destroy(wall);
        yield return null;
        Teleport(lit + Vector3.up * 0.1f);
        yield return CountDeaths(2.5f, value => deaths = value);
        Assert.GreaterOrEqual(deaths, 1, "Al descubierto, el reflector mata a Kael tras el aviso.");
    }

    [UnityTest]
    public IEnumerator El_pulso_ciega_al_reflector()
    {
        yield return LoadLevel(true);
        Searchlight searchlight = OnlyHazard<Searchlight>("Reflector de la avenida");
        searchlight.HoldStill = true;
        yield return null;

        Transform head = searchlight.transform.Find("Cabeza");
        Physics.Raycast(head.position + head.forward, head.forward, out RaycastHit spot, 60f, ~0, QueryTriggerInteraction.Ignore);
        Teleport(spot.point + Vector3.up * 0.1f);
        yield return null;
        Assert.IsTrue(player.GetComponent<LightPulse>().Trigger());
        yield return null;
        Assert.IsTrue(searchlight.IsBlind, "El Pulso debe cegar al reflector.");

        int deaths = 0;
        yield return CountDeaths(2.5f, value => deaths = value);
        Assert.AreEqual(0, deaths, "Cegado, el reflector no mata.");
    }

    [UnityTest]
    public IEnumerator El_montacargas_sube_y_la_grua_gira()
    {
        yield return LoadLevel();
        MovingPlatformActivate lift = FindByName<MovingPlatformActivate>("Montacargas de obra");
        float bottom = lift.transform.position.y;
        CollectFragment(3); // se mide desde ya: la narración deja a Kael quieto unos segundos mientras sube

        float highest = bottom;
        for (float t = 0f; t < 12f; t += Time.deltaTime)
        {
            highest = Mathf.Max(highest, lift.transform.position.y);
            yield return null;
        }
        Assert.Greater(highest, bottom + 6f, "El montacargas debe subir hacia la azotea C.");

        Vector3 overGap = new Vector3(16f, 20f, 131f);
        Physics.Raycast(overGap, Vector3.down, out RaycastHit before, 30f, ~0, QueryTriggerInteraction.Ignore);
        Assert.Less(before.point.y, 10f, "Antes del fragmento 5, entre la azotea D y el balcón no hay paso.");
        yield return CollectAndWait(5, 5f);
        Assert.IsTrue(Physics.Raycast(overGap, Vector3.down, out RaycastHit after, 30f, ~0, QueryTriggerInteraction.Ignore));
        Assert.AreEqual(14.3f, after.point.y, 0.4f, "El brazo de la grúa debe quedar de puente.");
    }

    [UnityTest]
    public IEnumerator La_narrativa_y_secuencia_final_estan_configuradas()
    {
        yield return LoadLevel();

        LevelIntroCard card = Object.FindFirstObjectByType<LevelIntroCard>(FindObjectsInactive.Include);
        Assert.IsNotNull(card, "Nivel 6 debe tener tarjeta de presentación.");
        Assert.AreEqual("Bajo las Luces", card.Title);

        EndScreen endScreen = Object.FindFirstObjectByType<EndScreen>(FindObjectsInactive.Include);
        Assert.IsNotNull(endScreen, "Nivel 6 debe tener pantalla final.");
        Assert.AreEqual("Bajo las Luces", endScreen.Title);
        Assert.AreEqual("Te quedaste por ellos. Hasta que...", endScreen.Subtitle);

        Fragment f1 = FindFragment(1);
        Assert.AreEqual(DialogueSpeaker.Adan, f1.Data.Speaker);

        Fragment f2 = FindFragment(2);
        Assert.AreEqual(DialogueSpeaker.Conciencia, f2.Data.Speaker);

        Fragment f7 = FindFragment(7);
        Assert.IsTrue(f7.Data.HasSequence && f7.Data.SequenceLines.Length == 2, "F7 debe tener secuencia de 2 líneas.");
        Assert.AreEqual(DialogueSpeaker.Conciencia, f7.Data.SequenceLines[0].speaker);
        Assert.AreEqual(DialogueSpeaker.Adan, f7.Data.SequenceLines[1].speaker);
        Assert.AreEqual("Solo quería volver a un lugar donde pudiera respirar.", f7.Data.SequenceLines[1].text);
    }
}

/// <summary>Nivel 7, Aldea de Brumavieja: puente levadizo, faroles, Ecos, escalera, montacargas y caja con placa.</summary>
public class Nivel07Tests : NivelesRealesTestsBase
{
    protected override string LevelScene => "Nivel07_Aldea";
    protected override string[] KaelParts => new string[0];
    protected override bool UsesYBotMannequin => true;
    protected override string HumanoidModelName => "Adan_Extranjero";
    protected override int HumanoidMinRenderers => 1;

    [UnityTest]
    public IEnumerator El_puente_levadizo_baja_con_el_fragmento_1()
    {
        yield return LoadLevel();
        Vector3 overCreek = new Vector3(0f, 2.5f, 30f);
        Physics.Raycast(overCreek, Vector3.down, out RaycastHit before, 10f, ~0, QueryTriggerInteraction.Ignore);
        Assert.Less(before.point.y, -1f, "Antes del fragmento 1 el puente está levantado.");

        yield return CollectAndWait(1, 4f);

        Assert.IsTrue(Physics.Raycast(overCreek, Vector3.down, out RaycastHit after, 10f, ~0, QueryTriggerInteraction.Ignore));
        Assert.Greater(after.point.y, -0.3f, "El tablero debe quedar tendido sobre el arroyo.");
    }

    [UnityTest]
    public IEnumerator Los_faroles_de_la_calle_se_encienden_con_el_fragmento_2()
    {
        yield return LoadLevel();
        Beacon lantern = FindByName<Beacon>("Farol de la calle 3");
        Assert.IsFalse(lantern.IsLit);

        yield return CollectAndWait(2, 1f);
        Assert.IsTrue(lantern.IsLit);
        Vector3 litSpot = lantern.transform.position + Vector3.right * 2f;
        Assert.IsTrue(Beacon.IsInSafeLight(litSpot), "Junto al farol encendido hay zona segura.");
        Light lanternLight = lantern.GetComponentInChildren<Light>(true);
        Assert.IsNotNull(lanternLight);
        Assert.AreNotEqual(LightShadows.None, lanternLight.shadows, "La luz del farol debe proyectar sombras para no atravesar muros.");

        // Un muro sólido entre el farol y el punto debe bloquear la luz/zona segura.
        GameObject coverWall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        coverWall.transform.position = lantern.transform.position + Vector3.right * 1f + Vector3.up * 1.6f;
        coverWall.transform.localScale = new Vector3(0.4f, 4f, 4f);
        yield return new WaitForFixedUpdate();
        Assert.IsFalse(Beacon.IsInSafeLight(litSpot), "Un muro sólido de cobertura debe bloquear la luz del farol.");
        Object.Destroy(coverWall);
    }

    [UnityTest]
    public IEnumerator El_eco_solo_avanza_cuando_no_se_le_mira_y_el_pulso_lo_detiene()
    {
        yield return LoadLevel(true);
        Echo echo = OnlyHazard<Echo>("Eco 3"); // en la calle mayor, (2, 58)
        yield return DropAt(2f, 70f);

        echo.SeenOverride = true;
        Vector3 start = echo.transform.position;
        yield return new WaitForSeconds(1.5f);
        Assert.Less(Vector3.Distance(start, echo.transform.position), 0.05f, "Mientras se le mira, el Eco no se mueve.");

        echo.SeenOverride = false;
        yield return new WaitForSeconds(1.2f);
        Assert.Greater(Vector3.Distance(start, echo.transform.position), 3f, "Sin mirarlo, el Eco avanza hacia Kael.");

        player.GetComponent<LightPulse>().Trigger();
        yield return null;
        Assert.IsTrue(echo.IsDazzled, "El Pulso de luz debe deslumbrar al Eco.");
        Vector3 dazzledAt = echo.transform.position;
        yield return new WaitForSeconds(1f);
        Assert.Less(Vector3.Distance(dazzledAt, echo.transform.position), 0.05f, "Deslumbrado, el Eco no se mueve.");
    }

    [UnityTest]
    public IEnumerator La_escalera_de_la_posada_sube_a_Kael_a_la_azotea()
    {
        yield return LoadLevel();
        yield return CollectAndWait(3);

        Teleport(new Vector3(17.2f, 0.2f, 125f)); // al pie de la escalera
        yield return new WaitForSeconds(0.4f);
        Press(keyboard.dKey); // la pared de la posada queda al este: D empuja contra ella
        yield return new WaitForSeconds(2.5f);
        Release(keyboard.dKey);

        Assert.Greater(player.transform.position.y, 4.5f, "Caminando contra la escalera, Kael debe subir (la azotea está a 5.2 m).");
    }

    [UnityTest]
    public IEnumerator En_la_escalera_el_cuerpo_va_recto_y_no_se_mueve_a_los_lados()
    {
        yield return LoadLevel();
        yield return CollectAndWait(3);

        Teleport(new Vector3(17.2f, 0.2f, 125f)); // al pie de la escalera de la posada (pared al este)
        yield return new WaitForSeconds(0.4f);
        // Sube un poco (la azotea está a 5.2 m) y se queda colgado a media escalera.
        Press(keyboard.dKey);
        yield return new WaitForSeconds(0.55f);
        Release(keyboard.dKey);
        yield return new WaitForSeconds(0.2f);
        Assert.IsTrue(player.IsClimbing, "Kael está agarrado a la escalera.");
        float startZ = player.transform.position.z;
        float startY = player.transform.position.y;
        Assert.Less(startY, 4.5f, "Sigue a media escalera, por debajo de la azotea.");

        // Intentar moverse a un lado (W/S van a lo largo de la pared) colgado de la escalera.
        Press(keyboard.wKey);
        yield return new WaitForSeconds(0.6f);
        Release(keyboard.wKey);
        Press(keyboard.sKey);
        yield return new WaitForSeconds(0.6f);
        Release(keyboard.sKey);

        Assert.Less(Mathf.Abs(player.transform.position.z - startZ), 0.35f, "En la escalera no se mueve a los lados.");
        Assert.Greater(player.transform.position.y, 1.5f, "No se cae de la escalera al intentar moverse a un lado.");
        Assert.IsTrue(player.IsClimbing, "Sigue agarrado a la escalera.");
        Transform visual = player.transform.Find("Visual");
        Assert.Greater(Vector3.Dot(visual.forward, Vector3.right), 0.8f, "El cuerpo mira recto a la pared.");
    }

    [UnityTest]
    public IEnumerator El_montacargas_arranca_con_el_fragmento_4()
    {
        yield return LoadLevel();
        MovingPlatformActivate lift = FindByName<MovingPlatformActivate>("Montacargas del molino");
        float bottom = lift.transform.position.y;
        Assert.IsFalse(lift.IsMoving);

        yield return CollectAndWait(4, 0f);
        Assert.IsTrue(lift.IsMoving);

        // Sube y vuelve a bajar: se guarda la altura máxima durante unos segundos.
        float highest = bottom;
        float watch = 6f;
        while (watch > 0f)
        {
            watch -= Time.deltaTime;
            highest = Mathf.Max(highest, lift.transform.position.y);
            yield return null;
        }
        Assert.Greater(highest, bottom + 3f, "El montacargas debe subir hacia el molino.");
    }

    [UnityTest]
    public IEnumerator El_fragmento_del_tejado_no_aparece_hasta_recoger_el_del_ataud()
    {
        yield return LoadLevel();
        Fragment coffin = FindFragment(6);
        Assert.IsNotNull(GameObject.Find("Ataud"), "En la nave está el ataúd de la madre.");
        Assert.Less(Vector3.Distance(coffin.transform.position, GameObject.Find("Ataud").transform.position), 1.5f, "El fragmento 6 flota sobre el ataúd.");

        Fragment roof = FindFragment(7);
        Assert.IsFalse(roof.GetComponent<Collider>().enabled, "Antes del ataúd, el fragmento del tejado no se puede recoger.");
        foreach (Renderer part in roof.GetComponentsInChildren<Renderer>())
        {
            Assert.IsFalse(part.enabled, "Antes del ataúd, el fragmento del tejado no se ve.");
        }

        CollectFragment(7);
        yield return new WaitForSeconds(0.5f);
        Assert.IsFalse(roof.IsCollected, "Aunque Kael llegue al tejado, el fragmento 7 aún no está.");

        yield return CollectAndWait(6, 1f);
        Assert.IsTrue(roof.GetComponent<Collider>().enabled, "Tras despedirse en el ataúd, el fragmento del tejado aparece.");
        Assert.IsTrue(roof.GetComponentInChildren<Renderer>().enabled);
    }

    [UnityTest]
    public IEnumerator Los_escalones_exteriores_suben_al_tejado_de_la_iglesia()
    {
        yield return LoadLevel();
        Vector3 lastStep = new Vector3(8.1f, 14f, 181.9f);
        Physics.Raycast(lastStep, Vector3.down, out RaycastHit before, 20f, ~0, QueryTriggerInteraction.Ignore);
        Assert.Less(before.point.y, 1f, "Antes del fragmento 6 no hay escalones junto a la iglesia.");

        yield return CollectAndWait(6, 3f);
        for (int i = 0; i < 8; i++)
        {
            Vector3 top = new Vector3(8.1f, 14f, 167.2f + 2.1f * i);
            Assert.IsTrue(Physics.Raycast(top, Vector3.down, out RaycastHit step, 20f, ~0, QueryTriggerInteraction.Ignore));
            Assert.AreEqual(1.15f * (i + 1), step.point.y, 0.15f, "Escalón " + (i + 1) + " hacia el tejado.");
        }

        Assert.IsTrue(Physics.Raycast(new Vector3(6f, 14f, 181.9f), Vector3.down, out RaycastHit roof, 20f, ~0, QueryTriggerInteraction.Ignore));
        Assert.AreEqual(9.2f, roof.point.y, 0.15f, "Junto al último escalón está la azotea de la iglesia.");
    }

    [UnityTest]
    public IEnumerator El_portal_de_nivel_7_apunta_a_nivel_8()
    {
        yield return LoadLevel();
        EndScreen endScreen = Object.FindFirstObjectByType<EndScreen>();
        Assert.IsNotNull(endScreen);
        Assert.AreEqual("Nivel08_Hogar", endScreen.NextSceneName, "El portal de Nivel 7 debe enlazar a Nivel08_Hogar.");
    }

    [UnityTest]
    public IEnumerator La_narrativa_y_el_bloqueo_de_lluvia_en_la_iglesia_estan_configurados()
    {
        yield return LoadLevel();

        LevelIntroCard card = Object.FindFirstObjectByType<LevelIntroCard>(FindObjectsInactive.Include);
        Assert.IsNotNull(card, "Nivel 7 debe tener tarjeta de presentación.");
        Assert.AreEqual("El Extranjero", card.Title);

        EndScreen endScreen = Object.FindFirstObjectByType<EndScreen>(FindObjectsInactive.Include);
        Assert.IsNotNull(endScreen, "Nivel 7 debe tener pantalla final.");
        Assert.AreEqual("El Extranjero", endScreen.Title);
        Assert.AreEqual("¿Qué haces cuando ya no queda nadie esperando por ti?", endScreen.Subtitle);

        Fragment f7 = FindFragment(7);
        Assert.IsTrue(f7.Data.HasSequence && f7.Data.SequenceLines.Length == 2, "F7 debe tener secuencia de 2 líneas.");
        Assert.AreEqual(DialogueSpeaker.Adan, f7.Data.SequenceLines[0].speaker);
        Assert.AreEqual("Hoy, mamá ha muerto. O tal vez ayer, no sé.", f7.Data.SequenceLines[0].text);
        Assert.AreEqual(DialogueSpeaker.Adan, f7.Data.SequenceLines[1].speaker);
        Assert.AreEqual("¿Qué hago entonces ahora...?", f7.Data.SequenceLines[1].text);

        RainIndoorFilter rainFilter = Object.FindFirstObjectByType<RainIndoorFilter>();
        Assert.IsNotNull(rainFilter, "La lluvia de Nivel 7 debe tener RainIndoorFilter para no llover dentro de la iglesia.");
        Assert.IsTrue(rainFilter.IsBlocked(new Vector3(0f, 3f, 180f)), "El interior de la iglesia debe bloquear la lluvia.");
        Assert.IsFalse(rainFilter.IsBlocked(new Vector3(0f, 3f, 150f)), "Fuera de la iglesia debe seguir lloviendo.");
        Assert.IsFalse(rainFilter.IsBlocked(new Vector3(0f, 11f, 180f)), "Sobre la azotea de la iglesia debe seguir lloviendo.");

        // Con Kael dentro de la iglesia, tras simular lluvia no debe quedar ninguna gota dentro de la nave.
        Teleport(new Vector3(0f, 0.2f, 178f));
        yield return new WaitForSeconds(0.5f);
        ParticleSystem rain = rainFilter.GetComponent<ParticleSystem>();
        var particles = new ParticleSystem.Particle[rain.main.maxParticles];
        int count = rain.GetParticles(particles);
        for (int i = 0; i < count; i++)
        {
            Assert.IsFalse(rainFilter.IsBlocked(particles[i].position), "No debe haber gotas de lluvia dentro de la iglesia.");
        }
    }
}

/// <summary>Nivel 8, La Casa Anhelada y el Patio: casa a escala, puerta al patio, cama elástica, flores, abejas y casita del árbol.</summary>
public class Nivel08Tests : NivelesRealesTestsBase
{
    protected override string LevelScene => "Nivel08_Hogar";
    protected override string[] KaelParts => new string[0];
    protected override bool UsesYBotMannequin => true;
    protected override string HumanoidModelName => "Adan_Nino";
    protected override int HumanoidMinRenderers => 1;
    protected override Vector2? SprintTestStart => new Vector2(6f, -14f); // al norte del inicio está el fragmento 1

    [UnityTest]
    public IEnumerator Kael_es_un_nino_y_no_el_cuerpo_de_piezas()
    {
        yield return LoadLevel();
        Assert.IsNotNull(player.transform.Find("Visual/Adan_Nino"));
        Assert.IsNull(player.transform.Find("Visual/Cadera"), "El cuerpo antiguo de piezas no debe quedar debajo del niño.");
    }

    [UnityTest]
    public IEnumerator El_tren_atropella_a_Kael_en_la_via()
    {
        yield return LoadLevel(true);
        OnlyHazard<PathHazard>("Tren de juguete");
        Teleport(new Vector3(0f, 0.2f, 1f)); // en la vía, al norte de la alfombra
        int deaths = 0;
        yield return CountDeaths(13f, value => deaths = value);
        Assert.GreaterOrEqual(deaths, 1, "Quieto en la vía, el tren debe atropellar a Kael.");
    }

    [UnityTest]
    public IEnumerator La_regla_cae_y_hace_de_puente_a_la_estanteria()
    {
        yield return LoadLevel();
        Vector3 overRuler = new Vector3(-3.5f, 15f, 27.7f);
        Physics.Raycast(overRuler, Vector3.down, out RaycastHit before, 20f, ~0, QueryTriggerInteraction.Ignore);
        Assert.Less(before.point.y, 1f, "Antes del fragmento 2, entre la mesa y la estantería no hay paso.");

        yield return CollectAndWait(2, 4f);
        Assert.IsTrue(Physics.Raycast(overRuler, Vector3.down, out RaycastHit after, 20f, ~0, QueryTriggerInteraction.Ignore));
        Assert.AreEqual(6.3f, after.point.y, 0.4f, "La regla caída debe quedar tendida entre la mesa y la estantería.");
    }

    [UnityTest]
    public IEnumerator Los_cajones_salen_como_escalones()
    {
        yield return LoadLevel();
        Physics.Raycast(new Vector3(12.7f, 10f, -15f), Vector3.down, out RaycastHit before, 20f, ~0, QueryTriggerInteraction.Ignore);
        Assert.Less(before.point.y, 0.5f);

        yield return CollectAndWait(3, 3f);
        float[] expected = { 1.5f, 3f, 4.5f, 6f };
        float[] x = { 12.7f, 14.2f, 15.7f, 17.2f };
        for (int i = 0; i < 4; i++)
        {
            Assert.IsTrue(Physics.Raycast(new Vector3(x[i], 10f, -15f), Vector3.down, out RaycastHit step, 20f, ~0, QueryTriggerInteraction.Ignore));
            Assert.AreEqual(expected[i], step.point.y, 0.2f, "Escalón " + (i + 1) + " de los cajones.");
        }
    }

    [UnityTest]
    public IEnumerator El_tocadiscos_lleva_a_Kael_dando_vueltas()
    {
        yield return LoadLevel();
        Teleport(new Vector3(27.5f, 8.2f, -14.5f)); // sobre el plato, a 2 m del centro
        yield return new WaitForSeconds(0.5f);
        Vector3 start = player.transform.position;
        yield return new WaitForSeconds(2f);

        Assert.Greater(FlatDistance(start, player.transform.position), 0.8f, "El plato debe llevar a Kael al girar.");
        Assert.AreEqual(8.1f, player.transform.position.y, 0.3f, "Kael sigue de pie sobre el plato.");
    }

    [UnityTest]
    public IEnumerator El_fragmento_4_abre_la_puerta_al_patio()
    {
        yield return LoadLevel();
        GameObject door = GameObject.Find("Puerta del patio");
        Assert.IsNotNull(door, "Debe existir la puerta hacia el patio.");
        Assert.IsTrue(Physics.Raycast(new Vector3(22f, 3f, 29f), Vector3.forward, out RaycastHit closedHit, 6f, ~0, QueryTriggerInteraction.Ignore));
        Assert.AreEqual("Puerta del patio", closedHit.collider.gameObject.name, "Antes del fragmento 4 la puerta bloquea el paso al patio.");

        yield return CollectAndWait(4, 3f);
        Assert.Less(door.transform.position.y, -2f, "El fragmento 4 debe hundir la puerta para abrir el patio.");
        Assert.IsFalse(Physics.Raycast(new Vector3(22f, 3f, 29f), Vector3.forward, 8f, ~0, QueryTriggerInteraction.Ignore),
            "Con la puerta abierta el paso hacia el patio debe quedar despejado.");
    }

    [UnityTest]
    public IEnumerator La_cama_elastica_aparece_y_lanza_a_Kael()
    {
        yield return LoadLevel();
        Assert.AreEqual(0, Object.FindObjectsByType<BouncePad>(FindObjectsSortMode.None).Length, "La cama elástica no está hasta el fragmento 5.");
        yield return CollectAndWait(5, 2f);

        BouncePad pad = FindByName<BouncePad>("Cama elastica");
        Teleport(pad.transform.position + Vector3.up * 0.05f);
        float max = 0f;
        for (float t = 0f; t < 2f; t += Time.deltaTime)
        {
            max = Mathf.Max(max, player.transform.position.y);
            yield return null;
        }
        Assert.Greater(max, 5.5f, "La cama elástica debe lanzar a Kael por encima de la mesa de pícnic.");
    }

    [UnityTest]
    public IEnumerator Las_flores_crecen_hacia_la_casita_y_hay_abejas_en_el_patio()
    {
        yield return LoadLevel();
        Assert.IsNotNull(GameObject.Find("Abeja 1")?.GetComponent<PathHazard>(), "Debe existir Abeja 1 en el patio.");
        Assert.IsNotNull(GameObject.Find("Abeja 2")?.GetComponent<PathHazard>(), "Debe existir Abeja 2 en el patio.");

        CrystalGrow flowers = FindByName<CrystalGrow>("Flores gigantes");
        Assert.IsFalse(flowers.HasRun);
        yield return CollectAndWait(6, 3f);

        Assert.IsTrue(flowers.HasRun);
        Assert.IsTrue(Physics.Raycast(new Vector3(-4.5f, 20f, 93.2f), Vector3.down, out RaycastHit head, 30f, ~0, QueryTriggerInteraction.Ignore));
        Assert.AreEqual(12.9f, head.point.y, 0.3f, "La última flor debe quedar a un paso de la casita del árbol.");
    }

    [UnityTest]
    public IEnumerator Nivel_8_usa_EndScreen_normal_sin_creditos_ni_amanecer()
    {
        yield return LoadLevel();
        EndScreen endScreen = Object.FindFirstObjectByType<EndScreen>();
        Assert.IsNotNull(endScreen, "Nivel 8 debe usar EndScreen estándar en lugar de FinalCredits.");
        Assert.AreEqual("Nivel09_SaltoDeFe", endScreen.NextSceneName, "El portal de Nivel 8 debe enlazar a Nivel09_SaltoDeFe.");
        Assert.AreEqual("Mi Hogar", Object.FindFirstObjectByType<LevelIntroCard>().Title, "El nombre del nivel sale al empezar, en la tarjeta.");
        Assert.AreEqual("Mi Hogar", endScreen.Title);
        Assert.AreEqual("¿Aún sientes miedo?", endScreen.Subtitle);
        Assert.IsNull(Object.FindFirstObjectByType<FinalCredits>(), "Nivel 8 no debe tener FinalCredits.");
        Assert.IsNull(Object.FindFirstObjectByType<DawnFinale>(), "Nivel 8 no debe tener DawnFinale.");
        Assert.IsNull(Object.FindFirstObjectByType<RisingShadow>(), "Nivel 8 no debe tener RisingShadow.");
        Assert.IsNotNull(Object.FindFirstObjectByType<LevelHint>(), "Nivel 8 debe tener LevelHint.");

        Fragment f7 = FindFragment(7);
        Assert.IsTrue(f7.Data.HasSequence && f7.Data.SequenceLines.Length == 2, "F7 debe tener secuencia de 2 líneas.");
        Assert.AreEqual(DialogueSpeaker.Adan, f7.Data.SequenceLines[0].speaker);
        Assert.AreEqual(DialogueSpeaker.Conciencia, f7.Data.SequenceLines[1].speaker);

        GameObject tv = GameObject.Find("Nivel/Televisor retro");
        Assert.IsNotNull(tv, "Debe existir el televisor retro en la habitación.");
        Assert.IsNotNull(tv.GetComponent<RetroTvEffect>(), "El televisor debe tener RetroTvEffect.");

        HomeAmbienceController ambience = Object.FindFirstObjectByType<HomeAmbienceController>();
        Assert.IsNotNull(ambience, "Nivel 8 debe tener HomeAmbienceController.");
        Assert.IsTrue(ambience.IsIndoors, "Al empezar dentro de la habitación, el ambiente debe estar en modo interior.");

        // Al salir al patio (z >= 33), cambia a exterior y entra el viento.
        Teleport(new Vector3(10f, 0.2f, 50f));
        yield return new WaitForSeconds(0.5f);
        Assert.IsFalse(ambience.IsIndoors, "En el patio el ambiente debe pasar a exterior.");
        Assert.Greater(ambience.WindVolume, 0.02f, "En el patio debe sonar el viento.");
    }
}

/// <summary>Nivel 9, El Salto de Fe: ascenso vertical por el edificio, caída libre continua de 60 s y panorama de recuerdos.</summary>
public class Nivel09Tests : NivelesRealesTestsBase
{
    protected override string LevelScene => "Nivel09_SaltoDeFe";
    protected override string[] KaelParts => new string[0];
    protected override bool UsesYBotMannequin => true;
    protected override string HumanoidModelName => "Adan_Salto";
    protected override int HumanoidMinRenderers => 1;
    protected override int[] AirborneFragments => new[] { 7 };
    protected override bool HasExitPortal => false;
    protected override int WalkableFragmentsCount => 6;

    [UnityTest]
    public IEnumerator El_ascenso_es_vertical_y_no_hay_suelo_bajo_el_septimo_fragmento()
    {
        yield return LoadLevel();
        Vector3 start = player.transform.position;
        Fragment sixth = FindFragment(6);
        Fragment seventh = FindFragment(7);
        Assert.Greater(sixth.transform.position.y, start.y + 40f, "El 6.º fragmento debe estar en la azotea, muy por encima del inicio.");
        for (int id = 2; id <= 6; id++)
        {
            Assert.Greater(FindFragment(id).transform.position.y, FindFragment(id - 1).transform.position.y, "Cada fragmento del ascenso debe estar más alto que el anterior (" + id + ").");
        }

        Transform killZone = GameObject.Find("Zona de caida").transform;
        Assert.Greater(seventh.transform.position.y, killZone.position.y + 40f, "El 7.º fragmento debe flotar muy por encima de la zona de caída.");
        Assert.Less(seventh.transform.position.y, sixth.transform.position.y, "El 7.º fragmento se atrapa cayendo desde la azotea.");
        Assert.IsFalse(Physics.SphereCast(seventh.transform.position, 2.5f, Vector3.down, out _, 500f, ~0, QueryTriggerInteraction.Ignore),
            "Debajo del 7.º fragmento y en la trayectoria del salto no debe haber ninguna plataforma ni collider.");
        Assert.GreaterOrEqual(seventh.GetComponent<SphereCollider>().radius, 3f, "El fragmento de la caída necesita un trigger generoso.");

        FallFinaleSequence finale = Object.FindFirstObjectByType<FallFinaleSequence>();
        Assert.IsNotNull(finale, "Debe existir FallFinaleSequence en Nivel 9.");
        Assert.IsNotNull(finale.MemoryCinematic, "La caída final debe tener su cinemática de recuerdos.");
    }

    [UnityTest]
    public IEnumerator La_caida_tiene_siete_recuerdos_con_dos_interacciones_y_tres_cortes()
    {
        yield return LoadLevel();
        FallMemoryCinematic cinematic = Object.FindFirstObjectByType<FallFinaleSequence>().MemoryCinematic;
        Assert.IsNotNull(cinematic);
        Assert.AreEqual(7, cinematic.BeatCount, "La caída cuenta siete recuerdos (del salto a la voz final).");

        int hands = 0, cuts = 0;
        for (int i = 0; i < cinematic.BeatCount; i++)
        {
            MemoryBeat beat = cinematic.GetBeat(i);
            if (beat.waitForHand)
            {
                hands++;
            }

            if (beat.staging == MemoryStaging.Corte)
            {
                cuts++;
                Assert.IsTrue(beat.HasCutCamera, beat.name + ": un corte necesita su cámara.");
            }

            if (beat.staging != MemoryStaging.Caida)
            {
                Assert.IsNotNull(beat.scene, beat.name + ": un recuerdo de paso o de corte necesita su escena.");
                Assert.IsFalse(beat.scene.gameObject.activeSelf, beat.name + ": las escenas de recuerdo empiezan ocultas.");
            }
        }

        Assert.AreEqual(2, hands, "El jugador actúa dos veces: abrazar a la madre y soltar la leña con los hermanos.");
        Assert.AreEqual(3, cuts, "Hay tres cortes: la madre, los hermanos y las estrellas.");
        Assert.AreEqual("La madre", cinematic.GetBeat(2).name);
        Assert.AreEqual("Los hermanos", cinematic.GetBeat(4).name);
        Assert.That(cinematic.BaseDurationSeconds, Is.InRange(80f, 115f), "Sin contar las esperas, la caída dura minuto y medio largo: da tiempo a mirar cada recuerdo.");
    }

    [UnityTest]
    public IEnumerator Cada_recuerdo_tiene_su_animacion_y_ninguno_tiene_colliders()
    {
        yield return LoadLevel();
        FallMemoryCinematic cinematic = Object.FindFirstObjectByType<FallFinaleSequence>().MemoryCinematic;
        Assert.AreEqual(0, cinematic.GetComponentsInChildren<Collider>(true).Length, "Los recuerdos son decorado: sin colliders.");

        Transform ciudad = cinematic.GetBeat(1).scene;
        LightsSwitchOff searchlights = ciudad.GetComponentInChildren<LightsSwitchOff>(true);
        Assert.IsNotNull(searchlights, "La ciudad apaga sus reflectores.");
        Assert.AreEqual(4, System.Array.FindAll(ciudad.GetComponentsInChildren<Light>(true), l => l.type == LightType.Spot).Length, "La ciudad tiene cuatro reflectores.");

        Transform madre = cinematic.GetBeat(2).scene;
        EmbraceVignette embrace = madre.GetComponentInChildren<EmbraceVignette>(true);
        Assert.IsNotNull(embrace, "En el recuerdo de la madre, Adán la abraza.");
        Assert.IsNotNull(madre.Find("Adan"), "Adán aparece en la escena de la madre.");
        Assert.IsTrue(System.Array.Exists(madre.GetComponentsInChildren<MemoryLabel>(true), l => l.Text == "Mamá"), "La madre lleva la etiqueta \"Mamá\".");
        Assert.IsNotNull(madre.GetComponentInChildren<DissolveIntoLight>(true), "La madre se disuelve en luz.");
        Assert.IsNotNull(madre.GetComponentInChildren<CutAtmosphere>(true), "La habitación de la madre tiene su penumbra.");
        Assert.IsNotNull(madre.GetComponentInChildren<CandleFlicker>(true), "La habitación de la madre tiene una vela.");

        Transform padre = cinematic.GetBeat(3).scene;
        Assert.IsNotNull(padre.GetComponentInChildren<FatherLeaves>(true), "El padre se va y los lobos se calman.");
        Assert.IsTrue(System.Array.Exists(padre.GetComponentsInChildren<MemoryLabel>(true), l => l.Text == "Padre"), "El padre lleva la etiqueta \"Padre\".");

        Transform hermanos = cinematic.GetBeat(4).scene;
        Assert.IsNotNull(hermanos.GetComponentInChildren<SiblingsPlay>(true), "Los hermanos llegan y, al soltar la leña, juegan.");
        Assert.IsNotNull(hermanos.GetComponentInChildren<CutAtmosphere>(true), "El recuerdo de los hermanos es de día.");
        Assert.Greater(Vector3.Distance(hermanos.position, Vector3.zero), 500f, "Las escenas de corte están lejos del edificio.");

        Transform estrellas = cinematic.GetBeat(5).scene;
        Assert.IsNotNull(estrellas.GetComponentInChildren<StarsReveal>(true), "Las estrellas se encienden y sale la luna.");
        Assert.IsNotNull(estrellas.GetComponentInChildren<CutAtmosphere>(true), "El río de las estrellas es de noche.");

        Assert.Greater(Vector3.Distance(madre.position, Vector3.zero), 500f, "Las escenas de corte están lejos del edificio.");
        Assert.Greater(Vector3.Distance(estrellas.position, Vector3.zero), 500f, "Las escenas de corte están lejos del edificio.");
    }

    [UnityTest]
    public IEnumerator Los_creditos_terminan_con_los_intentos_de_la_partida()
    {
        yield return LoadLevel();
        FinalCredits credits = Object.FindFirstObjectByType<FinalCredits>();
        Assert.IsTrue(credits.AppendsAttemptsLine, "En el Nivel 9 la frase final cuenta los intentos.");
        StringAssert.Contains("47 veces", FinalCredits.AttemptsLine(47));
        StringAssert.Contains("Y sigues aquí", FinalCredits.AttemptsLine(47));
        StringAssert.Contains("1 vez", FinalCredits.AttemptsLine(1));
        StringAssert.Contains("Y sigues aquí", FinalCredits.AttemptsLine(0));
    }

    [UnityTest]
    public IEnumerator La_cinematica_espera_a_tomar_la_mano_de_la_madre_y_de_los_hermanos()
    {
        yield return LoadLevel();
        FallFinaleSequence finale = Object.FindFirstObjectByType<FallFinaleSequence>();
        FallMemoryCinematic cinematic = finale.MemoryCinematic;
        cinematic.SetTimeScaleForTest(30f);

        for (int id = 1; id <= 6; id++)
        {
            CollectFragment(id);
            yield return WaitForControl(1.5f);
        }
        CollectFragment(7);

        string[] expected = { "La madre", "Los hermanos" };
        for (int hand = 0; hand < expected.Length; hand++)
        {
            for (float t = 0f; t < 6f && !cinematic.IsWaitingForHand; t += Time.deltaTime)
            {
                yield return null;
            }

            Assert.IsTrue(cinematic.IsWaitingForHand, "La cinemática debe detenerse a esperar la mano (" + expected[hand] + ").");
            Assert.AreEqual(expected[hand], cinematic.CurrentBeatName);

            float progress = cinematic.CurrentBeatProgress;
            yield return new WaitForSeconds(0.6f);
            Assert.IsTrue(cinematic.IsWaitingForHand, "Sin pulsar, el recuerdo no debe continuar solo (" + expected[hand] + ").");
            Assert.AreEqual(progress, cinematic.CurrentBeatProgress, 0.0001f, "Mientras espera, el recuerdo queda congelado.");
            Assert.IsTrue(finale.IsFalling, "Adán sigue cayendo mientras el recuerdo espera.");

            Press(keyboard.spaceKey);
            yield return null;
            yield return null;
            Release(keyboard.spaceKey);
            yield return null;
            Assert.IsFalse(cinematic.IsWaitingForHand, "Al pulsar Espacio se toma la mano y el recuerdo continúa.");
            Assert.AreEqual(hand + 1, cinematic.HandsTaken);
            Transform scene = cinematic.GetBeat(cinematic.CurrentBeatIndex).scene;
            if (hand == 0)
            {
                Assert.IsTrue(scene.GetComponentInChildren<EmbraceVignette>().HandTaken, "Al pulsar, Adán va a abrazar a su madre.");
            }
            else
            {
                Assert.IsTrue(scene.GetComponentInChildren<SiblingsPlay>().IsPlaying, "Al pulsar, Adán niño suelta la leña y juegan.");
                Assert.IsTrue(scene.GetComponentInChildren<SiblingsPlay>().SiblingsArrived, "Antes de soltar la leña, los hermanos ya lo rodean.");
            }
        }

        for (float t = 0f; t < 8f && !finale.IsCompleted; t += Time.deltaTime)
        {
            yield return null;
        }

        Assert.IsTrue(cinematic.IsFinished, "Tras el último recuerdo la cinemática termina.");
        Assert.IsTrue(finale.IsCompleted, "Al terminar los recuerdos se cierra la caída.");
        Assert.IsTrue(Object.FindFirstObjectByType<FinalCredits>().IsShown, "Después vienen el blanco y los créditos.");

        yield return null;
        Assert.AreEqual(1f, cinematic.WhiteProgress, 0.01f, "Al terminar la caída el fondo ya pasó del todo a blanco.");
        Color fog = RenderSettings.fogColor;
        Assert.Greater(Mathf.Min(fog.r, fog.g, fog.b), 0.9f, "La niebla del final es blanca.");
    }

    [UnityTest]
    public IEnumerator Saltar_desde_la_cornisa_atrapa_el_fragmento_cae_al_vacio_y_muestra_creditos()
    {
        yield return LoadLevel();
        FallFinaleSequence finale = Object.FindFirstObjectByType<FallFinaleSequence>();
        Assert.IsNotNull(finale);
        finale.SetFallDurationForTest(0.8f); // comprime la cinemática de recuerdos y toma las manos sola

        for (int id = 1; id <= 6; id++)
        {
            CollectFragment(id);
            yield return WaitForControl(1.5f);
        }
        yield return new WaitForSeconds(2f);

        Teleport(new Vector3(0f, 48.2f, 22.5f)); // sobre la cornisa del salto
        yield return new WaitForSeconds(0.4f);
        Press(keyboard.wKey); // hacia el vacío (norte)
        bool caught = false;
        for (float t = 0f; t < 3f && !caught; t += Time.deltaTime)
        {
            caught = FindFragment(7) == null || FindFragment(7).IsCollected;
            yield return null;
        }
        Release(keyboard.wKey);
        Assert.IsTrue(caught, "Al caer desde la cornisa, Adán debe atrapar el fragmento que flota en el aire.");
        Assert.IsTrue(finale.IsFalling, "Al recoger el 7.º fragmento debe activarse la caída libre continua.");

        GameObject killZone = GameObject.Find("Zona de caida");
        Assert.IsTrue(killZone == null || !killZone.activeInHierarchy, "La KillZone debe desactivarse al iniciar la caída final.");

        float yStart = player.transform.position.y;
        yield return new WaitForSeconds(0.35f);
        float yMid = player.transform.position.y;
        Assert.IsFalse(player.IsGrounded, "Adán debe seguir cayendo hacia el vacío sin pisar ningún suelo.");
        Assert.Less(yMid, yStart - 2f, "Adán debe descender de forma continua durante la caída libre.");

        yield return new WaitForSeconds(0.8f);
        Assert.IsTrue(finale.IsCompleted, "Al cumplirse el tiempo de caída debe cerrarse la secuencia.");
        Assert.IsTrue(Object.FindFirstObjectByType<FinalCredits>().IsShown, "Al terminar la caída debe iniciarse el fundido a blanco y FinalCredits.");
    }

    [UnityTest]
    public IEnumerator Desde_la_azotea_se_ven_las_ocho_maquetas_de_los_recuerdos()
    {
        yield return LoadLevel();
        Transform panorama = GameObject.Find("Nivel/Panorama de recuerdos").transform;
        Assert.AreEqual(8, panorama.childCount, "Debe haber ocho islas-maqueta, una por cada nivel anterior.");
        Assert.AreEqual(0, panorama.GetComponentsInChildren<Collider>(true).Length, "Las maquetas son decorado: sin colliders.");

        Vector3 roof = new Vector3(0f, 50f, 19f); // ojos de Adán junto al borde norte de la azotea
        foreach (Transform island in panorama)
        {
            Vector3 toIsland = island.position - roof;
            Assert.Greater(toIsland.z, 40f, island.name + " debe estar delante de la azotea (hacia el norte).");
            Assert.Less(island.position.y, roof.y, island.name + " debe verse desde arriba.");
            Assert.IsFalse(Physics.Linecast(roof, island.position + Vector3.up * 4f, ~0, QueryTriggerInteraction.Ignore), island.name + " no debe quedar tapada desde la azotea.");
        }
    }

    [UnityTest]
    public IEnumerator Nivel_9_configura_FinalCredits_sin_EndScreen()
    {
        yield return LoadLevel();
        Assert.IsNull(Object.FindFirstObjectByType<EndScreen>(), "Nivel 9 usa FinalCredits en lugar de EndScreen.");
        Assert.IsNull(Object.FindFirstObjectByType<ExitPortal>(), "Nivel 9 no tiene portal físico debajo de la caída.");
        Assert.AreEqual("El Salto de Fe", Object.FindFirstObjectByType<LevelIntroCard>().Title);
        Assert.IsNotNull(Object.FindFirstObjectByType<FinalCredits>());
        LevelHint hint = Object.FindFirstObjectByType<LevelHint>();
        Assert.IsNotNull(hint);
        Assert.AreEqual(1, hint.HintCount, "Nivel 9 tiene una sola pista inicial (la de las escaleras se quitó: aún no existen).");

        Fragment f3 = FindFragment(3);
        Assert.IsTrue(f3.Data.HasSequence && f3.Data.SequenceLines.Length == 2, "F3 debe tener secuencia de 2 líneas.");
        Assert.AreEqual(DialogueSpeaker.Adan, f3.Data.SequenceLines[0].speaker);
        Assert.AreEqual(DialogueSpeaker.Conciencia, f3.Data.SequenceLines[1].speaker);

        Fragment f6 = FindFragment(6);
        Assert.IsTrue(f6.Data.HasSequence && f6.Data.SequenceLines.Length == 3, "F6 debe tener secuencia de 3 líneas.");
        Assert.AreEqual(DialogueSpeaker.Adan, f6.Data.SequenceLines[0].speaker);
        Assert.AreEqual(DialogueSpeaker.Conciencia, f6.Data.SequenceLines[1].speaker);
        Assert.AreEqual(DialogueSpeaker.Conciencia, f6.Data.SequenceLines[2].speaker);

        Fragment f7 = FindFragment(7);
        Assert.IsTrue(f7.Data.HasSequence && f7.Data.SequenceLines.Length == 2, "F7 debe tener secuencia de 2 líneas.");
        Assert.AreEqual(DialogueSpeaker.Adan, f7.Data.SequenceLines[0].speaker);
        Assert.AreEqual(DialogueSpeaker.Conciencia, f7.Data.SequenceLines[1].speaker);

        Assert.IsNotNull(RenderSettings.skybox, "Nivel 9 debe tener skybox asignado.");
        Assert.AreEqual("AllSky_Overcast4_Low", RenderSettings.skybox.name, "Nivel 9 debe usar el skybox AllSky Free.");
        Assert.AreEqual(CameraClearFlags.Skybox, Camera.main.clearFlags, "La cámara de Nivel 9 debe usar CameraClearFlags.Skybox.");
        Assert.IsNotNull(RenderSettings.sun);
        Assert.AreEqual(Color.white, RenderSettings.sun.color, "La luz direccional de Nivel 9 debe ser blanca.");
    }
}
