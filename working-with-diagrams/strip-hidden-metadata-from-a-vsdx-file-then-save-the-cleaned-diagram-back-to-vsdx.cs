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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Report whether the diagram contains hidden information
                bool hasHidden = diagram.HasHiddenInfo();
                Console.WriteLine($"Diagram has hidden information: {hasHidden}");

                // Remove all hidden metadata (personal info, shapes, masters, styles, data record sets)
                int flags = (int)(RemoveHiddenInfoItem.PersonalInfo |
                                  RemoveHiddenInfoItem.Shapes |
                                  RemoveHiddenInfoItem.Masters |
                                  RemoveHiddenInfoItem.Styles |
                                  RemoveHiddenInfoItem.DataRecordSets);
                diagram.RemoveHiddenInformation(flags);

                // Save the cleaned diagram back to VSDX format
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Cleaned diagram saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}