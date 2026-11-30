using Aeris.Engine;

var scene = new Scene();
var first = scene.AddCube();
first.X = 2.5;
var second = scene.AddCube();
if (first.Id == second.Id || first.Name == second.Name) throw new Exception("Cube identity failed.");
var directory = Path.Combine(Path.GetTempPath(), "Aeris.Engine.Tests", Guid.NewGuid().ToString("N"));
try
{
    var path = Path.Combine(directory, "scene.json");
    scene.Save(path);
    var loaded = Scene.Load(path);
    if (loaded.Objects.Count != 2 || loaded.Objects[0].X != 2.5 || loaded.Objects[1].Primitive != PrimitiveKind.Cube)
        throw new Exception("Scene round-trip failed.");
    Console.WriteLine("Aeris scene tests passed.");
}
finally { if (Directory.Exists(directory)) Directory.Delete(directory, true); }
