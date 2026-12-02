using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Lleva la cuenta de los fragmentos recogidos y, por cada fragmento NUEVO, pide una sola vez
///   el evento de mundo que le corresponde.
///
/// POR QUÉ EXISTE
///   Es el único sitio que decide "esto cuenta". Así un fragmento no puede disparar su evento dos veces
///   aunque el trigger se active dos veces (regla del juego: exactamente un evento por fragmento).
///
/// CÓMO SE USA
///   Poner UN componente FragmentManager en la escena (lo hace Fragmento > Construir Escena).
///   Escucha GameEvents.FragmentCollected y lanza FragmentCountChanged y WorldEventRequested.
///   "Total Fragments" es la cantidad total del nivel (7).
/// </summary>
public class FragmentManager : MonoBehaviour
{
    [Tooltip("Cantidad total de fragmentos del nivel.")]
    [SerializeField] private int totalFragments = 7;

    // Un HashSet no admite repetidos: Add() devuelve false si el id ya estaba.
    private readonly HashSet<int> collectedIds = new HashSet<int>();
    private Coroutine narrationRoutine;
    private bool holdingCinematic;
    private bool isSequence;

    public int CollectedCount => collectedIds.Count;
    public int TotalFragments => totalFragments;

    /// <summary>True mientras suena una secuencia de varias líneas de un fragmento.</summary>
    public bool IsPlayingDialogueSequence => narrationRoutine != null && isSequence;

    /// <summary>True mientras se narra un fragmento (una frase o una secuencia): el jugador está quieto.</summary>
    public bool IsNarrating => narrationRoutine != null;

    private void OnEnable()
    {
        GameEvents.FragmentCollected += OnFragmentCollected;
    }

    private void OnDisable()
    {
        GameEvents.FragmentCollected -= OnFragmentCollected;
        if (narrationRoutine != null)
        {
            StopCoroutine(narrationRoutine);
            narrationRoutine = null;
            EndNarration(); // no deja al jugador bloqueado si el gestor se apaga a mitad
        }
    }

    // Start corre después de todos los OnEnable: el HUD ya está suscrito y puede mostrar "0 / 7".
    private void Start()
    {
        GameEvents.RaiseFragmentCountChanged(collectedIds.Count, totalFragments);
    }

    private void OnFragmentCollected(FragmentData data)
    {
        if (data == null)
        {
            Debug.LogWarning("FragmentManager: llegó un fragmento sin datos (FragmentData).", this);
            return;
        }

        // Idempotencia: si este id ya se contó, no se hace nada más.
        if (!collectedIds.Add(data.Id))
        {
            return;
        }

        GameEvents.RaiseFragmentCountChanged(collectedIds.Count, totalFragments);

        if (narrationRoutine != null)
        {
            StopCoroutine(narrationRoutine);
            EndNarration();
        }

        narrationRoutine = StartCoroutine(Narrate(data));
        GameEvents.RaiseWorldEventRequested(data.EventId);
    }

    // Narra el fragmento (una frase o una secuencia) y mantiene al jugador quieto hasta que termina la voz:
    // así no se recoge otro fragmento a mitad del audio (que lo cortaba o lo dejaba en cola, descuadrado), ni se
    // cruza el portal antes de escuchar la historia. La cámara de evento también espera a esta narración.
    private IEnumerator Narrate(FragmentData data)
    {
        isSequence = data.HasSequence;
        holdingCinematic = true;
        GameEvents.RaiseCinematicStarted();
        GameEvents.RaiseDialogueSequenceChanged(true);

        DialogueLine[] lines = data.HasSequence
            ? data.SequenceLines
            : new[] { new DialogueLine(data.Speaker, data.Message) };

        VoicePlayer voices = FindFirstObjectByType<VoicePlayer>();
        for (int i = 0; i < lines.Length; i++)
        {
            if (string.IsNullOrEmpty(lines[i].text))
            {
                continue;
            }

            GameEvents.RaiseSpeakerChanged(lines[i].speaker);
            GameEvents.RaiseMessageRequested(lines[i].text);

            float minSeconds = Mathf.Clamp(1.8f + lines[i].text.Length * 0.055f, 2.5f, 4.8f);
            float elapsed = 0f;
            float silenceAfterVoice = 0f;
            yield return null;

            while (elapsed < minSeconds || (voices != null && voices.isActiveAndEnabled && voices.IsSpeaking) || silenceAfterVoice < 0.5f)
            {
                float dt = Time.deltaTime;
                elapsed += dt;
                bool speaking = voices != null && voices.isActiveAndEnabled && voices.IsSpeaking;
                if (speaking)
                {
                    silenceAfterVoice = 0f;
                }
                else if (elapsed >= minSeconds)
                {
                    silenceAfterVoice += dt;
                }

                if (elapsed > 40f)
                {
                    break; // seguro: nunca deja al jugador bloqueado para siempre
                }

                yield return null;
            }
        }

        if (isSequence)
        {
            GameEvents.RaiseSpeakerChanged(DialogueSpeaker.Default);
        }

        EndNarration();
        narrationRoutine = null;
    }

    private void EndNarration()
    {
        if (!holdingCinematic)
        {
            return;
        }

        holdingCinematic = false;
        isSequence = false;
        GameEvents.RaiseDialogueSequenceChanged(false);
        GameEvents.RaiseCinematicEnded();
    }
}
