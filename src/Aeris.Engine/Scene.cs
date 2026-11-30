using System.Text.Json;

namespace Aeris.Engine;

public enum PrimitiveKind { Cube }

public sealed class SceneObject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "Cube";
    public PrimitiveKind Primitive { get; set; } = PrimitiveKind.Cube;
    public double X { get; set; }
    public double Y { get; set; }
    public double Z { get; set; }
}

public sealed class Scene
{
    public List<SceneObject> Objects { get; set; } = [];

    public SceneObject AddCube()
    {
        var cube = new SceneObject { Name = $"Cube {Objects.Count + 1}" };
        Objects.Add(cube);
        return cube;
    }

    public static Scene Load(string path)
    {
        var scene = JsonSerializer.Deserialize<Scene>(File.ReadAllText(path))
            ?? throw new InvalidDataException("Scene is empty.");
        if (scene.Objects is null || scene.Objects.Any(x => x is null || x.Id == Guid.Empty ||
            !Enum.IsDefined(x.Primitive) || !double.IsFinite(x.X) ||
            !double.IsFinite(x.Y) || !double.IsFinite(x.Z)))
            throw new InvalidDataException("Scene contains an invalid object.");
        if (scene.Objects.Select(x => x.Id).Distinct().Count() != scene.Objects.Count)
            throw new InvalidDataException("Scene contains duplicate object IDs.");
        return scene;
    }

    public void Save(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        var temporary = path + ".tmp";
        File.WriteAllText(temporary, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(temporary, path, true);
    }
}
