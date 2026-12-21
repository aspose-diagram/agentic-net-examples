using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define paths and folders.
        string masterSourcePath = "masterSource.vsdx";
        string inputFolder = "input";
        string outputFolder = "output";

        // Validate master source file.
        if (!File.Exists(masterSourcePath))
        {
            Console.Error.WriteLine($"Input file does not exist: {masterSourcePath}");
            return;
        }

        // Validate input folder.
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists.
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the diagram that contains the correct master definitions.
            Diagram masterDiagram = new Diagram(masterSourcePath);

            // Build a set of master names from the source diagram.
            HashSet<string> sourceMasterNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (Master master in masterDiagram.Masters)
            {
                if (!string.IsNullOrEmpty(master.Name))
                {
                    sourceMasterNames.Add(master.Name);
                }
            }

            // Process each Visio file in the input folder.
            string[] files = Directory.GetFiles(inputFolder, "*.vsdx");
            foreach (string inputPath in files)
            {
                try
                {
                    // Load the target diagram.
                    Diagram diagram = new Diagram(inputPath);

                    // Add missing masters from the source diagram.
                    foreach (string masterName in sourceMasterNames)
                    {
                        if (!diagram.Masters.IsExist(masterName))
                        {
                            Master? srcMaster = masterDiagram.Masters.GetMasterByName(masterName);
                            if (srcMaster != null)
                            {
                                // Clone the master before adding to avoid reference issues.
                                Master clonedMaster = (Master)srcMaster.Clone();
                                diagram.Masters.Add(clonedMaster);
                            }
                        }
                    }

                    // Remove masters that are not present in the source diagram.
                    List<Master> mastersToRemove = new List<Master>();
                    foreach (Master master in diagram.Masters)
                    {
                        if (!sourceMasterNames.Contains(master.Name))
                        {
                            mastersToRemove.Add(master);
                        }
                    }
                    foreach (Master master in mastersToRemove)
                    {
                        diagram.Masters.Remove(master);
                    }

                    // Save the synchronized diagram to the output folder with a suffix.
                    string fileName = Path.GetFileNameWithoutExtension(inputPath);
                    string outputPath = Path.Combine(outputFolder, $"{fileName}_synced.vsdx");
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"General error: {ex.Message}");
        }
    }
}