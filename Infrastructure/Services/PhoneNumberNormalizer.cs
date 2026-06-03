using Application.Common.Interfaces;
using System.Text.RegularExpressions;

namespace Infrastructure.Services;

public class PhoneNumberNormalizer : IPhoneNumberNormalizer
{
    public string Normalize(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return input;

        // 1. Trim
        var number = input.Trim();

        // 2. remove spaces, dashes, parentheses
        number = Regex.Replace(number, @"[\s\-\(\)]", "");

        return number;
    }
}