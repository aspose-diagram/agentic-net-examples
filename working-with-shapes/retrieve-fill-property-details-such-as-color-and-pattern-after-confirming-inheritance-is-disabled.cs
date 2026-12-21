using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Ensure fill inheritance is disabled by assigning current values back to themselves
                    shape.Fill.FillForegnd.Value = shape.Fill.FillForegnd.Value;
                    shape.Fill.FillBkgnd.Value = shape.Fill.FillBkgnd.Value;
                    shape.Fill.FillPattern.Value = shape.Fill.FillPattern.Value;
                    shape.Fill.FillForegndTrans.Value = shape.Fill.FillForegndTrans.Value;
                    shape.Fill.FillBkgndTrans.Value = shape.Fill.FillBkgndTrans.Value;

                    // Retrieve fill details
                    string foreColor = shape.Fill.FillForegnd.Value;
                    string backColor = shape.Fill.FillBkgnd.Value;
                    int pattern = shape.Fill.FillPattern.Value;
                    double foreTransparency = shape.Fill.FillForegndTrans.Value;
                    double backTransparency = shape.Fill.FillBkgndTrans.Value;

                    // Output the retrieved fill information
                    Console.WriteLine($"Shape ID: {shape.ID}, Name: {shape.Name}");
                    Console.WriteLine($"  Fill Foreground Color: {foreColor}");
                    Console.WriteLine($"  Fill Background Color: {backColor}");
                    Console.WriteLine($"  Fill Pattern: {pattern}");
                    Console.WriteLine($"  Foreground Transparency (0=opaque): {foreTransparency}");
                    Console.WriteLine($"  Background Transparency (0=opaque): {backTransparency}");
                    Console.WriteLine();
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}