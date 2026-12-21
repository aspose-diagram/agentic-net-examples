using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output log file path
        string logPath = "user_cells.txt";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Open a StreamWriter to write the log file
            using (StreamWriter writer = new StreamWriter(logPath, false))
            {
                // Iterate through all pages in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Iterate through all user-defined cells of the current shape
                        foreach (User userCell in shape.Users)
                        {
                            // Log shape ID, shape universal name, user cell name and its current value
                            string line = $"ShapeID: {shape.ID}, ShapeNameU: {shape.NameU}, UserCell: {userCell.NameU}, Value: {userCell.Value.Val}";
                            writer.WriteLine(line);
                        }
                    }
                }
            }

            Console.WriteLine($"User-defined cells have been logged to: {logPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}