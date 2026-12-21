using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram path (must exist)
        string inputPath = "input.vsdx";
        // Output diagram path (will be created/overwritten)
        string outputPath = "output.vsdx";
        // Log file path for recording changes
        string logPath = "changes.log";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Store original values of user-defined cells
            var originalValues = new Dictionary<(long shapeId, string userName), string>();

            // Capture initial user-defined cell values
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True) continue;

                    foreach (User user in shape.Users)
                    {
                        var key = (shape.ID, user.Name);
                        originalValues[key] = user.Value.Val;
                    }
                }
            }

            // ----- Simulate modifications to user-defined cells -----
            // For demonstration, update a cell named "Version" on each shape if it exists
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.Del == BOOL.True) continue;

                    foreach (User user in shape.Users)
                    {
                        if (string.Equals(user.Name, "Version", StringComparison.OrdinalIgnoreCase))
                        {
                            // Set new version value (e.g., current timestamp)
                            user.Value.Val = DateTime.UtcNow.ToString("o");
                        }
                    }
                }
            }

            // Prepare a list to hold change log entries
            var changeLog = new List<string>();

            // Detect changes by comparing current values with the captured originals
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.Del == BOOL.True) continue;

                    foreach (User user in shape.Users)
                    {
                        var key = (shape.ID, user.Name);
                        if (originalValues.TryGetValue(key, out string oldValue))
                        {
                            string newValue = user.Value.Val;
                            if (!string.Equals(oldValue, newValue, StringComparison.Ordinal))
                            {
                                // Record change: ShapeId, UserCellName, OldValue -> NewValue
                                string logEntry = $"ShapeId={shape.ID}, UserCell='{user.Name}' changed from '{oldValue}' to '{newValue}'";
                                changeLog.Add(logEntry);
                            }
                        }
                    }
                }
            }

            // Write changes to the log file if any were detected
            if (changeLog.Count > 0)
            {
                File.WriteAllLines(logPath, changeLog);
                Console.WriteLine($"Changes logged to: {logPath}");
            }
            else
            {
                Console.WriteLine("No changes detected in user-defined cells.");
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors encountered during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}