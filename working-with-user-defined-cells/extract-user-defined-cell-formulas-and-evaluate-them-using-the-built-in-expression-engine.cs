using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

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

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the current page
                foreach (Shape shape in page.Shapes)
                {
                    // Check if the shape contains any user-defined cells
                    if (shape.Users.Count > 0)
                    {
                        Console.WriteLine($"Page: {page.NameU}, Shape ID: {shape.ID}, Shape Name: {shape.NameU}");

                        // Iterate through each user-defined cell
                        foreach (User userCell in shape.Users)
                        {
                            // Extract the formula/value string from the user-defined cell
                            string cellName = userCell.NameU;
                            string cellFormula = userCell.Value.Val;

                            Console.WriteLine($"  User Cell: {cellName}");
                            Console.WriteLine($"    Formula/Value: {cellFormula}");

                            // TODO: Evaluate the extracted formula using Aspose's built‑in expression engine.
                            // The current Aspose.Diagram API does not provide a direct method for formula evaluation.
                            // Implement the evaluation logic here when the appropriate API becomes available.
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}