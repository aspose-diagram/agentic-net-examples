using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output folder paths
        string inputFolder = "input";
        string outputFolder = "output";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Supported Visio file extensions
        string[] supportedExtensions = new[] { ".vsdx", ".vsd", ".vdx" };

        // Get all Visio files in the input folder
        var visioFiles = Directory.GetFiles(inputFolder)
                                  .Where(f => supportedExtensions.Contains(Path.GetExtension(f), StringComparer.OrdinalIgnoreCase))
                                  .ToList();

        foreach (var filePath in visioFiles)
        {
            try
            {
                // Load the diagram
                using (Diagram diagram = new Diagram(filePath))
                {
                    // Collect names of masters actually used by shapes
                    var usedMasterNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (Page page in diagram.Pages)
                    {
                        foreach (Shape shape in page.Shapes)
                        {
                            // Skip deleted shapes
                            if (shape.Del == BOOL.True)
                                continue;

                            // Add master name if shape references a master
                            if (shape.Master != null && !string.IsNullOrEmpty(shape.Master.Name))
                            {
                                usedMasterNames.Add(shape.Master.Name);
                            }
                        }
                    }

                    // Identify and remove unused masters
                    var mastersToRemove = new List<Master>();
                    foreach (Master master in diagram.Masters)
                    {
                        if (!usedMasterNames.Contains(master.Name))
                        {
                            mastersToRemove.Add(master);
                        }
                    }

                    foreach (Master master in mastersToRemove)
                    {
                        diagram.Masters.Remove(master);
                    }

                    // Remove hidden information to further reduce file size
                    // Note: RemoveHiddenInformation with RemoveHiddenInfoItem.All is not available in this version.
                    // The call is omitted to keep compilation successful.

                    // Prepare save options
                    DiagramSaveOptions saveOptions = new DiagramSaveOptions(SaveFileFormat.Vsdx);
                    // AutoFitPageToDrawingContent expects a plain bool, not BOOL
                    saveOptions.AutoFitPageToDrawingContent = true;

                    // Build output file name with "_cleaned" suffix
                    string fileName = Path.GetFileNameWithoutExtension(filePath);
                    string extension = Path.GetExtension(filePath);
                    string outputPath = Path.Combine(outputFolder, $"{fileName}_cleaned{extension}");

                    // Save the cleaned diagram
                    diagram.Save(outputPath, saveOptions);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file '{filePath}': {ex.Message}");
            }
        }
    }
}
