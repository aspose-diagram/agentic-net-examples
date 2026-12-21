using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputTruePath = "outputTrue.vsdx";
        string outputFalsePath = "outputFalse.vsdx";

        // Verify the input file exists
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
                // Dictionary to store original FillForegnd values for each shape
                Dictionary<long, string> originalFillValues = new Dictionary<long, string>();

                // Stopwatch for performance measurement
                Stopwatch sw = new Stopwatch();

                // ---------- Enable Fill inheritance (set to INHERITED) ----------
                try
                {
                    sw.Start();
                    foreach (Page page in diagram.Pages)
                    {
                        foreach (Shape shape in page.Shapes)
                        {
                            // Store the original FillForegnd value
                            string original = shape.Fill.FillForegnd.Value;
                            originalFillValues[shape.ID] = original;

                            // Enable inheritance by setting the formula to INHERITED()
                            shape.Fill.FillForegnd.Ufe.F = "INHERITED()";
                        }
                    }
                    sw.Stop();
                    Console.WriteLine($"Time to enable Fill inheritance: {sw.ElapsedMilliseconds} ms");
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error while enabling Fill inheritance: {ex.Message}");
                }

                // Save diagram after enabling inheritance
                try
                {
                    diagram.Save(outputTruePath, SaveFileFormat.Vsdx);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error saving diagram with inheritance enabled: {ex.Message}");
                }

                // ---------- Disable Fill inheritance (restore original values) ----------
                try
                {
                    sw.Restart();
                    foreach (Page page in diagram.Pages)
                    {
                        foreach (Shape shape in page.Shapes)
                        {
                            // Restore the original FillForegnd value if we have it
                            if (originalFillValues.TryGetValue(shape.ID, out string original))
                            {
                                shape.Fill.FillForegnd.Value = original;
                            }
                        }
                    }
                    sw.Stop();
                    Console.WriteLine($"Time to disable Fill inheritance: {sw.ElapsedMilliseconds} ms");
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error while disabling Fill inheritance: {ex.Message}");
                }

                // Save diagram after disabling inheritance
                try
                {
                    diagram.Save(outputFalsePath, SaveFileFormat.Vsdx);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error saving diagram with inheritance disabled: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error loading diagram: {ex.Message}");
        }
    }
}