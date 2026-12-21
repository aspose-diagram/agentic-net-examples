using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input Visio file and output folder.
        string inputPath = "input.vsdx";
        string outputFolder = "output";

        // Verify input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure the output folder exists.
        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Aggregate all SolutionXML elements into a single string.
            // Each SolutionXML stores its XML content in the XmlValue property.
            string currentSolutionXml = string.Empty;
            foreach (SolutionXML solXml in diagram.SolutionXMLs)
            {
                if (solXml != null && solXml.XmlValue != null)
                {
                    currentSolutionXml += solXml.XmlValue + Environment.NewLine;
                }
            }

            // Path to the stored snapshot of the previous SolutionXML state.
            string snapshotPath = Path.Combine(outputFolder, "snapshot.xml");

            // If no snapshot exists, create one and treat it as the initial version.
            if (!File.Exists(snapshotPath))
            {
                File.WriteAllText(snapshotPath, currentSolutionXml);
                // Save the initial version as a diff file (diff_0.xml).
                string initialDiffPath = Path.Combine(outputFolder, "diff_0.xml");
                File.WriteAllText(initialDiffPath, currentSolutionXml);
                Console.WriteLine("Initial SolutionXML snapshot created.");
                return;
            }

            // Read the previous snapshot.
            string previousSolutionXml = File.ReadAllText(snapshotPath);

            // Compare current and previous XML content.
            if (currentSolutionXml != previousSolutionXml)
            {
                // Generate a diff file name with timestamp.
                string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                string diffFileName = $"diff_{timestamp}.xml";
                string diffPath = Path.Combine(outputFolder, diffFileName);

                // Store the full current XML as the diff (simple approach).
                File.WriteAllText(diffPath, currentSolutionXml);

                // Update the snapshot with the new content.
                File.WriteAllText(snapshotPath, currentSolutionXml);

                Console.WriteLine($"SolutionXML changed. Diff saved to: {diffPath}");
            }
            else
            {
                Console.WriteLine("No changes detected in SolutionXML.");
            }
        }
        catch (Exception ex)
        {
            // Write any Aspose or IO errors to the error console.
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}