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

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip shapes without user-defined cells
                    if (shape.Users == null || shape.Users.Count == 0)
                        continue;

                    // Look for a specific user-defined cell, e.g., "Status"
                    User? statusUser = null;
                    foreach (User user in shape.Users)
                    {
                        // Compare the universal name (NameU) to identify the cell
                        if (string.Equals(user.NameU, "Status", StringComparison.OrdinalIgnoreCase))
                        {
                            statusUser = user;
                            break;
                        }
                    }

                    // If the "Status" cell is not present, continue to next shape
                    if (statusUser == null)
                        continue;

                    // Retrieve the cell value as a string
                    string cellValue = statusUser.Value.Val ?? string.Empty;

                    // Apply conditional color formatting based on the cell value
                    // High -> Red, Medium -> Orange, Low -> Green, otherwise -> Light Gray
                    string rgbColor;
                    if (string.Equals(cellValue, "High", StringComparison.OrdinalIgnoreCase))
                    {
                        rgbColor = "RGB(255,0,0)"; // Red
                    }
                    else if (string.Equals(cellValue, "Medium", StringComparison.OrdinalIgnoreCase))
                    {
                        rgbColor = "RGB(255,165,0)"; // Orange
                    }
                    else if (string.Equals(cellValue, "Low", StringComparison.OrdinalIgnoreCase))
                    {
                        rgbColor = "RGB(0,128,0)"; // Green
                    }
                    else
                    {
                        rgbColor = "RGB(211,211,211)"; // Light Gray for unknown values
                    }

                    // Set the shape's fill foreground color using the determined RGB value
                    shape.Fill.FillForegnd.Ufe.F = rgbColor;
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}