using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output CSV file path
        string outputPath = "output.csv";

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

            // Open a StreamWriter for the CSV output
            using (StreamWriter writer = new StreamWriter(outputPath))
            {
                // Write CSV header
                writer.WriteLine("ShapeID,UserName,UserValue,UserPrompt");

                // Iterate through all pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Retrieve the shape identifier
                        long shapeId = shape.ID;

                        // Ensure the Users collection is not null
                        if (shape.Users != null)
                        {
                            // Iterate over each user-defined cell
                            foreach (User user in shape.Users)
                            {
                                // Extract name, value, and prompt
                                string name = user.NameU ?? string.Empty;
                                string value = user.Value?.Val ?? string.Empty;
                                string prompt = user.Prompt?.Value ?? string.Empty;

                                // Write a CSV line for this user-defined cell
                                writer.WriteLine($"{shapeId},{EscapeCsv(name)},{EscapeCsv(value)},{EscapeCsv(prompt)}");
                            }
                        }
                    }
                }
            }

            Console.WriteLine($"User-defined cell data exported successfully to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    // Helper method to escape CSV fields containing commas or quotes
    private static string EscapeCsv(string field)
    {
        if (field.Contains("\""))
        {
            field = field.Replace("\"", "\"\"");
        }
        if (field.Contains(",") || field.Contains("\"") || field.Contains("\n") || field.Contains("\r"))
        {
            field = $"\"{field}\"";
        }
        return field;
    }
}