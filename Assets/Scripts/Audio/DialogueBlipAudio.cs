using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Genera en memoria un blip retro corto y suave estilo Undertale usando <see cref="AudioClip.Create"/>,
///   sin depender de archivos .wav externos.
///
/// POR QUÉ EXISTE
///   El Nivel 1 usa diálogos escritos letra a letra con un pequeño sonido rítmico por carácter (sin voz grabada).
///   Crear el clip proceduralmente una sola vez evita assets externos y asignaciones de memoria durante el juego.
///
/// CÓMO SE USA
///   <see cref="HUDController"/> llama a <see cref="GetOrCreateClip"/> y reproduce el clip con
///   <see cref="AudioSource.PlayOneShot(AudioClip, float)"/> aplicando una ligera variación de tono.
/// </summary>
public static class DialogueBlipAudio
{
    private const int SampleRate = 44100;
    private const float DurationSeconds = 0.045f;
    private const float BaseFrequencyHz = 360f;

    private static AudioClip cachedClip;

    /// <summary>Devuelve el AudioClip procedural del blip, creándolo una sola vez.</summary>
    public static AudioClip GetOrCreateClip()
    {
        if (cachedClip != null)
        {
            return cachedClip;
        }

        int sampleCount = Mathf.Max(64, Mathf.RoundToInt(SampleRate * DurationSeconds));
        float[] samples = new float[sampleCount];

        int attackSamples = Mathf.Max(1, Mathf.RoundToInt(SampleRate * 0.003f));
        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)SampleRate;
            float progress = i / (float)(sampleCount - 1);

            // Onda retro suave: mezcla de triangular + seno ligeramente saturado para sonar cálido tipo Undertale.
            float phase = t * BaseFrequencyHz;
            float frac = phase - Mathf.Floor(phase);
            float triangle = 4f * Mathf.Abs(frac - 0.5f) - 1f;
            float softSquare = Mathf.Clamp(Mathf.Sin(phase * Mathf.PI * 2f) * 2.2f, -1f, 1f);
            float wave = triangle * 0.65f + softSquare * 0.35f;

            // Envolvente corta sin chasquidos: ataque de 3 ms y caída suave.
            float attack = i < attackSamples ? i / (float)attackSamples : 1f;
            float decay = (1f - progress) * (1f - progress);
            samples[i] = wave * attack * decay * 0.6f;
        }

        cachedClip = AudioClip.Create("DialogueBlip", sampleCount, 1, SampleRate, false);
        cachedClip.SetData(samples, 0);
        return cachedClip;
    }
}
