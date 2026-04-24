using System;
using LabApi.Features;
using LabApi.Loader;
using LabApi.Loader.Features.Plugins;

namespace RepeatCommand;

public partial class Main : Plugin<Config>
{
    public static Main? Instance = null;
    public override void Enable()
    {
        Instance = this;
        ClientCommandAllowed = Instance.Config.ClientCommand;
    }

    public override void Disable()
    {
        Instance = null;
    }
}

public partial class Main
{
    public override string Name => "RepeatCommand";
    public override string Description => "Uses a `repeat` command to permit repeating of commands.";
    public override string Author => "z5tm";

    public override Version Version => new(1,0,1);
    public override Version RequiredApiVersion => new(LabApiProperties.CompiledVersion);
    public bool ClientCommandAllowed { get; set; }
}