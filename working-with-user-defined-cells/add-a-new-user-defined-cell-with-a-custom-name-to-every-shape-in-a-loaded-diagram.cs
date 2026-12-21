using System;
using System.IO;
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

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages
                for (int p = 0; p < diagram.Pages.Count; p++)
                {
                    Aspose.Diagram.Page page = diagram.Pages[p];

                    // Iterate through all shapes on the current page
                    for (int s = 0; s < page.Shapes.Count; s++)
                    {
                        Shape shape = page.Shapes[s];

                        // Create a new user-defined cell
                        User userCell = new User();
                        userCell.Name = "CustomCell";               // Custom name for the cell
                        userCell.Value.Val = "";                     // Initial value (empty)
                        userCell.Prompt.Value = "Custom user cell"; // Optional prompt text

                        // Add the user-defined cell to the shape
                        shape.Users.Add(userCell);
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}