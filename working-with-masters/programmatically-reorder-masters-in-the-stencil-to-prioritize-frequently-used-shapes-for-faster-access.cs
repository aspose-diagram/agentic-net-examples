using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input stencil file containing masters
        string stencilPath = "stencil.vssx";
        // Diagram that uses the masters (to determine frequency)
        string diagramPath = "input.vsdx";
        // Output stencil with reordered masters
        string outputStencilPath = "output.vssx";

        // Verify input files exist
        if (!File.Exists(stencilPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {stencilPath}");
            return;
        }
        if (!File.Exists(diagramPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {diagramPath}");
            return;
        }

        try
        {
            // Load the diagram that uses the masters
            Diagram diagram = new Diagram(diagramPath);

            // Load the stencil containing the masters to be reordered
            Diagram stencil = new Diagram(stencilPath);

            // Count how many times each master is used in the diagram
            Dictionary<string, int> masterUsage = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True) continue;

                    // If the shape is based on a master, count it
                    if (shape.Master != null && !string.IsNullOrEmpty(shape.Master.Name))
                    {
                        string masterName = shape.Master.Name;
                        if (masterUsage.ContainsKey(masterName))
                            masterUsage[masterName]++;
                        else
                            masterUsage[masterName] = 1;
                    }
                }
            }

            // Collect all masters from the stencil into a list
            List<Master> mastersList = new List<Master>();
            foreach (Master master in stencil.Masters)
            {
                mastersList.Add(master);
            }

            // Sort masters by usage count descending (unused masters get count 0)
            mastersList.Sort((m1, m2) =>
            {
                int usage1 = masterUsage.ContainsKey(m1.Name) ? masterUsage[m1.Name] : 0;
                int usage2 = masterUsage.ContainsKey(m2.Name) ? masterUsage[m2.Name] : 0;
                // Higher usage first
                int compare = usage2.CompareTo(usage1);
                // If usage equal, keep original alphabetical order for stability
                return compare != 0 ? compare : string.Compare(m1.Name, m2.Name, StringComparison.OrdinalIgnoreCase);
            });

            // Remove all masters from the stencil collection
            foreach (Master master in mastersList)
            {
                // Ensure the master still exists before removal
                if (stencil.Masters.IsExist(master.Name))
                {
                    stencil.Masters.Remove(master);
                }
            }

            // Add masters back in the new order
            foreach (Master master in mastersList)
            {
                stencil.Masters.Add(master);
            }

            // Save the reordered stencil
            stencil.Save(outputStencilPath, SaveFileFormat.Vssx);
            Console.WriteLine($"Reordered stencil saved to: {outputStencilPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing files: {ex.Message}");
        }
    }
}