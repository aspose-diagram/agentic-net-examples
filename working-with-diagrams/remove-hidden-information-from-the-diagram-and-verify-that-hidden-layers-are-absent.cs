using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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
                // Check if the diagram contains hidden information before removal
                bool hasHiddenInfo = diagram.HasHiddenInfo();
                Console.WriteLine($"Diagram has hidden information before removal: {hasHiddenInfo}");

                // Remove all hidden information (including hidden layers if any)
                int removeFlags = (int)(RemoveHiddenInfoItem.PersonalInfo |
                                        RemoveHiddenInfoItem.Shapes |
                                        RemoveHiddenInfoItem.Masters |
                                        RemoveHiddenInfoItem.Styles |
                                        RemoveHiddenInfoItem.DataRecordSets);
                diagram.RemoveHiddenInformation(removeFlags);

                // Verify that no hidden layers remain (layers with Visible == FALSE)
                bool hiddenLayerFound = false;
                foreach (Page page in diagram.Pages)
                {
                    // Access layers via the page's PageSheet
                    foreach (Layer layer in page.PageSheet.Layers)
                    {
                        if (layer.Visible.Value == BOOL.False)
                        {
                            hiddenLayerFound = true;
                            Console.WriteLine($"Hidden layer still present: {layer.Name?.Value ?? "(unnamed)"}");
                        }
                    }
                }

                if (!hiddenLayerFound)
                {
                    Console.WriteLine("Verification passed: No hidden layers are present.");
                }
                else
                {
                    Console.WriteLine("Verification failed: Some hidden layers remain.");
                }

                // Save the cleaned diagram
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