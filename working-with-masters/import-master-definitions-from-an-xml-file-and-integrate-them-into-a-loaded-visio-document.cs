using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define file paths
        string inputPath = "input.vsdx";
        string xmlPath = "masters.xml";
        string outputPath = "output.vsdx";

        // Verify input Visio file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Verify XML definition file exists
        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {xmlPath}");
            return;
        }

        try
        {
            // Load the existing Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Load and parse the XML containing master definitions
            XDocument xDoc = XDocument.Load(xmlPath);
            XElement root = xDoc.Root;
            if (root == null)
            {
                Console.Error.WriteLine("XML file does not contain a root element.");
                return;
            }

            // Iterate over each Master element in the XML
            foreach (XElement masterElem in root.Elements("Master"))
            {
                // Retrieve required Name attribute
                XAttribute nameAttr = masterElem.Attribute("Name");
                if (nameAttr == null)
                {
                    Console.Error.WriteLine("Master element missing 'Name' attribute; skipping.");
                    continue;
                }
                string masterName = nameAttr.Value;

                // Determine master ID (int). Use provided ID attribute if valid; otherwise generate a simple int ID.
                int masterId;
                XAttribute idAttr = masterElem.Attribute("ID");
                if (idAttr != null && int.TryParse(idAttr.Value, out int parsedId))
                {
                    masterId = parsedId;
                }
                else
                {
                    // Fallback: use lower 32 bits of current ticks
                    masterId = (int)(DateTime.Now.Ticks & 0xFFFFFFFF);
                }

                // Create a new Master object and set core properties
                Master master = new Master();
                master.Name = masterName;
                master.ID = masterId;
                master.UniqueID = Guid.NewGuid(); // assign a new GUID
                master.Hidden = BOOL.False; // ensure the master is visible

                // Optional: enable name‑based matching and automatic icon update
                master.MatchByName = BOOL.True;
                master.IconUpdate = BOOL.True;

                // Add the newly created master to the diagram's master collection
                diagram.Masters.Add(master);
            }

            // Refresh the diagram to synchronize internal structures
            diagram.Refresh();

            // Save the updated diagram with the imported masters
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}