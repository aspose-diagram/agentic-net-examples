using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output folders
        string inputFolder = "input";
        string outputFolder = "output";

        // Verify the input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure the output folder exists
        Directory.CreateDirectory(outputFolder);

        // Get all VSDX files in the input folder
        string[] diagramFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        foreach (string inputPath in diagramFiles)
        {
            // Process each diagram inside a try/catch block
            try
            {
                // Load the diagram using a using block
                using (Diagram diagram = new Diagram(inputPath))
                {
                    // Create a custom stylesheet
                    StyleSheet customStyle = new StyleSheet();

                    // Assign a unique ID (must be greater than existing count)
                    customStyle.ID = diagram.StyleSheets.Count + 1;

                    // Set a simple line color
                    customStyle.Line.LineColor.Value = "#FF0000"; // Red line

                    // Set a simple fill foreground color
                    customStyle.Fill.FillForegnd.Value = "#00FF00"; // Green fill

                    // Define a character style for text (optional)
                    Aspose.Diagram.Char textChar = new Aspose.Diagram.Char();
                    textChar.IX = 0; // First character run
                    textChar.Color.Value = "#0000FF"; // Blue text
                    customStyle.Chars.Add(textChar);

                    // Add the stylesheet to the diagram's collection
                    diagram.StyleSheets.Add(customStyle);

                    // Apply the stylesheet to every page (line, fill, text style IDs)
                    foreach (Page page in diagram.Pages)
                    {
                        page.ApplyStyle(customStyle.ID, customStyle.ID, customStyle.ID);
                    }

                    // Build the output file path
                    string outputPath = Path.Combine(outputFolder, Path.GetFileName(inputPath));

                    // Save the updated diagram
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }
}