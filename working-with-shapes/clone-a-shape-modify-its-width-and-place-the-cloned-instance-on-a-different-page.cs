using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Output Visio diagram path
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the source diagram inside a using block (required pattern)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Get the first page as the source page
                Page sourcePage = diagram.Pages[0];

                // Retrieve the first shape on the source page
                Shape sourceShape = null;
                foreach (Shape s in sourcePage.Shapes)
                {
                    sourceShape = s;
                    break;
                }

                if (sourceShape == null)
                {
                    Console.Error.WriteLine("No shape found on the source page to clone.");
                    return;
                }

                // Create a new Shape instance and copy the source shape into it
                Shape clonedShape = new Shape();
                clonedShape.Copy(sourceShape);

                // Modify the width of the cloned shape (example width: 5.0 inches)
                clonedShape.XForm.Width.Value = 5.0;

                // Determine the target page (different from source)
                Page targetPage;
                if (diagram.Pages.Count > 1)
                {
                    // Use the second page if it exists
                    targetPage = diagram.Pages[1];
                }
                else
                {
                    // Create a new page and add it to the diagram
                    Page newPage = new Page();
                    diagram.Pages.Add(newPage);
                    targetPage = newPage;
                }

                // Add the cloned shape to the target page
                targetPage.Shapes.Add(clonedShape);

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}