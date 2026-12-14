using System;
using System.Text;
using System.Text.RegularExpressions;

namespace CodingExercises.CodingInterviewQuestions;

public partial class Arrays
{
    /*
    Have the function LongestWord(sen) take the sen parameter being passed and return the longest word in the string. If there are two or more words that are the same length, return the first word from the string with that length. Ignore punctuation and assume sen will not be empty. Words may also contain numbers, for example "Hello world123 567"
    
    Examples
    Input: "fun&!! time"
    Output: time
    
    Input: "I love dogs"
    Output: love 
    */

    /*
    Iterate through string char by char
    Count words, and keep the 1st. longest word found
    A word finishes where the current char is not a valid letter    
    */

    /*
    LongestWord_BruteForce_Variant1 scans the string once, building each word and tracking the longest.
    Let n be the length of sen. O(n) time and O(n) extra space in the worst case.
    */
    public static string LongestWord_BruteForce_Variant1(string sen)
    {
        string longestWordFound = string.Empty;
        StringBuilder currentWord = new();
        for (int i = 0; i < sen.Length; i++)
        {
            if (IsValidLetter(sen[i]))
            {
                currentWord.Append(sen[i]);
            }
            else
            {
                if (currentWord.Length > longestWordFound.Length)
                {
                    longestWordFound = currentWord.ToString();
                }

                currentWord.Clear();
            }
        }

        if (currentWord.Length > longestWordFound.Length)
        {
            longestWordFound = currentWord.ToString();
        }

        return longestWordFound;
    }

    /*
    LongestWord_BruteForce_Variant2 does the same with a slightly different condition order.
    Let n be the length of sen. O(n) time and O(n) extra space in the worst case.
    */
    public static string LongestWord_BruteForce_Variant2(string sen)
    {
        StringBuilder validWord = new();
        string longestWord = string.Empty;

        for (int i = 0; i < sen.Length; i++)
        {
            if (!IsValidLetter(sen[i]))
            {
                if (longestWord.Length < validWord.Length)
                {
                    longestWord = validWord.ToString();
                }

                validWord.Clear();
            }
            else
            {
                validWord.Append(sen[i]);
            }
        }

        if (longestWord.Length < validWord.Length)
        {
            longestWord = validWord.ToString();
        }

        return longestWord;
    }

    /*
    LongestWord_Indices scans once to find the longest word’s boundaries, 
    then scans that word to build the return value. That second scan is at most n characters, 
    so total time remains O(n).
    Let n be the length of sen. O(n) time and O(n) extra space in the worst case.
    */
    public static string LongestWord_Indices(string sen)
    {
        int startIndex = 0;
        int currentCount = 0;
        int maxCount = 0;
        int maxStartIndex = 0;
        int maxEndIndex = 0;
        StringBuilder validWord = new();

        for (int i = 0; i < sen.Length; i++)
        {
            if (!IsValidLetter(sen[i]))
            {
                startIndex = i;
                currentCount = 0;
            }
            else
            {
                if (currentCount == 0)
                {
                    startIndex = i;
                }

                currentCount++;
                if (currentCount > maxCount)
                {
                    maxCount = currentCount;
                    maxStartIndex = startIndex;
                    maxEndIndex = i;
                }
            }
        }

        for (int i = maxStartIndex; i <= maxEndIndex; i++)
        {
            validWord.Append(sen[i]);
        }

        return validWord.ToString();
    }

    // Without regex
    private static bool IsValidLetter(char character) => char.IsLetter(character);

    // // Regex alternative
    // private static bool IsValidLetterRegex(char character) =>
    //     Regex.IsMatch(character.ToString(), "^[a-zA-Z]$");

}
