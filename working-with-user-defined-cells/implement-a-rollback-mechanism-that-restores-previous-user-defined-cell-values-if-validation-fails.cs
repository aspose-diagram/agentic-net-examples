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

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Store original user-defined cell values for rollback
            var originalValues = new Dictionary<long, Dictionary<string, string>>();

            // Iterate all pages and shapes to capture current values
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.Users.Count > 0)
                    {
                        var userDict = new Dictionary<string, string>();
                        foreach (User user in shape.Users)
                        {
                            // Use NameU as the key (universal name)
                            userDict[user.NameU] = user.Value.Val;
                        }
                        originalValues[shape.ID] = userDict;
                    }
                }
            }

            // Modify user-defined cell values (example modification)
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    foreach (User user in shape.Users)
                    {
                        // Example change: prepend a string to the existing value
                        user.Value.Val = "Modified-" + user.Value.Val;
                    }
                }
            }

            // Validate the modified values (example: ensure they are numeric)
            bool validationFailed = false;
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    foreach (User user in shape.Users)
                    {
                        // Attempt to parse the value as a double
                        if (!double.TryParse(user.Value.Val, out _))
                        {
                            validationFailed = true;
                            break;
                        }
                    }
                    if (validationFailed) break;
                }
                if (validationFailed) break;
            }

            // If validation fails, rollback to original values
            if (validationFailed)
            {
                Console.WriteLine("Validation failed. Rolling back changes...");

                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        if (originalValues.TryGetValue(shape.ID, out var userDict))
                        {
                            foreach (User user in shape.Users)
                            {
                                if (userDict.TryGetValue(user.NameU, out string originalVal))
                                {
                                    user.Value.Val = originalVal;
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                Console.WriteLine("Validation succeeded. Changes will be saved.");
            }

            // Save the diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}