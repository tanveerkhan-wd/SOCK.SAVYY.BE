using System;
using System.Text;

public class SkuGenerator
{

    private static readonly Random random = new Random();

    public static string GenerateSku()
    {
        var textLength = 12;
        var numberLength = 11;
        // Generate random text
        StringBuilder textBuilder = new StringBuilder();
        for (int i = 0; i < textLength; i++)
        {
            // Generate random uppercase letter (A-Z)
            char randomChar = (char)('A' + random.Next(0, 99));
            textBuilder.Append(randomChar);
        }

        // Generate random number
        StringBuilder numberBuilder = new StringBuilder();
        for (int i = 0; i < numberLength; i++)
        {
            numberBuilder.Append(random.Next(0, 10));
        }

        // Combine text and number
        return $"{textBuilder.ToString()}{numberBuilder.ToString()}";
    }
}