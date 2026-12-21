using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure there is at least one page and one shape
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

            // Retrieve the first shape for inspection
            Shape shape = page.Shapes[0];

            // Check if the shape has user-defined cells (fields)
            if (shape.Users == null || shape.Users.Count == 0)
            {
                Console.WriteLine("The selected shape has no user-defined fields.");
                return;
            }

            Console.WriteLine($"User-defined fields for shape ID {shape.ID}:");

            // Iterate over each user-defined cell
            foreach (User userField in shape.Users)
            {
                string fieldName = userField.NameU ?? string.Empty;
                string fieldValue = userField.Value?.Val ?? string.Empty;
                string dataType;

                // Determine the data type based on the value content
                if (int.TryParse(fieldValue, out _))
                {
                    dataType = "Integer";
                }
                else if (double.TryParse(fieldValue, out _))
                {
                    dataType = "Double";
                }
                else if (DateTime.TryParse(fieldValue, out _))
                {
                    dataType = "DateTime";
                }
                else
                {
                    dataType = "String";
                }

                Console.WriteLine($"- Name: {fieldName}, Type: {dataType}, Value: {fieldValue}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}