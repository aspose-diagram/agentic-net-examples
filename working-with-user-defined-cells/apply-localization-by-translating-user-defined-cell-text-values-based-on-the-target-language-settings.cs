using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
        string outputPath = "output.vsdx";
        // Target language code for localization (e.g., "fr" for French)
        string targetLanguage = "fr";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the current page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip logically deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Iterate through all user-defined cells of the shape
                    foreach (User user in shape.Users)
                    {
                        // Retrieve the original text value
                        string originalValue = user.Value.Val;

                        // Simple mock translation: prepend language code to the original text
                        string translatedValue = $"[{targetLanguage}] {originalValue}";

                        // Assign the translated text back to the user-defined cell
                        user.Value.Val = translatedValue;
                    }
                }
            }

            // Save the localized diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}