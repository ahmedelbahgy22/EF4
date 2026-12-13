using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF4.UI
{
    public static class ConsoleInputHelper
    {
        public static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(input))
                    return input;

                Console.WriteLine("Input cannot be empty. Please try again.");
            }

        }
        public static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (int.TryParse(input, out int value))
                    return value;

                Console.WriteLine("Please enter a valid integer.");
            }
        }
        public static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (DateTime.TryParseExact(
                        input,
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime date))
                {
                    return date;
                }

                Console.WriteLine("Invalid date format. Please use yyyy-MM-dd (e.g., 1998-05-20).");
            }
        }
        public static string ReadEmail(string prompt)
        {
            while (true)
            {
                string email = ReadNonEmptyString(prompt);
                if (email.Contains('@') && email.Contains('.'))
                    return email;

                Console.WriteLine("Please enter a valid email address.");
            }
        }
        public static TEnum ReadEnum<TEnum>(string prompt) where TEnum : struct, Enum
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(input) &&
                    Enum.TryParse<TEnum>(input, ignoreCase: true, out TEnum parsed))
                {
                    return parsed;
                }

                string validValues = string.Join(" / ", Enum.GetNames<TEnum>());
                Console.WriteLine($"Invalid value. Allowed options: {validValues}");
            }
        }

    }
}
