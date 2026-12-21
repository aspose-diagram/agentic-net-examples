using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram.
                foreach (Page page in diagram.Pages)
                {
                    // Ensure the page has a PageSheet and Annotations collection.
                    if (page.PageSheet == null || page.PageSheet.Annotations == null)
                        continue;

                    // Iterate over each annotation (comment) on the page.
                    foreach (Annotation annotation in page.PageSheet.Annotations)
                    {
                        // Retrieve the original comment text.
                        string originalText = annotation.Comment?.Value ?? string.Empty;

                        // Skip empty comments.
                        if (string.IsNullOrWhiteSpace(originalText))
                            continue;

                        // Translate the comment text using an external service (simulated here).
                        string translatedText = TranslateComment(originalText);

                        // Update the comment with the translated text.
                        annotation.Comment.Value = translatedText;
                    }
                }

                // Save the updated diagram to the output file.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing.
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    // Simulated translation method – replace with real service call as needed.
    static string TranslateComment(string text)
    {
        // Placeholder translation logic.
        return $"{text} (translated)";
    }
}