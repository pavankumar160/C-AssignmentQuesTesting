using System;
using System.Collections.Generic;

namespace CSharp_Assignment_Questions_stringSearch
{
    // Actual Logic: String Comparison
    public static class StringSearcher
    {
        public static int[] FindOccurrences(string mainString, string searchString)
        {
            if (string.IsNullOrEmpty(mainString) || string.IsNullOrEmpty(searchString))
            {
                return new int[0]; // return empty array if inputs are invalid
            }

            mainString = mainString.ToLower().TrimStart();
            searchString = searchString.ToLower().TrimStart();

            List<int> indices = new List<int>();

            for (int i = 0; i <= mainString.Length - searchString.Length; i++)
            {
                int searchIndex = 0;
                bool isMatch = true;

                if (mainString[i] == searchString[searchIndex])
                {
                    searchIndex = 1;

                    for (int j = i + 1; searchIndex < searchString.Length && j < mainString.Length; j++)
                    {
                        if (mainString[j] != searchString[searchIndex])
                        {
                            isMatch = false;
                            break;
                        }
                        searchIndex++;
                    }

                    if (isMatch && searchIndex == searchString.Length)
                    {
                        indices.Add(i);
                    }
                }
            }

            return indices.ToArray(); // convert list to array
        }
    }
}