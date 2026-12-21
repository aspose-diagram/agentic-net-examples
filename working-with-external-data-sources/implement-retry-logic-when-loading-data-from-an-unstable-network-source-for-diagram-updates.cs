using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // URL of the diagram file located on an unstable network source.
        string dataUrl = "https://example.com/sample.vsdx";
        if (!System.IO.File.Exists(dataUrl))
        {
            Console.Error.WriteLine($"File not found: {dataUrl}");
            return;
        }

        // Local path where the updated diagram will be saved.
        string outputPath = "output.vsdx";

        // Maximum number of download attempts.
        int maxRetryAttempts = 3;
        // Initial delay between retries in milliseconds.
        int delayMilliseconds = 1000;

        byte[] diagramData = null;

        // Retry logic for downloading the diagram file.
        using (HttpClient httpClient = new HttpClient())
        {
            for (int attempt = 1; attempt <= maxRetryAttempts; attempt++)
            {
                try
                {
                    // Attempt to download the file.
                    HttpResponseMessage response = httpClient.GetAsync(dataUrl).Result;
                    response.EnsureSuccessStatusCode();
                    diagramData = response.Content.ReadAsByteArrayAsync().Result;
                    // Download succeeded; exit the retry loop.
                    break;
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Download attempt {attempt} failed: {ex.Message}");
                    if (attempt == maxRetryAttempts)
                    {
                        Console.Error.WriteLine("Maximum retry attempts reached. Exiting.");
                        return;
                    }
                    // Wait before the next retry.
                    Thread.Sleep(delayMilliseconds);
                    // Exponential back‑off for subsequent attempts.
                    delayMilliseconds *= 2;
                }
            }
        }

        // Ensure we have data before proceeding.
        if (diagramData == null || diagramData.Length == 0)
        {
            Console.Error.WriteLine("Failed to obtain diagram data.");
            return;
        }

        // Load the diagram from the downloaded byte array and perform updates.
        try
        {
            using (MemoryStream ms = new MemoryStream(diagramData))
            using (Diagram diagram = new Diagram(ms))
            {
                // Example update: refresh all data connections (if any) to ensure latest data.
                // This call synchronizes shape data after any external changes.
                diagram.Refresh();

                // Save the updated diagram to the local output file.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            return;
        }

        Console.WriteLine($"Diagram successfully saved to {outputPath}");
    }
}