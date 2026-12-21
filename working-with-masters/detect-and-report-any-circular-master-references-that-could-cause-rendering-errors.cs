using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        Diagram diagram;
        try
        {
            // Load the diagram
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Build adjacency list: master -> masters referenced by shapes inside it
        var adjacency = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

        try
        {
            foreach (Master master in diagram.Masters)
            {
                string masterName = master.Name;
                if (!adjacency.ContainsKey(masterName))
                    adjacency[masterName] = new List<string>();

                // Examine each shape within the master
                foreach (Shape shape in master.Shapes)
                {
                    // Skip logically deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // If the shape itself uses another master, record the reference
                    if (shape.Master != null)
                    {
                        string referencedMasterName = shape.Master.Name;
                        // Avoid adding duplicate edges
                        if (!adjacency[masterName].Contains(referencedMasterName))
                            adjacency[masterName].Add(referencedMasterName);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error while building master reference graph: {ex.Message}");
            return;
        }

        // Detect cycles using depth‑first search
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var recursionStack = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var cycles = new List<List<string>>();

        void Dfs(string node, List<string> path)
        {
            visited.Add(node);
            recursionStack.Add(node);
            path.Add(node);

            if (adjacency.TryGetValue(node, out var neighbours))
            {
                foreach (var neighbour in neighbours)
                {
                    if (!visited.Contains(neighbour))
                    {
                        Dfs(neighbour, path);
                    }
                    else if (recursionStack.Contains(neighbour))
                    {
                        // Cycle detected – extract the cycle path
                        int startIndex = path.IndexOf(neighbour);
                        if (startIndex >= 0)
                        {
                            var cycle = path.GetRange(startIndex, path.Count - startIndex);
                            cycles.Add(cycle);
                        }
                    }
                }
            }

            recursionStack.Remove(node);
            path.RemoveAt(path.Count - 1);
        }

        // Run DFS from each master
        foreach (var masterName in adjacency.Keys)
        {
            if (!visited.Contains(masterName))
            {
                Dfs(masterName, new List<string>());
            }
        }

        // Report results
        if (cycles.Count == 0)
        {
            Console.WriteLine("No circular master references detected.");
        }
        else
        {
            Console.WriteLine("Circular master references found:");
            int count = 1;
            foreach (var cycle in cycles)
            {
                Console.WriteLine($"{count}: {string.Join(" -> ", cycle)} -> {cycle[0]}");
                count++;
            }
        }
    }
}