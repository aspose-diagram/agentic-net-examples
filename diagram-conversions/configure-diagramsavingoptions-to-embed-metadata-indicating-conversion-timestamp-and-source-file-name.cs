using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Add a custom property for the conversion timestamp
                CustomProp timestampProp = new CustomProp();
                timestampProp.Name = "ConversionTimestamp";
                timestampProp.PropType = PropType.String;
                timestampProp.CustomValue.ValueString = DateTime.UtcNow.ToString("o");
                diagram.DocumentProps.CustomProps.Add(timestampProp);

                // Add a custom property for the source file name
                CustomProp sourceProp = new CustomProp();
                sourceProp.Name = "SourceFileName";
                sourceProp.PropType = PropType.String;
                sourceProp.CustomValue.ValueString = Path.GetFileName(inputPath);
                diagram.DocumentProps.CustomProps.Add(sourceProp);

                // NOTE: DiagramSavingOptions class does not exist in the current API.
                // The required metadata is stored via custom document properties added above.
                // Save the diagram in VSDX format.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}