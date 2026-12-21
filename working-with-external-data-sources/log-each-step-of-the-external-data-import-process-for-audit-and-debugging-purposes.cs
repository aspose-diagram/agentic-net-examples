using System;
using System.IO;
using Aspose.Diagram;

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

        try
        {
            // Load the Visio diagram.
            Console.WriteLine("Loading diagram...");
            Diagram diagram = new Diagram(inputPath);
            Console.WriteLine("Diagram loaded successfully.");

            // Check for existing external data connections.
            if (diagram.DataConnections.Count > 0)
            {
                // Log the number of data connections found.
                Console.WriteLine($"Found {diagram.DataConnections.Count} data connection(s).");

                // Update the first data connection as an example.
                var dataConnection = diagram.DataConnections[0];
                Console.WriteLine($"Original ConnectionString: {dataConnection.ConnectionString}");
                Console.WriteLine($"Original Command: {dataConnection.Command}");

                // Set new connection string and command.
                dataConnection.ConnectionString = "Data Source=ServerName;Initial Catalog=DatabaseName;Integrated Security=True";
                dataConnection.Command = "SELECT * FROM SampleTable";

                Console.WriteLine("Updated ConnectionString and Command for the first data connection.");
            }
            else
            {
                Console.WriteLine("No external data connections found in the diagram.");
            }

            // Refresh the diagram to apply changes and update record sets.
            Console.WriteLine("Refreshing diagram to synchronize record sets...");
            diagram.Refresh();
            Console.WriteLine("Diagram refresh completed.");

            // Save the updated diagram.
            Console.WriteLine("Saving updated diagram...");
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved successfully to {outputPath}.");
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}