using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram paths
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";
        // Output diff report path
        string outputReportPath = "outputReport.txt";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(secondPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {secondPath}");
            return;
        }

        try
        {
            // Load first diagram
            using (Diagram diagram1 = new Diagram(inputPath))
            // Load second diagram
            using (Diagram diagram2 = new Diagram(secondPath))
            {
                // Build dictionaries of modules by name for quick lookup
                Dictionary<string, VbaModule> modules1 = new Dictionary<string, VbaModule>(StringComparer.OrdinalIgnoreCase);
                foreach (VbaModule mod in diagram1.VbaProject.Modules)
                {
                    if (!modules1.ContainsKey(mod.Name))
                        modules1.Add(mod.Name, mod);
                }

                Dictionary<string, VbaModule> modules2 = new Dictionary<string, VbaModule>(StringComparer.OrdinalIgnoreCase);
                foreach (VbaModule mod in diagram2.VbaProject.Modules)
                {
                    if (!modules2.ContainsKey(mod.Name))
                        modules2.Add(mod.Name, mod);
                }

                // Prepare report lines
                List<string> reportLines = new List<string>();
                reportLines.Add($"VBA Comparison Report - {DateTime.Now}");
                reportLines.Add($"First diagram: {inputPath}");
                reportLines.Add($"Second diagram: {secondPath}");
                reportLines.Add(string.Empty);

                // Check modules present in first diagram
                foreach (KeyValuePair<string, VbaModule> kvp in modules1)
                {
                    string moduleName = kvp.Key;
                    VbaModule mod1 = kvp.Value;

                    if (modules2.TryGetValue(moduleName, out VbaModule mod2))
                    {
                        // Both diagrams have the module – compare code
                        string code1 = mod1.Codes ?? string.Empty;
                        string code2 = mod2.Codes ?? string.Empty;

                        if (code1 == code2)
                        {
                            reportLines.Add($"Module '{moduleName}': No differences.");
                        }
                        else
                        {
                            reportLines.Add($"Module '{moduleName}': Differences found:");
                            // Simple line-by-line diff
                            string[] lines1 = code1.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
                            string[] lines2 = code2.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
                            int maxLines = Math.Max(lines1.Length, lines2.Length);
                            for (int i = 0; i < maxLines; i++)
                            {
                                string line1 = i < lines1.Length ? lines1[i] : string.Empty;
                                string line2 = i < lines2.Length ? lines2[i] : string.Empty;
                                if (line1 != line2)
                                {
                                    reportLines.Add($"  Line {i + 1}:");
                                    reportLines.Add($"    First : {line1}");
                                    reportLines.Add($"    Second: {line2}");
                                }
                            }
                        }
                    }
                    else
                    {
                        // Module missing in second diagram
                        reportLines.Add($"Module '{moduleName}' exists only in the first diagram.");
                    }

                    reportLines.Add(string.Empty);
                }

                // Check for modules present only in second diagram
                foreach (string moduleName in modules2.Keys)
                {
                    if (!modules1.ContainsKey(moduleName))
                    {
                        reportLines.Add($"Module '{moduleName}' exists only in the second diagram.");
                        reportLines.Add(string.Empty);
                    }
                }

                // Write report to file
                File.WriteAllLines(outputReportPath, reportLines);
                Console.WriteLine($"Diff report generated: {outputReportPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagrams: {ex.Message}");
        }
    }
}