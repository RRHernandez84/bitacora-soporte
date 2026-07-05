using System.Text.RegularExpressions;

namespace Detecno.Bitacora.Domain.ValueObjects;

/// <summary>
/// Reglas de formato del folio de una solicitud de soporte: BS-{año}-{secuencia:0000}.
/// </summary>
public static partial class Folio
{
    /// <summary>
    /// Construye el folio a partir del año y la secuencia dentro de ese año.
    /// </summary>
    public static string Format(int year, int sequence) => $"BS-{year}-{sequence:0000}";

    /// <summary>
    /// Indica si el texto tiene el formato BS-{año de 4 dígitos}-{secuencia de 4 dígitos}.
    /// </summary>
    public static bool IsValid(string folio) => FolioRegex().IsMatch(folio);

    /// <summary>
    /// Extrae la secuencia numérica de un folio con formato válido.
    /// </summary>
    public static int ParseSequence(string folio)
    {
        var match = FolioRegex().Match(folio);
        if (!match.Success)
        {
            throw new FormatException($"El folio '{folio}' no tiene un formato válido.");
        }

        return int.Parse(match.Groups["sequence"].Value);
    }

    [GeneratedRegex(@"^BS-(?<year>\d{4})-(?<sequence>\d{4})$")]
    private static partial Regex FolioRegex();
}
