using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Free MIT 1-file Unity 6 Editor utility by Meruto Labs.
/// Scans Assets/ materials for active shader keywords and prints the top culprits to the Console.
/// Menu: Tools > Meruto Labs > Free Shader Keyword Quick Audit
/// </summary>
public static class ShaderKeywordQuickAudit
{
    [MenuItem("Tools/Meruto Labs/Free Shader Keyword Quick Audit")]
    public static void Run()
    {
        var guids = AssetDatabase.FindAssets("t:Material", new[] { "Assets" });
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        int scanned = 0;

        for (int i = 0; i < guids.Length; i++)
        {
            var path = AssetDatabase.GUIDToAssetPath(guids[i]);
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null || mat.shaderKeywords == null) continue;
            scanned++;
            foreach (var kw in mat.shaderKeywords)
            {
                if (string.IsNullOrWhiteSpace(kw)) continue;
                counts[kw] = counts.TryGetValue(kw, out var c) ? c + 1 : 1;
            }
        }

        var top = counts.OrderByDescending(kv => kv.Value).Take(25).ToList();
        var summary = string.Join("\n", top.Select(kv => $"  - {kv.Key}: {kv.Value} material(s)"));
        Debug.Log($"[Meruto Labs] Shader Keyword Quick Audit scanned {scanned} material(s), found {counts.Count} unique keyword(s):\n{summary}");
    }
}
