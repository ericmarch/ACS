using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACS
{
    internal class StringExtract
    {
        /// <summary>
        /// Extracts substrings from the input text based on a specified delimiter.
        /// </summary>
        /// <param name="input">The full string to split.</param>
        /// <param name="delimiter">The delimiter string to split by.</param>
        /// <returns>List of substrings (empty list if no match).</returns>

        public static List<string> ExtractSubstrings(string input, string delimiter)
        {
            var results = new List<string>();

            // Validate inputs
            if (string.IsNullOrEmpty(input))
                return results; // Return empty list if input is null or empty

            if (string.IsNullOrEmpty(delimiter))
                throw new ArgumentException("Delimiter cannot be null or empty.", nameof(delimiter));

            // Split using the specified delimiter
            string[] parts = input.Split(new string[] { delimiter }, StringSplitOptions.None);

            foreach (var part in parts)
            {
                string trimmed = part.Trim();
                if (!string.IsNullOrEmpty(trimmed))
                {
                    results.Add(trimmed);
                }
            }

            return results;
        }


        /*
         * 
        static void Main()
        {
            try
            {
                string text = "Hello!World!This!is!C#!";
                string delimiter = "!";

                List<string> extracted = ExtractSubstrings(text, delimiter);

                Console.WriteLine($"Splitting by \"{delimiter}\" found {extracted.Count} parts:");
                foreach (var item in extracted)
                {
                    Console.WriteLine(item);
                }

                // Example with a word delimiter
                string text2 = "applebarorangebarmangobar";
                string delimiter2 = "bar";
                var extracted2 = ExtractSubstrings(text2, delimiter2);

                Console.WriteLine($"\nSplitting by \"{delimiter2}\" found {extracted2.Count} parts:");
                foreach (var item in extracted2)
                {
                    Console.WriteLine(item);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
        */
    }
}