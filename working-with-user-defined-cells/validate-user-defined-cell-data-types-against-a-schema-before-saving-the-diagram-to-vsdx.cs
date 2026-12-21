using System;
using System.IO;
using System.Collections.Generic;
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

        // Define a simple schema for user-defined cells (NameU -> expected type)
        var schema = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "Amount", "double" },
            { "Count", "int" },
            { "StartDate", "datetime" },
            { "IsActive", "bool" },
            { "Description", "string" }
        };

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                bool validationFailed = false;

                // Iterate through all pages, shapes, and user-defined cells
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    foreach (Aspose.Diagram.Shape shape in page.Shapes)
                    {
                        foreach (Aspose.Diagram.User user in shape.Users)
                        {
                            // Determine expected type from the schema
                            if (schema.TryGetValue(user.NameU, out string expectedType))
                            {
                                string value = user.Value?.Val ?? string.Empty;
                                bool isValid = true;

                                // Validate based on expected type
                                switch (expectedType.ToLowerInvariant())
                                {
                                    case "double":
                                        isValid = double.TryParse(value, out _);
                                        break;
                                    case "int":
                                        isValid = int.TryParse(value, out _);
                                        break;
                                    case "datetime":
                                        isValid = DateTime.TryParse(value, out _);
                                        break;
                                    case "bool":
                                        isValid = bool.TryParse(value, out _);
                                        break;
                                    case "string":
                                        // Strings are always valid
                                        isValid = true;
                                        break;
                                    default:
                                        // Unknown schema type – treat as invalid
                                        isValid = false;
                                        break;
                                }

                                if (!isValid)
                                {
                                    Console.Error.WriteLine($"Validation failed for shape ID {shape.ID}, user cell '{user.NameU}': expected {expectedType}, value '{value}' is invalid.");
                                    validationFailed = true;
                                }
                            }
                        }
                    }
                }

                // Abort saving if any validation errors were found
                if (validationFailed)
                {
                    Console.Error.WriteLine("Diagram not saved due to validation errors.");
                    return;
                }

                // Save the validated diagram to VSDX format
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved successfully to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}