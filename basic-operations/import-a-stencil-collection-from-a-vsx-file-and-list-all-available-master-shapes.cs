using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Path to the VSX stencil file.
        string stencilPath = "stencil.vsx";

        // Verify that the stencil file exists.
        if (!File.Exists(stencilPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {stencilPath}");
            return;
        }

        try
        {
            // Load the stencil file as a Diagram using the VSX format.
            using (Diagram stencilDiagram = new Diagram(stencilPath, LoadFileFormat.Vsx))
            {
                // List all master shapes available in the stencil.
                Console.WriteLine("Masters available in the stencil:");
                foreach (Master master in stencilDiagram.Masters)
                {
                    // Output the master name.
                    Console.WriteLine($"- {master.Name}");
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during loading or processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}