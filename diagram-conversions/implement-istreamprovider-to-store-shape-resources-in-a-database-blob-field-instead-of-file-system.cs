using System;
using System.IO;
using System.Data;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class DbStreamProvider : IStreamProvider
{
    // Simulated in‑memory database table to store resource binary data.
    private static readonly DataTable _resourceTable = CreateResourceTable();

    // Tracks active memory streams for each resource path during saving.
    private readonly Dictionary<string, MemoryStream> _activeStreams = new Dictionary<string, MemoryStream>();

    // Creates a DataTable with Path (PK) and Data columns.
    private static DataTable CreateResourceTable()
    {
        var table = new DataTable("Resources");
        table.Columns.Add("Path", typeof(string));
        table.Columns.Add("Data", typeof(byte[]));
        // Use System.Data.DataColumn to avoid ambiguity with Aspose.Diagram.DataColumn.
        table.PrimaryKey = new System.Data.DataColumn[] { table.Columns["Path"] };
        return table;
    }

    // Called by Aspose before writing a resource (image, shape, etc.).
    public void InitStream(StreamProviderOptions options)
    {
        try
        {
            // Create a fresh memory stream for the resource.
            var ms = new MemoryStream();
            // Assign the stream to the options so Aspose writes into it.
            options.Stream = ms;
            // Keep the stream indexed by the default resource path.
            _activeStreams[options.DefaultPath] = ms;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error initializing stream for {options.DefaultPath}: {ex.Message}");
            throw;
        }
    }

    // Called by Aspose after the resource has been written.
    public void CloseStream(StreamProviderOptions options)
    {
        try
        {
            // Retrieve the memory stream associated with this resource.
            if (_activeStreams.TryGetValue(options.DefaultPath, out MemoryStream ms))
            {
                ms.Flush();
                byte[] data = ms.ToArray();

                // Insert or update the simulated database row.
                var row = _resourceTable.Rows.Find(options.DefaultPath);
                if (row == null)
                {
                    row = _resourceTable.NewRow();
                    row["Path"] = options.DefaultPath;
                    row["Data"] = data;
                    _resourceTable.Rows.Add(row);
                }
                else
                {
                    row["Data"] = data;
                }

                // Clean up.
                ms.Dispose();
                _activeStreams.Remove(options.DefaultPath);
            }
            else
            {
                Console.Error.WriteLine($"No active stream found for {options.DefaultPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error closing stream for {options.DefaultPath}: {ex.Message}");
            throw;
        }
    }

    // Helper to display stored resources (demonstration purpose).
    public static void PrintStoredResources()
    {
        Console.WriteLine("Resources stored in simulated database:");
        foreach (DataRow row in _resourceTable.Rows)
        {
            string path = row["Path"] as string;
            byte[] data = row["Data"] as byte[];
            Console.WriteLine($"- {path}: {data?.Length ?? 0} bytes");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file.
        string inputPath = "input.vsdx";
        // Output HTML file.
        string outputPath = "output.html";

        // Verify the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block (mandatory pattern).
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure HTML save options with the custom stream provider.
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                htmlOptions.StreamProvider = new DbStreamProvider();

                // Save the diagram to HTML; resources are captured by the provider.
                diagram.Save(outputPath, htmlOptions);
            }

            // After saving, display the resources stored in the simulated database.
            DbStreamProvider.PrintStoredResources();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}