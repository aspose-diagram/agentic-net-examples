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
                // Ensure the diagram has at least three pages.
                if (diagram.Pages.Count < 3)
                {
                    Console.Error.WriteLine("The diagram does not contain a third page.");
                    return;
                }

                // Access the third page (zero‑based index 2).
                Page page = diagram.Pages[2];

                // Prepare the replacement text: current system date.
                string currentDate = DateTime.Now.ToString("yyyy-MM-dd");
                string placeholder = "[Date]";

                // Iterate over all shapes on the page.
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes.
                    if (shape.Del == BOOL.True)
                        continue;

                    // Ensure the shape has a Text collection.
                    if (shape.Text == null || shape.Text.Value == null)
                        continue;

                    // Iterate over each text segment within the shape.
                    foreach (FormatTxt fmt in shape.Text.Value)
                    {
                        // Cast to Txt to access the actual text string.
                        if (fmt is Txt txt && txt.Text != null && txt.Text.Contains(placeholder))
                        {
                            // Replace the placeholder with the current date.
                            txt.Text = txt.Text.Replace(placeholder, currentDate);
                        }
                    }
                }

                // Save the modified diagram to the output file.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}