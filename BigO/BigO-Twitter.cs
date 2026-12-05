namespace CodingExercises.BigO;

public partial class BigO
{
    /*
    Twitter example
    Find 1st, Find Nth...
    */

    private static readonly string[] tweets = ["hi", "my", "teddy!"];
    private static readonly (string, int)[] tweetsWithYears = [("hi", 2012), ("my", 2014), ("teddy!", 2018)];

    public static void TwitterExample()
    {
        // Console.WriteLine(tweets[0]); // O(1) - Constant Time
        // Console.WriteLine(tweets[tweets.Length - 1]); // O(1) - Constant Time

        // Adding a year doesn't make an array inherently wrong; an array of tweet/year pairs can store this data.
        // But finding a tweet by its text in that array requires a scan: O(n) per lookup.
        const string tweetToFind = "hi";
        for (int i = 0; i < tweetsWithYears.Length; i++)
        {
            if (tweetsWithYears[i].Item1 == tweetToFind)
            {
                Console.WriteLine(tweetsWithYears[i].Item2); // O(n) worst-case lookup
                break;
            }
        }

        // If we need many such lookups, build a dictionary once: O(n) time and O(n) extra space.
        var tweetsDictionary = new Dictionary<string, int>();
        for (int i = 0; i < tweetsWithYears.Length; i++)
        {
            tweetsDictionary[tweetsWithYears[i].Item1] = tweetsWithYears[i].Item2;
        }

        // Then each year lookup is O(1) on average.
        Console.WriteLine(tweetsDictionary[tweetToFind]); // O(1) average
    }
}