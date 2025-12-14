using System;

class CountVowels
{
    static void Main()
    {
        Console.Write("Enter a string: ");
        string input = Console.ReadLine();

        int vowelCount = 0;

        for (int i = 0; i < input.Length; i++)
        {
            char ch = char.ToLower(input[i]);

            if (ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u')
            {
                vowelCount++;
            }
        }

        Console.WriteLine("Number of vowels: " + vowelCount);
    }
}

//Ang algorithm na ito ay ini-scan ang bawat character ng string isa-isa.Sa bawat character, chine-check kung ito ay vowel (a, e, i, o, u).
//Kapag vowel ang character, dinadagdagan nito ang bilang ng mga vowel na nahanap.
//Kapag natapos na ang pag-scan ng buong string, ipinapakita nito ang kabuuang bilang ng mga vowel.

//Big-O Time Complexity: O(n)Ang n ay ang bilang ng characters sa string.
//Kailangan i-check ng algorithm ang bawat character nang isang beses lang, kaya habang humahaba ang string, tumataas din nang linear ang oras ng pagtakbo.

// Why i Think My Answer is Correct:
//the algorithm checks each character of the string one by one and counts only the vowels. No built-in functions are used, and the string is scanned exactly once,
//which makes the result and the Big-O analysis correct.