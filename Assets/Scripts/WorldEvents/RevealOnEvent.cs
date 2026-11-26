using System.Collections;
using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Deja un objeto invisible e intocable (sin mallas, luces, partículas ni colliders) hasta que llega su evento;
///   entonces lo hace aparecer creciendo un poco. Sirve para esconder un fragmento hasta recoger otro.
///
/// POR QUÉ EXISTE
///   ActivateOnEvent desactiva el objeto entero, y un fragmento desactivado no existe para el gestor ni para las
///   pruebas. Aquí el fragmento sigue en la escena, pero no se ve ni se puede recoger hasta su momento.
///   Ejemplo: en el Nivel 7, el fragmento del tejado de la iglesia aparece al despedirse de la madre en el ataúd.
///
/// CÓMO SE USA
///   En un objeto activo; "Target" es lo que se esconde. "Event Id" es el evento que lo revela.
/// </summary>
public class RevealOnEvent : WorldEventBase
{
    [SerializeField] private GameObject target;
    [SerializeField] private float growSeconds = 0.8f;

    /// <summary>True cuando el objeto ya se ve y se puede tocar (para pruebas).</summary>
    public bool IsRevealed { get; private set; }

    public void SetTarget(GameObject hidden)
    {
        target = hidden;
    }

    protected override void Prepare()
    {
        SetVisible(false);
    }

    protected override IEnumerator Run()
    {
        if (target == null)
        {
            yield break;
        }

        SetVisible(true);
        Vector3 scale = target.transform.localScale;
        for (float t = 0f; t < growSeconds; t += Time.deltaTime)
        {
            target.transform.localScale = scale * Mathf.SmoothStep(0f, 1f, t / growSeconds);
            yield return null;
        }

        target.transform.localScale = scale;
    }

    private void SetVisible(bool visible)
    {
        IsRevealed = visible;
        if (target == null)
        {
            return;
        }

        foreach (Renderer part in target.GetComponentsInChildren<Renderer>(true))
        {
            part.enabled = visible;
        }

        foreach (Light light in target.GetComponentsInChildren<Light>(true))
        {
            light.enabled = visible;
        }

        foreach (Collider collider in target.GetComponentsInChildren<Collider>(true))
        {
            collider.enabled = visible;
        }

        foreach (ParticleSystem particles in target.GetComponentsInChildren<ParticleSystem>(true))
        {
            if (visible)
            {
                particles.Play();
            }
            else
            {
                particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }
    }
}
