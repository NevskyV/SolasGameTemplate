using Solas;
using Solas.Enums;
using Solas.Generated;

namespace GameTemplate;

public static class Program
{
    public static void Main(string[] _)
    {
        Engine.SetSerializer(RuntimeConfig.SerializerName);
        var vfs = new VirtualFileSystem(Directory.GetCurrentDirectory());
        vfs.Mount("assets", "Assets");
        vfs.Mount("engine", "Solas");

        Engine.SetVfs(vfs);
        Engine.EnsureNeededDirectories(
            vfs.GetMountPath("assets"),
            vfs.GetMountPath("engine"),
            vfs.GetPath("engine://Settings"));
        Console.WriteLine(vfs.GetPath("engine://Settings"));
        Engine.LoadEngineSettings(vfs.GetPath("engine://Settings"));
        Engine.CreateUpdateSystems();
        Engine.CreateWorld();
        GeneratedUpdateRegistration.RegisterAll();
        
        Engine.State = GameState.Start;
    }
}