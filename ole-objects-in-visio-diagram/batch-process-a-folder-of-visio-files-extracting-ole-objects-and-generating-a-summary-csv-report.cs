using System;
using System.IO;
using System.Text;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio files
        string inputFolder = "input";
        // Output folder for extracted OLE files
        string outputFolder = "output";
        // Path for the CSV summary report
        string outputReportPath = "outputReport.csv";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Prepare CSV header
        StringBuilder csvBuilder = new StringBuilder();
        csvBuilder.AppendLine("DiagramFile,PageIndex,ShapeId,OLESource,ExtractedFile,SizeBytes");

        // Get all Visio files in the input folder (common extensions)
        string[] visioFiles = Directory.GetFiles(inputFolder, "*.*", SearchOption.TopDirectoryOnly);
        foreach (string visioFilePath in visioFiles)
        {
            string extension = Path.GetExtension(visioFilePath).ToLowerInvariant();
            if (extension != ".vsdx" && extension != ".vsd" && extension != ".vdx")
                continue; // Skip non-Visio files

            try
            {
                // Load the Visio diagram
                Diagram diagram = new Diagram(visioFilePath);

                // Iterate through pages
                for (int pageIndex = 0; pageIndex < diagram.Pages.Count; pageIndex++)
                {
                    Aspose.Diagram.Page page = diagram.Pages[pageIndex];

                    // Iterate through shapes on the page
                    foreach (Aspose.Diagram.Shape shape in page.Shapes)
                    {
                        // Identify OLE objects via ForeignData
                        if (shape.ForeignData != null && shape.ForeignData.ObjectData != null && shape.ForeignData.ObjectData.Length > 0)
                        {
                            try
                            {
                                // Extract OLE binary data
                                byte[] oleData = shape.ForeignData.ObjectData;
                                string oleSource = shape.ForeignData.ObjectSourceFullName ?? string.Empty;

                                // Determine file extension for the extracted OLE data
                                string oleExtension = Path.GetExtension(oleSource);
                                if (string.IsNullOrEmpty(oleExtension))
                                    oleExtension = ".bin";

                                // Build a unique file name for the extracted OLE object
                                string diagramBaseName = Path.GetFileNameWithoutExtension(visioFilePath);
                                string extractedFileName = $"{diagramBaseName}_page{pageIndex}_shape{shape.ID}{oleExtension}";
                                string extractedFilePath = Path.Combine(outputFolder, extractedFileName);

                                // Save the OLE data to a file
                                File.WriteAllBytes(extractedFilePath, oleData);

                                // Append entry to CSV report
                                csvBuilder.AppendLine($"{Path.GetFileName(visioFilePath)},{pageIndex},{shape.ID},\"{oleSource}\",{extractedFileName},{oleData.Length}");
                            }
                            catch (Exception ex)
                            {
                                Console.Error.WriteLine($"Error extracting OLE from shape ID {shape.ID} in file {visioFilePath}: {ex.Message}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file {visioFilePath}: {ex.Message}");
            }
        }

        try
        {
            // Write the CSV summary report
            File.WriteAllText(outputReportPath, csvBuilder.ToString());
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error writing CSV report to {outputReportPath}: {ex.Message}");
        }
    }
}