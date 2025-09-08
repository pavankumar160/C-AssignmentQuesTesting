using CSharp_Assignment_Questions_stringSearch;

public class userInput_controlAccess
{
    public static int[] Computation(string mainString, string subString)
    {
        return StringSearcher.FindOccurrences(mainString, subString);
    }
}