using System;
using System.IO;
using System.Diagnostics;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputIndividualPath = "output_individual.vsdx";
        string outputUniformPath = "output_uniform.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Desired page size (in inches)
        double newWidth = 8.5;
        double newHeight = 11.0;

        // -----------------------------------------------------------------
        // Resize pages individually and measure performance
        // -----------------------------------------------------------------
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                Stopwatch sw = Stopwatch.StartNew();

                // Iterate through each page and set size separately
                foreach (Page page in diagram.Pages)
                {
                    page.PageSheet.PageProps.PageWidth.Value = newWidth;
                    page.PageSheet.PageProps.PageHeight.Value = newHeight;
                }

                sw.Stop();
                Console.WriteLine($"Individual resizing time: {sw.ElapsedMilliseconds} ms");

                // Save the modified diagram
                diagram.Save(outputIndividualPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during individual resizing: {ex.Message}");
            return;
        }

        // -----------------------------------------------------------------
        // Apply uniform size to all pages (using the same loop logic) and measure performance
        // -----------------------------------------------------------------
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                Stopwatch sw = Stopwatch.StartNew();

                // Apply the same size to every page
                foreach (Page page in diagram.Pages)
                {
                    page.PageSheet.PageProps.PageWidth.Value = newWidth;
                    page.PageSheet.PageProps.PageHeight.Value = newHeight;
                }

                sw.Stop();
                Console.WriteLine($"Uniform resizing time: {sw.ElapsedMilliseconds} ms");

                // Save the modified diagram
                diagram.Save(outputUniformPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during uniform resizing: {ex.Message}");
            return;
        }
    }
}