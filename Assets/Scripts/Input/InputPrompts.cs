using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

/// <summary>
/// QUÉ HACE
///   Convierte los textos del juego con "fichas" de acción ({luz}, {correr}, {saltar}…) en texto con el icono de
///   la tecla o del botón del mando que toca pulsar, según el dispositivo que se esté usando. También separa lo
///   que se ve de lo que se dice: "texto en pantalla||texto hablado".
///
/// POR QUÉ EXISTE
///   El juego se puede jugar con teclado o con mando de Xbox: "Pulsa F" no le sirve a quien tiene el mando. Las
///   voces, en cambio, no nombran teclas (valen igual con los dos), por eso la parte hablada va aparte.
///
/// CÓMO SE USA
///   En los textos: "Pulsa {luz} para lanzar un Pulso de luz.||Lanza un Pulso de luz." Para mostrar, usar
///   InputPrompts.Display(texto) (lo hacen el HUD, las pistas, la pausa…); para buscar la voz, Spoken(texto)
///   (lo hace VoiceLibrary). Los iconos son sprites del TMP Sprite Asset "IconosBotones" (pack CC0 de Kenney),
///   que el constructor de escena asigna como sprite asset por defecto de TextMeshPro.
/// </summary>
public static class InputPrompts
{
    public const string SpokenSeparator = "||";

    // ficha -> (iconos de teclado, iconos de mando). Nombres de los sprites del atlas IconosBotones.
    private static readonly Dictionary<string, (string[] keyboard, string[] gamepad)> Actions =
        new Dictionary<string, (string[], string[])>
        {
            { "luz", (new[] { "kb_f" }, new[] { "xb_x" }) },
            { "correr", (new[] { "kb_shift" }, new[] { "xb_rt" }) },
            { "saltar", (new[] { "kb_space" }, new[] { "xb_a" }) },
            { "continuar", (new[] { "kb_space" }, new[] { "xb_a" }) },
            { "mano", (new[] { "kb_space" }, new[] { "xb_a" }) },
            { "confirmar", (new[] { "kb_enter" }, new[] { "xb_a" }) },
            { "atras", (new[] { "kb_esc" }, new[] { "xb_b" }) },
            { "pausa", (new[] { "kb_esc" }, new[] { "xb_menu" }) },
            { "camara", (new[] { "kb_q", "kb_e" }, new[] { "xb_camera" }) },
            { "mover", (new[] { "kb_move" }, new[] { "xb_move" }) },
            { "navegar", (new[] { "kb_move" }, new[] { "xb_dpad" }) },
        };

    // Nombre corto de cada tecla, por si un texto se muestra sin iconos (sin sprite asset).
    private static readonly Dictionary<string, string> PlainNames = new Dictionary<string, string>
    {
        { "kb_f", "F" }, { "kb_shift", "Shift" }, { "kb_space", "Espacio" }, { "kb_enter", "Enter" }, { "kb_esc", "Esc" },
        { "kb_q", "Q" }, { "kb_e", "E" }, { "kb_move", "WASD" }, { "xb_x", "X" }, { "xb_rt", "RT" }, { "xb_a", "A" },
        { "xb_b", "B" }, { "xb_menu", "Menú" }, { "xb_camera", "stick derecho" }, { "xb_move", "stick izquierdo" }, { "xb_dpad", "cruceta" },
    };

    private static readonly Regex Token = new Regex(@"\{([a-z]+)\}");

    /// <summary>Si es false, Display escribe el nombre de la tecla en vez del icono (pruebas, textos sin TMP).</summary>
    public static bool UseIcons { get; set; } = true;

    /// <summary>Texto a mostrar: sin la parte hablada y con los iconos del dispositivo actual.</summary>
    public static string Display(string text)
    {
        return Display(text, InputDeviceTracker.UsingGamepad);
    }

    /// <param name="tintKeys">Tiñe las teclas (blancas) del color del texto: para fondos claros, como los créditos.</param>
    public static string Display(string text, bool gamepad, bool tintKeys = false)
    {
        if (string.IsNullOrEmpty(text))
        {
            return text;
        }

        int split = text.IndexOf(SpokenSeparator, System.StringComparison.Ordinal);
        string shown = split >= 0 ? text.Substring(0, split) : text;
        if (shown.IndexOf('{') < 0)
        {
            return shown;
        }

        return Token.Replace(shown, match =>
        {
            if (!Actions.TryGetValue(match.Groups[1].Value, out (string[] keyboard, string[] gamepad) icons))
            {
                return match.Value;
            }

            string[] sprites = gamepad ? icons.gamepad : icons.keyboard;
            StringBuilder builder = new StringBuilder();
            foreach (string sprite in sprites)
            {
                builder.Append(UseIcons
                    ? "<sprite name=\"" + sprite + "\"" + (tintKeys && !gamepad ? " tint=1" : "") + ">"
                    : (builder.Length > 0 ? "/" : "") + (PlainNames.TryGetValue(sprite, out string plain) ? plain : sprite));
            }

            return builder.ToString();
        });
    }

    /// <summary>Lo que dice la voz: la parte tras "||" o, si no hay, el texto sin fichas.</summary>
    public static string Spoken(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return text;
        }

        int split = text.IndexOf(SpokenSeparator, System.StringComparison.Ordinal);
        if (split >= 0)
        {
            return text.Substring(split + SpokenSeparator.Length).Trim();
        }

        return text.IndexOf('{') < 0 ? text : Regex.Replace(Token.Replace(text, ""), @"\s{2,}", " ").Trim();
    }

    /// <summary>True si el texto lleva fichas de botón (cambia al cambiar de dispositivo).</summary>
    public static bool HasTokens(string text)
    {
        return !string.IsNullOrEmpty(text) && Token.IsMatch(text);
    }
}
