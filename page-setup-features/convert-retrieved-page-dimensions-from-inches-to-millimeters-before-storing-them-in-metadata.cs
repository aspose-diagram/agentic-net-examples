using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Properties;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block (ensures proper disposal)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Retrieve the first page (assumes at least one page is present)
                Page page = diagram.Pages[0];

                // Get page dimensions in inches from the page's PageSheet
                double widthInches = page.PageSheet.PageProps.PageWidth.Value;
                double heightInches = page.PageSheet.PageProps.PageHeight.Value;

                // Convert inches to millimeters (1 inch = 25.4 mm)
                double widthMillimeters = widthInches * 25.4;
                double heightMillimeters = heightInches * 25.4;

                // Create a custom property for page width in millimeters
                CustomProp widthProp = new CustomProp
                {
                    Name = "PageWidthMm",
                    PropType = PropType.Number,
                    // Store the numeric value; use ValueNumber for numeric types
                    CustomValue = { ValueNumber = widthMillimeters }
                };

                // Add the width property to the document's custom properties collection
                diagram.DocumentProps.CustomProps.Add(widthProp);

                // Create a custom property for page height in millimeters
                CustomProp heightProp = new CustomProp
                {
                    Name = "PageHeightMm",
                    PropType = PropType.Number,
                    CustomValue = { ValueNumber = heightMillimeters }
                };

                // Add the height property to the document's custom properties collection
                diagram.DocumentProps.CustomProps.Add(heightProp);

                // Save the updated diagram back to a VSDX file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors encountered during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}