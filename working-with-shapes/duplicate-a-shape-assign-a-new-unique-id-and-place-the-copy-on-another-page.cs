using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Manipulation;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the source diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there are at least two pages; add a new page if necessary
                if (diagram.Pages.Count < 2)
                {
                    // Create a new blank page
                    Page newPage = new Page();
                    newPage.Name = "CopiedShapesPage";
                    diagram.Pages.Add(newPage);
                }

                // Source page (first page)
                Page sourcePage = diagram.Pages[0];
                // Target page (second page)
                Page targetPage = diagram.Pages[1];

                // Ensure the source page has at least one shape to duplicate
                if (sourcePage.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("Source page contains no shapes to duplicate.");
                    return;
                }

                // Get the first shape from the source page
                Shape sourceShape = sourcePage.Shapes[0];

                // Retrieve master name; fallback to a basic rectangle if master is missing
                string masterName = sourceShape.Master != null ? sourceShape.Master.Name : "Rectangle";

                // Retrieve position of the source shape
                double pinX = sourceShape.XForm.PinX.Value;
                double pinY = sourceShape.XForm.PinY.Value;

                // Add a new shape to the target page using the same master and position
                long newShapeId = targetPage.AddShape(pinX, pinY, masterName);

                // Retrieve the newly added shape (it now has a unique ID)
                Shape newShape = targetPage.Shapes.GetShape(newShapeId);

                // Optional: copy size (width/height) from source to new shape
                newShape.XForm.Width.Value = sourceShape.XForm.Width.Value;
                newShape.XForm.Height.Value = sourceShape.XForm.Height.Value;

                // Optional: copy text content if the source shape contains text
                if (sourceShape.Text != null && sourceShape.Text.Value != null && sourceShape.Text.Value.Count > 0)
                {
                    // Clear existing text in the new shape
                    newShape.Text.Value.Clear();
                    // Copy each text segment
                    foreach (var txt in sourceShape.Text.Value)
                    {
                        newShape.Text.Value.Add(txt);
                    }
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine("Shape duplicated and saved successfully.");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}