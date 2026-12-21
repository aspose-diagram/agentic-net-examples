using System;
using System.IO;
using System.Diagnostics;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output locations.
        string inputFolder = "input";
        string outputFolder = "output";
        string logPath = "conversion_log.csv";

        // Verify the input folder exists.
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure the output folder exists.
        Directory.CreateDirectory(outputFolder);

        // Prepare the CSV log file with a header if it does not exist.
        if (!File.Exists(logPath))
        {
            try
            {
                File.WriteAllText(logPath, "FileName,DurationMs" + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to create log file: {ex.Message}");
                return;
            }
        }

        // Get all Visio files in the input folder (VSD and VSDX).
        string[] visioFiles = Directory.GetFiles(inputFolder, "*.*", SearchOption.TopDirectoryOnly);
        foreach (string filePath in visioFiles)
        {
            string extension = Path.GetExtension(filePath).ToLowerInvariant();
            if (extension != ".vsd" && extension != ".vsdx")
            {
                // Skip non‑Visio files.
                continue;
            }

            // Start timing the conversion.
            Stopwatch stopwatch = Stopwatch.StartNew();

            try
            {
                // Load the Visio diagram.
                Diagram diagram = new Diagram(filePath);

                // Determine the CSV output path.
                string outputCsvPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(filePath) + ".csv");

                // Save the diagram as CSV.
                diagram.Save(outputCsvPath, SaveFileFormat.Csv);
            }
            catch (Exception ex)
            {
                // Log any errors that occur during loading or saving.
                Console.Error.WriteLine($"Error processing file '{filePath}': {ex.Message}");
                continue;
            }
            finally
            {
                // Stop the timer regardless of success or failure.
                stopwatch.Stop();
            }

            // Record the elapsed time in milliseconds.
            long elapsedMs = stopwatch.ElapsedMilliseconds;

            // Append the result to the log CSV.
            try
            {
                string logLine = $"{Path.GetFileName(filePath)},{elapsedMs}{Environment.NewLine}";
                File.AppendAllText(logPath, logLine);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to write log entry for '{filePath}': {ex.Message}");
            }
        }
    }
}