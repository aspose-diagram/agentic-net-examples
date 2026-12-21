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

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);
            
            // Ensure the diagram has at least one page and one shape
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            var page = diagram.Pages[0];
            if (page.Shapes.Count == 0)
            {
                Console.Error.WriteLine("The first page contains no shapes.");
                return;
            }

            // Select the first shape for demonstration
            Shape shape = page.Shapes[0];

            // Index of the field we want to access (example: 5)
            int targetFieldIndex = 5;

            try
            {
                // Attempt to retrieve the specified field
                Field field = shape.Fields[targetFieldIndex];

                // If the field exists, update its value as an example
                field.Value.Val = "Updated Value";

                Console.WriteLine($"Field at index {targetFieldIndex} updated successfully.");
            }
            catch (Exception fieldEx)
            {
                // Log detailed error information when the field does not exist or other errors occur
                Console.Error.WriteLine("Error accessing the specified field:");
                Console.Error.WriteLine($"Exception Type: {fieldEx.GetType().FullName}");
                Console.Error.WriteLine($"Message: {fieldEx.Message}");
                Console.Error.WriteLine($"Stack Trace: {fieldEx.StackTrace}");
                // Continue without modifying the field
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            // Log any unexpected errors during diagram processing
            Console.Error.WriteLine("An error occurred while processing the diagram:");
            Console.Error.WriteLine($"Exception Type: {ex.GetType().FullName}");
            Console.Error.WriteLine($"Message: {ex.Message}");
            Console.Error.WriteLine($"Stack Trace: {ex.StackTrace}");
        }
    }
}