using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Properties;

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

        // Variables to hold original built‑in property values
        DateTime originalCreated;
        string originalCreator;
        string originalTitle;

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Capture built‑in properties before modification
            originalCreated = diagram.DocumentProps.TimeCreated;
            originalCreator = diagram.DocumentProps.Creator;
            originalTitle = diagram.DocumentProps.Title;

            // Create a new custom property
            CustomProp customProp = new CustomProp();
            customProp.Name = "SampleCustomProp";
            customProp.PropType = PropType.String;
            customProp.CustomValue.ValueString = "CustomValue";

            // Add the custom property to the document
            diagram.DocumentProps.CustomProps.Add(customProp);

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during modification and saving: {ex.Message}");
            return;
        }

        // Variables to hold built‑in property values after reload
        DateTime reloadedCreated;
        string reloadedCreator;
        string reloadedTitle;

        try
        {
            // Reload the saved diagram
            Diagram reloadedDiagram = new Diagram(outputPath);

            // Capture built‑in properties after modification
            reloadedCreated = reloadedDiagram.DocumentProps.TimeCreated;
            reloadedCreator = reloadedDiagram.DocumentProps.Creator;
            reloadedTitle = reloadedDiagram.DocumentProps.Title;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during reloading the diagram: {ex.Message}");
            return;
        }

        // Validate that built‑in properties have not changed
        try
        {
            if (originalCreated != reloadedCreated)
                throw new Exception("Created date has changed after adding custom properties.");

            if (!string.Equals(originalCreator, reloadedCreator, StringComparison.Ordinal))
                throw new Exception("Creator property has changed after adding custom properties.");

            if (!string.Equals(originalTitle, reloadedTitle, StringComparison.Ordinal))
                throw new Exception("Title property has changed after adding custom properties.");

            Console.WriteLine("Validation successful: Built‑in properties remain unchanged.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Validation failed: {ex.Message}");
        }
    }
}