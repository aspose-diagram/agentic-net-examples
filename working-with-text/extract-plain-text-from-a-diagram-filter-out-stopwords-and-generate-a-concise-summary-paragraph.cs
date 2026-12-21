using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Linq;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Output summary text file path
        string outputPath = "output.txt";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Collect raw text from all shapes
                List<string> shapeTexts = new List<string>();

                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Retrieve plain text from the shape
                        string rawText = shape.Text?.Value?.Text;
                        if (!string.IsNullOrWhiteSpace(rawText))
                        {
                            // Remove any HTML tags that might be present
                            string cleaned = Regex.Replace(rawText, "<.*?>", string.Empty);
                            shapeTexts.Add(cleaned);
                        }
                    }
                }

                // Combine all extracted texts into a single string
                string allText = string.Join(" ", shapeTexts);

                // Split into words using non‑word characters as delimiters
                string[] words = Regex.Split(allText, @"\W+");

                // Define a simple stop‑word list
                HashSet<string> stopwords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "the","and","a","an","of","to","in","for","on","with","at","by","from","up","out",
                    "as","is","it","this","that","these","those","be","or","if","but","not","are",
                    "was","were","has","have","had","do","does","did","so","such","its","into",
                    "than","then","when","while","where","who","whom","which","what","how","why",
                    "can","could","should","would","may","might","must","will","just","also","about",
                    "after","before","over","under","again","once","here","there","now","more","most",
                    "some","no","nor","only","own","same","too","very"
                };

                // Filter out stopwords and take the first 30 significant words
                var filteredWords = words
                    .Where(w => !string.IsNullOrWhiteSpace(w) && !stopwords.Contains(w))
                    .Take(30)
                    .ToArray();

                // Build a concise summary paragraph
                string summary = filteredWords.Length > 0
                    ? string.Join(" ", filteredWords) + "..."
                    : string.Empty;

                // Write the summary to the output file
                File.WriteAllText(outputPath, summary, Encoding.UTF8);

                // Optionally display the summary
                Console.WriteLine("Summary:");
                Console.WriteLine(summary);
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}