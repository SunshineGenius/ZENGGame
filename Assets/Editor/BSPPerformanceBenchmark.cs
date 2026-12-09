// Place this file in Assets/Editor/BSPPerformanceBenchmark.cs.
// It does not belong in Assets/Tests and does not change production scripts.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using ZENGGame.World.Generation;

public static class BSPPerformanceBenchmark
{
    private static readonly int[] Sizes = { 32, 48, 64, 96, 128, 160 };
    private const int Trials = 30;
    private const int BaseSeed = 1000;

    [MenuItem("Tools/Performance/Run BSP Size Benchmark")]
    public static void RunSizeBenchmark()
    {
        RunExperiment("BSP_Size_Benchmark.csv", false);
    }

    [MenuItem("Tools/Performance/Run BSP Depth Benchmark")]
    public static void RunDepthBenchmark()
    {
        RunExperiment("BSP_Depth_Benchmark.csv", true);
    }

    private static void RunExperiment(string fileName, bool depthSweep)
    {
        var output = new StringBuilder();
        output.AppendLine("experiment,width,height,grid_cells,max_split_depth,seed,rooms,graph_edges,connected,generation_ms,bfs_validation_ms,error");
        int failures = 0;
        int[] widthValues = depthSweep ? new[] { 96 } : Sizes;
        int[] depthValues = depthSweep ? new[] { 2, 4, 6, 8 } : new[] { 4 };
        int sampleCount = widthValues.Length * depthValues.Length * Trials;
        int current = 0;
        try
        {
            foreach (int size in widthValues)
            foreach (int depth in depthValues)
            {
                var config = new MapGenerationSettings
                {
                    width = size, height = size,
                    minRoomSize = 5, maxRoomSize = 10,
                    maxSplitDepth = depth, corridorWidth = 1,
                    randomSeed = false
                };
                config.Validate();
                // Warm-up runs are not included in CSV.
                for (int i = 0; i < 3; ++i)
                    new BSPGenerationStrategy().Generate(config, BaseSeed + i);
                for (int i = 0; i < Trials; ++i)
                {
                    int seed = BaseSeed + i;
                    int rooms = 0, edges = 0;
                    bool connected = false;
                    double generateMs = 0, validationMs = 0;
                    string error = "";
                    try
                    {
                        // Collect outside the timed region to reduce inter-run variation.
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                        GC.Collect();
                        var stopwatch = Stopwatch.StartNew();
                        MapData map = new BSPGenerationStrategy().Generate(config, seed);
                        stopwatch.Stop();
                        generateMs = stopwatch.Elapsed.TotalMilliseconds;
                        rooms = map.Rooms.Count;
                        edges = map.Graph != null ? map.Graph.Edges.Count : 0;
                        stopwatch.Restart();
                        connected = MapConnectivityValidator.AllRoomsReachable(map);
                        stopwatch.Stop();
                        validationMs = stopwatch.Elapsed.TotalMilliseconds;
                    }
                    catch (Exception ex)
                    {
                        ++failures;
                        error = ex.GetType().Name + ": " + ex.Message;
                    }
                    output.Append(depthSweep ? "depth" : "size").Append(',')
                        .Append(size).Append(',').Append(size).Append(',').Append(size * size).Append(',')
                        .Append(depth).Append(',').Append(seed).Append(',').Append(rooms).Append(',')
                        .Append(edges).Append(',').Append(connected ? "true" : "false").Append(',')
                        .Append(generateMs.ToString("F6", CultureInfo.InvariantCulture)).Append(',')
                        .Append(validationMs.ToString("F6", CultureInfo.InvariantCulture)).Append(',')
                        .Append('"').Append(error.Replace("\"", "\"\"")).Append('"').AppendLine();
                    current++;
                    EditorUtility.DisplayProgressBar("BSP benchmarking", $"{current}/{sampleCount} samples", (float)current / sampleCount);
                }
            }
        }
        finally { EditorUtility.ClearProgressBar(); }
        var path = EditorUtility.SaveFilePanel("Save BSP benchmark CSV", "", fileName, "csv");
        if (string.IsNullOrEmpty(path))
        {
            UnityEngine.Debug.LogWarning("BSP benchmark completed; save dialog canceled. No CSV file was saved.");
            return;
        }
        File.WriteAllText(path, output.ToString(), new UTF8Encoding(true));
        UnityEngine.Debug.Log($"BSP benchmark saved to {path}; {current} samples; {failures} exceptions. Note: generation_ms includes the connectivity check performed by Generate().");
    }
}
