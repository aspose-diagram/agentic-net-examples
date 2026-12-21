using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.emf";

        // Verify that the input Visio file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // ------------------------------------------------------------
                // Create a custom StyleSheet to be applied to all shapes.
                // ------------------------------------------------------------
                StyleSheet customStyle = new StyleSheet();

                // Assign a unique ID for the stylesheet.
                customStyle.ID = diagram.StyleSheets.Count + 1;

                // Define character (text) style – set text color to blue.
                Aspose.Diagram.Char textChar = new Aspose.Diagram.Char();
                textChar.IX = 0; // Index of the character style.
                textChar.Color.Value = "#0000FF"; // Blue text.
                customStyle.Chars.Add(textChar);

                // Define line style – set line color to red and weight to 0.5 pt.
                // The Line property is read‑only; modify its members directly.
                customStyle.Line.LineColor.Value = "#FF0000"; // Red line.
                customStyle.Line.LineWeight.Value = 0.5; // Line weight in inches.

                // Define fill style – set fill foreground color to light gray.
                // The Fill property is read‑only; modify its members directly.
                customStyle.Fill.FillForegnd.Value = "#D3D3D3"; // Light gray fill.

                // Add the custom stylesheet to the diagram's collection.
                diagram.StyleSheets.Add(customStyle);

                // ------------------------------------------------------------
                // Apply the custom stylesheet to every shape in the diagram.
                // ------------------------------------------------------------
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes.
                        if (shape.Del == BOOL.True)
                            continue;

                        // Assign the stylesheet to text, fill, and line styles.
                        shape.TextStyle = customStyle;
                        shape.FillStyle = customStyle;
                        shape.LineStyle = customStyle;
                    }
                }

                // ------------------------------------------------------------
                // Render the entire diagram as an EMF image.
                // ------------------------------------------------------------
                ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Emf);
                diagram.Save(outputPath, saveOptions);
            }

            Console.WriteLine($"Diagram processed and saved as EMF: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}