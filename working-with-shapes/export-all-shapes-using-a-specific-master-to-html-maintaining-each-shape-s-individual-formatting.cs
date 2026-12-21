using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path.
        string inputPath = "input.vsdx";
        // Output folder for HTML files.
        string outputFolder = "output";
        // Name of the master whose shapes should be exported.
        string masterName = "Rectangle";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure the output folder exists.
        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }

        try
        {
            // Load the Visio diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages in the diagram.
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page.
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes.
                        if (shape.Del == BOOL.True)
                            continue;

                        // Check if the shape uses the specified master.
                        if (shape.Master != null && shape.Master.Name == masterName)
                        {
                            try
                            {
                                // Prepare HTML export options.
                                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();

                                // Build a unique file name for each shape using its ID.
                                string shapeHtmlPath = Path.Combine(outputFolder, $"shape_{shape.ID}.html");

                                // Export the shape to an individual HTML file, preserving formatting.
                                shape.ToHTML(shapeHtmlPath, htmlOptions);
                            }
                            catch (Exception ex)
                            {
                                Console.Error.WriteLine($"Failed to export shape ID {shape.ID}: {ex.Message}");
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}