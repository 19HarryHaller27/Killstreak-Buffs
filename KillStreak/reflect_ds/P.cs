using System;
using System.IO;
using System.Linq;
using System.Reflection;
// Set VINTAGE_STORY_PATH to the game folder, or this falls back to the placeholder in Directory.Build.props.
var game = Environment.GetEnvironmentVariable("VINTAGE_STORY_PATH");
if (string.IsNullOrWhiteSpace(game)) game = @"C:\Path\To\Vintagestory";
var t = Assembly.LoadFile(Path.Combine(game, "VintagestoryAPI.dll"))
    .GetType("Vintagestory.API.Common.DamageSource");
if (t is { IsValueType: true })
    Console.WriteLine("DamageSource is value type, fields:" + t.Name);
if (t != null)
    foreach (var f in t.GetFields(BindingFlags.Instance | BindingFlags.Public))
        Console.WriteLine("F " + f.Name + " " + f.FieldType);
foreach (var p in t!.GetProperties(BindingFlags.Instance | BindingFlags.Public))
    Console.WriteLine("P " + p.Name);
foreach (var m in t.GetMethods().Where(m => m.Name is "GetCauseEntity" or "get_SourceEntity" or "toString" or "ToString"))
    Console.WriteLine("M " + m);
