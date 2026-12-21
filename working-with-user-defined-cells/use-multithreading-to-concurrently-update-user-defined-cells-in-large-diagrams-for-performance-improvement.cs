using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        Diagram diagram = null;
        try
        {
            // Load the Visio diagram
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        try
        {
            // Iterate through each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Collect all shapes on the current page into a list for parallel processing
                List<Shape> shapes = new List<Shape>();
                foreach (Shape shp in page.Shapes)
                {
                    shapes.Add(shp);
                }

                // Update user-defined cells concurrently
                Parallel.ForEach(shapes, shape =>
                {
                    // Lock the shape to ensure thread‑safe modifications
                    lock (shape)
                    {
                        bool cellFound = false;
                        // Search for an existing user‑defined cell named "MyCell"
                        foreach (User userCell in shape.Users)
                        {
                            if (string.Equals(userCell.NameU, "MyCell", StringComparison.OrdinalIgnoreCase))
                            {
                                // Update the cell value
                                userCell.Value.Val = "Updated";
                                cellFound = true;
                                break;
                            }
                        }

                        // If the cell does not exist, create and add it
                        if (!cellFound)
                        {
                            User newUser = new User();
                            newUser.Name = "MyCell";
                            newUser.NameU = "MyCell";
                            newUser.Value.Val = "Updated";
                            // Prompt is optional; leave it empty
                            shape.Users.Add(newUser);
                        }
                    }
                });
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error while updating user‑defined cells: {ex.Message}");
            return;
        }

        try
        {
            // Save the modified diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to save diagram: {ex.Message}");
        }
    }
}