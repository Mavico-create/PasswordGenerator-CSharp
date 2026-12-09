using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

class Program
{
    static int ReadInt(string prompt, int min = 1, int max = int.MaxValue) // I changed the default min value to 1 to avoid negative numbers and zero, which are not valid for password length.
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                return value;
            Console.WriteLine($"Please enter a number between {min} and {max}");
        }
    }

    static bool ReadYesNo (string prompt)
    {
        while(true)
        {
            Console.Write(prompt);
            string? s = Console.ReadLine()?.Trim().ToLower();
            if (s == "y" || s == "yes") return true;
            if (s == "n" || s == "no") return false;
            Console.WriteLine("Please answer y or n");
        }
    }

    static string GeneratePassword(int length, List<string> sets)
    {
        var sb = new StringBuilder(length);
        foreach (var set in sets)
            sb.Append(set[RandomNumberGenerator.GetInt32(set.Length)]);

        string pool = string.Concat(sets);
        while (sb.Length < length)
            sb.Append(pool[RandomNumberGenerator.GetInt32(pool.Length)]);

        char[] chars = sb.ToString().ToCharArray();
        for (int i = chars.Length- 1; i > 0; i--)
        {
            int j = RandomNumberGenerator.GetInt32(i + 1);
            (chars[i], chars[j]) = (chars[j], chars[i]);
        }
        return new string(chars);
    }
    static void Main()
    {

        
        Console.Write("==== Password Generator ==== ");
        int length = ReadInt("Length (8-20): ", 8, 20);

        var sets = new List<string>();
        if (ReadYesNo("Include lowercase? (y/n): "))
        sets.Add("abcdefghijklmnopqrstuvwxyz");

        if (ReadYesNo("Include uppercase? (y/n): "))
        sets.Add("ABCDEFGHIJKLMNOPQRSTUVWXYZ");

        if (ReadYesNo("Include digits? (y/n): "))
        sets.Add("0123456789");

        if (ReadYesNo("Include symbols? (y/n): "))
            sets.Add("!@#$%^&*(){}[]-_+=,.<>?;:");
        

      

        if (sets.Count == 0)
        {
            Console.WriteLine("You must have at least 1 character type.");
            return;
        }

        if (length < sets.Count)
        {
            Console.WriteLine($"Length must be at least {sets.Count} to include all types.");
            return;
        }

        string password = GeneratePassword(length, sets);
        Console.WriteLine();
        Console.WriteLine($"Password: {password}");

        Console.ReadKey();
    }

}
