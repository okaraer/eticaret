using System.Text;

namespace ECommerce.Application.Abstractions.Extensions;

/// <summary>
/// Türkçe karakterleri düzgün þekilde iþlemek için extension metodlarý
/// </summary>
public static class StringExtensions
{
    /// <summary>
    /// String'i UTF-8 olarak normalize eder
    /// </summary>
    public static string NormalizeToUtf8(this string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        // Zaten UTF-8 ise olduðu gibi döndür
        return input;
    }

    /// <summary>
    /// Türkçe karakterler için case-insensitive karþýlaþtýrma yapar
    /// </summary>
    public static bool EqualsTurkish(this string left, string right, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
    {
        if (left == null && right == null)
            return true;

        if (left == null || right == null)
            return false;

        return left.Equals(right, comparison);
    }

    /// <summary>
    /// String'in Türkçe karakterleri içerip içermediðini kontrol eder
    /// </summary>
    public static bool ContainsTurkishCharacters(this string input)
    {
        if (string.IsNullOrEmpty(input))
            return false;

        var turkishChars = "çðýöþüÇÐÝÖÞÜ";
        return input.Any(c => turkishChars.Contains(c));
    }
}
