using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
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
                // Iterate over all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate over all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip logically deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Collect user-defined cells with empty values
                        List<User> emptyUsers = new List<User>();
                        foreach (User user in shape.Users)
                        {
                            // Check if the cell value is null, empty, or whitespace
                            if (string.IsNullOrWhiteSpace(user.Value?.Val))
                            {
                                emptyUsers.Add(user);
                            }
                        }

                        // Remove the collected empty user-defined cells
                        foreach (User user in emptyUsers)
                        {
                            shape.Users.Remove(user);
                        }
                    }
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}