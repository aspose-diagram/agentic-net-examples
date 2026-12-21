using System;
using System.IO;
using System.Data;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input diagram exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Simulate fetching data from an OData feed by creating an in‑memory DataTable
            DataTable odataTable = new DataTable();
            odataTable.Columns.Add("ShapeId", typeof(long));
            odataTable.Columns.Add("ExternalValue", typeof(string));

            // Sample rows – in a real scenario these would come from an OData service
            DataRow row1 = odataTable.NewRow();
            row1["ShapeId"] = 1L;
            row1["ExternalValue"] = "Customer A";
            odataTable.Rows.Add(row1);

            DataRow row2 = odataTable.NewRow();
            row2["ShapeId"] = 2L;
            row2["ExternalValue"] = "Customer B";
            odataTable.Rows.Add(row2);

            // Build a lookup dictionary for quick access while iterating shapes
            Dictionary<long, string> odataLookup = new Dictionary<long, string>();
            foreach (DataRow dataRow in odataTable.Rows)
            {
                long shapeId = Convert.ToInt64(dataRow["ShapeId"]);
                string externalValue = dataRow["ExternalValue"].ToString();
                if (!odataLookup.ContainsKey(shapeId))
                {
                    odataLookup.Add(shapeId, externalValue);
                }
            }

            // Iterate through all pages and shapes in the diagram
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Check if there is external data for the current shape ID
                    if (odataLookup.ContainsKey(shape.ID))
                    {
                        string newValue = odataLookup[shape.ID];

                        // Update a custom property named "ExternalValue" if it exists
                        bool propertyFound = false;
                        for (int i = 0; i < shape.Props.Count; i++)
                        {
                            Prop prop = shape.Props[i];
                            if (prop.Name == "ExternalValue")
                            {
                                prop.Value.Val = newValue;
                                propertyFound = true;
                                break;
                            }
                        }

                        // If the property does not exist, create it
                        if (!propertyFound)
                        {
                            Prop newProp = new Prop();
                            newProp.Name = "ExternalValue";
                            newProp.Label.Value = "External Value";
                            newProp.Type.Value = TypePropValue.String;
                            newProp.Value.Val = newValue;
                            shape.Props.Add(newProp);
                        }

                        // Refresh the shape to apply the updated property values
                        shape.RefreshData();
                    }
                }
            }

            // Save the updated diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}