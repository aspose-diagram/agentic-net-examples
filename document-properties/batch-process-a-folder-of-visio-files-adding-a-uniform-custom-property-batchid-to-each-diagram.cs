using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio files
        string inputFolder = "input";
        // Output folder for processed files
        string outputFolder = "output";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Generate a uniform BatchId value for this run
        string batchIdValue = Guid.NewGuid().ToString();

        // Get all Visio files in the input folder (VSDX and VSD formats)
        string[] visioFiles = Directory.GetFiles(inputFolder, "*.vsdx");
        string[] visioFilesLegacy = Directory.GetFiles(inputFolder, "*.vsd");
        string[] allFiles = new string[visioFiles.Length + visioFilesLegacy.Length];
        visioFiles.CopyTo(allFiles, 0);
        visioFilesLegacy.CopyTo(allFiles, visioFiles.Length);

        foreach (string filePath in allFiles)
        {
            try
            {
                // Load the diagram
                using (Diagram diagram = new Diagram(filePath))
                {
                    // Access custom properties collection
                    var customProps = diagram.DocumentProps.CustomProps;

                    // Remove existing BatchId property if present
                    CustomProp existingProp = null;
                    foreach (CustomProp prop in customProps)
                    {
                        if (string.Equals(prop.Name, "BatchId", StringComparison.OrdinalIgnoreCase))
                        {
                            existingProp = prop;
                            break;
                        }
                    }
                    if (existingProp != null)
                    {
                        customProps.Remove(existingProp);
                    }

                    // Create and add new BatchId custom property
                    CustomProp batchProp = new CustomProp();
                    batchProp.Name = "BatchId";
                    batchProp.PropType = PropType.String;
                    batchProp.CustomValue.ValueString = batchIdValue;
                    customProps.Add(batchProp);

                    // Prepare output file path with "_batch" suffix
                    string fileName = Path.GetFileNameWithoutExtension(filePath);
                    string extension = Path.GetExtension(filePath);
                    string outputPath = Path.Combine(outputFolder, $"{fileName}_batch{extension}");

                    // Save the updated diagram
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }

                Console.WriteLine($"Processed and saved: {filePath}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file '{filePath}': {ex.Message}");
            }
        }
    }
}