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
            // Load the source diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // ------------------------------------------------------------
                // 1. Retrieve the master to be cloned (by name)
                // ------------------------------------------------------------
                string masterNameToClone = "Master1";
                Master originalMaster = diagram.Masters.GetMasterByName(masterNameToClone);
                if (originalMaster == null)
                {
                    Console.Error.WriteLine($"Master with name '{masterNameToClone}' not found.");
                    return;
                }

                // ------------------------------------------------------------
                // 2. Clone the master
                // ------------------------------------------------------------
                Master clonedMaster = (Master)originalMaster.Clone();

                // ------------------------------------------------------------
                // 3. Modify the text of each shape within the cloned master
                // ------------------------------------------------------------
                foreach (Shape masterShape in clonedMaster.Shapes)
                {
                    // Skip deleted shapes inside the master
                    if (masterShape.Del == BOOL.True)
                        continue;

                    // Clear existing text runs
                    masterShape.Text.Value.Clear();

                    // Add new text run
                    masterShape.Text.Value.Add(new Txt("Cloned Master Text"));
                }

                // ------------------------------------------------------------
                // 4. Add the cloned master to the diagram's master collection
                // ------------------------------------------------------------
                diagram.Masters.Add(clonedMaster);

                // ------------------------------------------------------------
                // 5. Apply the cloned master to shapes that used the original master
                // ------------------------------------------------------------
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Replace master reference if it matches the original master
                        if (shape.Master != null && shape.Master.Name == originalMaster.Name)
                        {
                            shape.Master = clonedMaster;
                        }
                    }
                }

                // ------------------------------------------------------------
                // 6. Save the modified diagram
                // ------------------------------------------------------------
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}