using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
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
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            while (true)
            {
                Console.WriteLine("\n--- Diagram Pages ---");
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    Page page = diagram.Pages[i];
                    Console.WriteLine($"{i}: {page.Name}");
                }

                Console.Write("Enter page index to edit (or 'q' to quit and save): ");
                string pageInput = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(pageInput) || pageInput.Trim().ToLower() == "q")
                {
                    break; // Exit loop to save
                }

                if (!int.TryParse(pageInput, out int pageIndex) || pageIndex < 0 || pageIndex >= diagram.Pages.Count)
                {
                    Console.WriteLine("Invalid page index.");
                    continue;
                }

                Page selectedPage = diagram.Pages[pageIndex];

                Console.WriteLine($"\n--- Shapes on Page '{selectedPage.Name}' ---");
                foreach (Shape shape in selectedPage.Shapes)
                {
                    // Shape ID is unique within the page
                    Console.WriteLine($"ID: {shape.ID}, Name: {shape.Name}");
                }

                Console.Write("Enter shape ID to edit (or 'b' to go back): ");
                string shapeInput = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(shapeInput) || shapeInput.Trim().ToLower() == "b")
                {
                    continue; // Back to page selection
                }

                if (!long.TryParse(shapeInput, out long shapeId))
                {
                    Console.WriteLine("Invalid shape ID.");
                    continue;
                }

                Shape selectedShape;
                try
                {
                    selectedShape = selectedPage.Shapes.GetShape(shapeId);
                }
                catch
                {
                    Console.WriteLine("Shape not found on the selected page.");
                    continue;
                }

                // Interactive editing of user-defined cells
                while (true)
                {
                    Console.WriteLine($"\n--- User-defined Cells for Shape ID {selectedShape.ID} ---");
                    if (selectedShape.Users.Count == 0)
                    {
                        Console.WriteLine("No user-defined cells found.");
                    }
                    else
                    {
                        for (int i = 0; i < selectedShape.Users.Count; i++)
                        {
                            User user = selectedShape.Users[i];
                            Console.WriteLine($"{i}: Name='{user.Name}', NameU='{user.NameU}', Value='{user.Value.Val}', Prompt='{user.Prompt.Value}'");
                        }
                    }

                    Console.WriteLine("Options: [e]dit cell, [a]dd new cell, [b]ack to shape selection");
                    Console.Write("Choose an option: ");
                    string option = Console.ReadLine()?.Trim().ToLower();

                    if (option == "b")
                    {
                        break; // Back to shape selection
                    }
                    else if (option == "e")
                    {
                        if (selectedShape.Users.Count == 0)
                        {
                            Console.WriteLine("No cells to edit.");
                            continue;
                        }

                        Console.Write("Enter cell index to edit: ");
                        string editIndexInput = Console.ReadLine();
                        if (!int.TryParse(editIndexInput, out int editIndex) || editIndex < 0 || editIndex >= selectedShape.Users.Count)
                        {
                            Console.WriteLine("Invalid cell index.");
                            continue;
                        }

                        User cellToEdit = selectedShape.Users[editIndex];
                        Console.Write($"Current value is '{cellToEdit.Value.Val}'. Enter new value: ");
                        string newValue = Console.ReadLine();
                        if (newValue != null)
                        {
                            cellToEdit.Value.Val = newValue;
                            Console.WriteLine("Value updated.");
                        }
                    }
                    else if (option == "a")
                    {
                        // Create a new user-defined cell
                        User newUser = new User();

                        Console.Write("Enter cell Name (row name): ");
                        string name = Console.ReadLine();
                        newUser.Name = string.IsNullOrWhiteSpace(name) ? "UserCell" : name.Trim();

                        Console.Write("Enter cell NameU (universal name): ");
                        string nameU = Console.ReadLine();
                        newUser.NameU = string.IsNullOrWhiteSpace(nameU) ? newUser.Name : nameU.Trim();

                        Console.Write("Enter cell Value: ");
                        string value = Console.ReadLine();
                        newUser.Value.Val = value ?? string.Empty;

                        Console.Write("Enter cell Prompt (description): ");
                        string prompt = Console.ReadLine();
                        newUser.Prompt.Value = prompt ?? string.Empty;

                        selectedShape.Users.Add(newUser);
                        Console.WriteLine("New user-defined cell added.");
                    }
                    else
                    {
                        Console.WriteLine("Invalid option.");
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"\nDiagram saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}