using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram paths
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";

        // Validate input files exist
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
            // Load both diagrams inside using blocks
            using (Diagram diagram1 = new Diagram(inputPath))
            using (Diagram diagram2 = new Diagram(secondPath))
            {
                int pageCount1 = diagram1.Pages.Count;
                int pageCount2 = diagram2.Pages.Count;
                int maxPages = Math.Max(pageCount1, pageCount2);

                // Iterate through all pages present in either diagram
                for (int pageIndex = 0; pageIndex < maxPages; pageIndex++)
                {
                    // Retrieve pages if they exist
                    Page page1 = pageIndex < pageCount1 ? diagram1.Pages[pageIndex] : null;
                    Page page2 = pageIndex < pageCount2 ? diagram2.Pages[pageIndex] : null;

                    if (page1 == null)
                    {
                        Console.WriteLine($"Page {pageIndex + 1} added in second diagram.");
                        continue;
                    }
                    if (page2 == null)
                    {
                        Console.WriteLine($"Page {pageIndex + 1} removed in second diagram.");
                        continue;
                    }

                    // Build dictionaries of shapes keyed by name (fallback to ID)
                    Dictionary<string, Shape> shapes1 = new Dictionary<string, Shape>(StringComparer.OrdinalIgnoreCase);
                    foreach (Shape shape in page1.Shapes)
                    {
                        string key = !string.IsNullOrEmpty(shape.Name) ? shape.Name : shape.ID.ToString();
                        if (!shapes1.ContainsKey(key))
                            shapes1.Add(key, shape);
                    }

                    Dictionary<string, Shape> shapes2 = new Dictionary<string, Shape>(StringComparer.OrdinalIgnoreCase);
                    foreach (Shape shape in page2.Shapes)
                    {
                        string key = !string.IsNullOrEmpty(shape.Name) ? shape.Name : shape.ID.ToString();
                        if (!shapes2.ContainsKey(key))
                            shapes2.Add(key, shape);
                    }

                    // Compare shapes present in the first diagram
                    foreach (KeyValuePair<string, Shape> kvp in shapes1)
                    {
                        string shapeKey = kvp.Key;
                        Shape shape1 = kvp.Value;

                        if (!shapes2.TryGetValue(shapeKey, out Shape shape2))
                        {
                            Console.WriteLine($"Shape '{shapeKey}' on page {pageIndex + 1} removed in second diagram.");
                            continue;
                        }

                        // Compare each supported event cell
                        CompareEventFormula(shape1.Event.EventDblClick, shape2.Event.EventDblClick, "EventDblClick", shapeKey, pageIndex);
                        CompareEventFormula(shape1.Event.EventXFMod, shape2.Event.EventXFMod, "EventXFMod", shapeKey, pageIndex);
                        CompareEventFormula(shape1.Event.EventDrop, shape2.Event.EventDrop, "EventDrop", shapeKey, pageIndex);
                        CompareEventFormula(shape1.Event.EventMultiDrop, shape2.Event.EventMultiDrop, "EventMultiDrop", shapeKey, pageIndex);
                        CompareEventFormula(shape1.Event.TheText, shape2.Event.TheText, "TheText", shapeKey, pageIndex);
                        CompareEventFormula(shape1.Event.TheData, shape2.Event.TheData, "TheData", shapeKey, pageIndex);
                    }

                    // Detect shapes added in the second diagram
                    foreach (KeyValuePair<string, Shape> kvp in shapes2)
                    {
                        if (!shapes1.ContainsKey(kvp.Key))
                        {
                            Console.WriteLine($"Shape '{kvp.Key}' on page {pageIndex + 1} added in second diagram.");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagrams: {ex.Message}");
        }
    }

    // Helper method to compare two event cells (dynamic) and report differences
    private static void CompareEventFormula(dynamic cell1, dynamic cell2, string eventName, string shapeKey, int pageIndex)
    {
        // Retrieve the formula string safely; if the cell or its Ufe is null, treat as empty
        string formula1 = cell1?.Ufe?.F ?? string.Empty;
        string formula2 = cell2?.Ufe?.F ?? string.Empty;

        if (!string.Equals(formula1, formula2, StringComparison.Ordinal))
        {
            Console.WriteLine($"Shape '{shapeKey}' on page {pageIndex + 1} event '{eventName}' changed:");
            Console.WriteLine($"  Old: \"{formula1}\"");
            Console.WriteLine($"  New: \"{formula2}\"");
        }
    }
}
