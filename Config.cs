using System.Collections.Generic;
using System.ComponentModel;

namespace RepeatCommand;

public class Config
{
    [Description("The name of the command.")]
    public string Name { get; set; } = "repeat";
    [Description("Aliases to use for the plugin's main command.")]
    public string[] Aliases { get; set; } = ["RepeatForMe", "RepeatNum", "NumRepeat"];
    
    [Description("Maximum amount of times a user can repeat a command using `repeat`.")]
    public int MaximumRepetitions { get; set; } = 100;
    [Description("Minimum amount of times a user can repeat a command using `repeat`.")]
    public int MinimumRepetitions { get; set; } = 0;

    [Description("Whether to permit client (player) console usage. You can add players to the per-round whitelist by doing `addrepeatuser` in RA.")] public bool ClientCommand { get; set; } = false;
    [Description("Whether to permit RA (administrator) console usage.")] public bool RemoteAdminCommand { get; set; } = true;
    // [Description("Whether to permit GameConsole (server console) to utilize the command.")] public bool GameConsoleCommand { get; set; } = true;

    [Description("Whether to enable extra logging. This will spam your console.")]
    public bool ExtraLogging { get; set; } = false;
}