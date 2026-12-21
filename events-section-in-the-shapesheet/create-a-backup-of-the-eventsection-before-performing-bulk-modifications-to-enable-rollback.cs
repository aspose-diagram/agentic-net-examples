using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Backup dictionary: shape ID (long) -> event formulas
            var eventBackup = new Dictionary<long, ShapeEventBackup>();

            // Iterate through all pages and shapes to backup EventSection data
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Store current event formulas
                    var backup = new ShapeEventBackup
                    {
                        EventDrop = shape.Event.EventDrop.Ufe.F,
                        EventDblClick = shape.Event.EventDblClick.Ufe.F,
                        EventXFMod = shape.Event.EventXFMod.Ufe.F,
                        EventMultiDrop = shape.Event.EventMultiDrop.Ufe.F
                    };
                    eventBackup[shape.ID] = backup;
                }
            }

            // Perform bulk modifications on the EventSection of each shape
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Example modification: set EventDrop formula to a custom CALLTHIS
                    shape.Event.EventDrop.Ufe.F = "CALLTHIS(\"ModifiedEvent\")";

                    // Additional modifications can be added here as needed
                    // shape.Event.EventDblClick.Ufe.F = "CALLTHIS(\"ModifiedDblClick\")";
                }
            }

            // Rollback: restore original event formulas from the backup
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    if (eventBackup.TryGetValue(shape.ID, out ShapeEventBackup backup))
                    {
                        shape.Event.EventDrop.Ufe.F = backup.EventDrop;
                        shape.Event.EventDblClick.Ufe.F = backup.EventDblClick;
                        shape.Event.EventXFMod.Ufe.F = backup.EventXFMod;
                        shape.Event.EventMultiDrop.Ufe.F = backup.EventMultiDrop;
                    }
                }
            }

            // Save the diagram after rollback (or after modifications if rollback is omitted)
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    // Helper class to store event formulas for a shape
    private class ShapeEventBackup
    {
        public string EventDrop { get; set; }
        public string EventDblClick { get; set; }
        public string EventXFMod { get; set; }
        public string EventMultiDrop { get; set; }
    }
}