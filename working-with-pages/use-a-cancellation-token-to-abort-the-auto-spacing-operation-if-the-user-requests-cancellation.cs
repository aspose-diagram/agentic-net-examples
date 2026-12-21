using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Aspose.Diagram;
using Aspose.Diagram.AutoLayout;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        Diagram diagram;
        try
        {
            // Load the diagram.
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Ensure there is at least one page.
        if (diagram.Pages.Count == 0)
        {
            Console.Error.WriteLine("The diagram contains no pages.");
            return;
        }

        // Get the first page.
        Page page = diagram.Pages[0];

        // Configure auto-space options using correct property names.
        AutoSpaceOptions options = new AutoSpaceOptions
        {
            DistanceInHorizontal = 0.5,
            DistanceInVertical = 0.5
        };

        // Create a cancellation token source.
        CancellationTokenSource cts = new CancellationTokenSource();

        // Start a background task to listen for user cancellation.
        Task.Run(() =>
        {
            Console.WriteLine("Press 'c' to cancel the auto-spacing operation...");
            var key = Console.ReadKey(true);
            if (key.KeyChar == 'c' || key.KeyChar == 'C')
            {
                cts.Cancel();
                Console.WriteLine("Cancellation requested.");
            }
        });

        // Perform auto-spacing with cancellation support.
        try
        {
            Task autoSpaceTask = Task.Run(() =>
            {
                // Throw if cancellation was already requested.
                cts.Token.ThrowIfCancellationRequested();

                // Execute the auto-spacing operation.
                page.AutoSpaceShapes(page.Shapes, options);
            }, cts.Token);

            // Wait for the task to complete, observing cancellation.
            autoSpaceTask.Wait(cts.Token);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Auto-spacing operation was cancelled by the user.");
            return;
        }
        catch (AggregateException aggEx)
        {
            // Unwrap aggregate exceptions.
            foreach (var ex in aggEx.InnerExceptions)
            {
                Console.Error.WriteLine($"Error during auto-spacing: {ex.Message}");
            }
            return;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during auto-spacing: {ex.Message}");
            return;
        }

        // Save the modified diagram.
        try
        {
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved successfully to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to save diagram: {ex.Message}");
        }
    }
}