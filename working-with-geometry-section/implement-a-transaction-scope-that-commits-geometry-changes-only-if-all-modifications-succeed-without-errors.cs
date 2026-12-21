using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the original diagram
        Diagram originalDiagram;
        try
        {
            originalDiagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Create an in‑memory backup of the original diagram
        MemoryStream backupStream = new MemoryStream();
        try
        {
            originalDiagram.Save(backupStream, SaveFileFormat.Vsdx);
            backupStream.Position = 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to create backup: {ex.Message}");
            return;
        }

        // Load a working copy from the backup
        Diagram workingDiagram;
        try
        {
            workingDiagram = new Diagram(backupStream);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load working copy: {ex.Message}");
            return;
        }

        // Begin transaction scope: apply all geometry changes
        bool transactionSucceeded = false;
        try
        {
            // Access the first page
            if (workingDiagram.Pages.Count == 0)
                throw new Exception("Diagram contains no pages.");

            Page page = workingDiagram.Pages[0];

            // Ensure there is at least one shape on the page
            if (page.Shapes.Count == 0)
                throw new Exception("Page contains no shapes.");

            // Get the first shape
            Shape shape = page.Shapes[0];

            // Ensure the shape has at least one geometry section
            if (shape.Geoms.Count == 0)
                throw new Exception("Shape contains no geometry sections.");

            // Work with the first geometry
            Geom geom = (Geom)shape.Geoms[0];

            // Create a MoveTo segment (starting point)
            MoveTo move = new MoveTo();
            move.X.Value = 0.0;
            move.Y.Value = 0.0;
            geom.CoordinateCol.Add(move);

            // Create a LineTo segment (draw a line)
            LineTo line = new LineTo();
            line.X.Value = 2.0;
            line.Y.Value = 2.0;
            geom.CoordinateCol.Add(line);

            // Additional geometry modifications can be added here
            // ...

            // If all modifications reach this point, mark transaction as successful
            transactionSucceeded = true;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during geometry modifications: {ex.Message}");
        }

        // Commit or rollback based on transaction outcome
        if (transactionSucceeded)
        {
            try
            {
                // Save the modified diagram to the output file
                workingDiagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved successfully to {outputPath}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to save modified diagram: {ex.Message}");
            }
        }
        else
        {
            Console.Error.WriteLine("Transaction failed. No changes were saved.");
        }
    }
}