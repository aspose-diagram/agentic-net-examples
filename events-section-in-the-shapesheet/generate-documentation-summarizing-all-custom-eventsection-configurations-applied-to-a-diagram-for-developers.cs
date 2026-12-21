using System;
using System.IO;
using System.Text;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing the diagram to analyze.
        string inputPath = "input.vsdx";
        // Output text file that will contain the event summary.
        string outputPath = "event_summary.txt";

        // Verify that the input file exists before proceeding.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block to ensure proper disposal.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // StringBuilder to accumulate the documentation text.
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("Custom EventSection Summary");
                sb.AppendLine("==========================");
                sb.AppendLine();

                // Iterate through all pages in the diagram.
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page.
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes.
                        if (shape.Del == BOOL.True)
                            continue;

                        // Collect non‑empty event formulas for the current shape.
                        var events = new System.Collections.Generic.List<(string EventName, string Formula)>();

                        // EventDrop
                        if (shape.Event?.EventDrop?.Ufe?.F != null && !string.IsNullOrWhiteSpace(shape.Event.EventDrop.Ufe.F))
                            events.Add(("EventDrop", shape.Event.EventDrop.Ufe.F));

                        // EventDblClick
                        if (shape.Event?.EventDblClick?.Ufe?.F != null && !string.IsNullOrWhiteSpace(shape.Event.EventDblClick.Ufe.F))
                            events.Add(("EventDblClick", shape.Event.EventDblClick.Ufe.F));

                        // EventXFMod
                        if (shape.Event?.EventXFMod?.Ufe?.F != null && !string.IsNullOrWhiteSpace(shape.Event.EventXFMod.Ufe.F))
                            events.Add(("EventXFMod", shape.Event.EventXFMod.Ufe.F));

                        // EventMultiDrop
                        if (shape.Event?.EventMultiDrop?.Ufe?.F != null && !string.IsNullOrWhiteSpace(shape.Event.EventMultiDrop.Ufe.F))
                            events.Add(("EventMultiDrop", shape.Event.EventMultiDrop.Ufe.F));

                        // TheText
                        if (shape.Event?.TheText?.Ufe?.F != null && !string.IsNullOrWhiteSpace(shape.Event.TheText.Ufe.F))
                            events.Add(("TheText", shape.Event.TheText.Ufe.F));

                        // TheData
                        if (shape.Event?.TheData?.Ufe?.F != null && !string.IsNullOrWhiteSpace(shape.Event.TheData.Ufe.F))
                            events.Add(("TheData", shape.Event.TheData.Ufe.F));

                        // If the shape has any custom events, document them.
                        if (events.Count > 0)
                        {
                            sb.AppendLine($"Page: {page.NameU} (ID: {page.ID})");
                            sb.AppendLine($"  Shape: {shape.NameU} (ID: {shape.ID})");
                            foreach (var ev in events)
                            {
                                sb.AppendLine($"    {ev.EventName}: {ev.Formula}");
                            }
                            sb.AppendLine();
                        }
                    }
                }

                // Write the accumulated documentation to the output file.
                try
                {
                    File.WriteAllText(outputPath, sb.ToString());
                    Console.WriteLine($"Event summary written to: {outputPath}");
                }
                catch (Exception writeEx)
                {
                    Console.Error.WriteLine($"Failed to write output file: {writeEx.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            // Capture any Aspose.Diagram related errors.
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}