using System;
using System.Collections.Generic;
using System.Linq;
using CommandSystem;
using EasyTmp;
using LabApi.Features.Console;
using LabApi.Features.Wrappers;
using RemoteAdmin;
using ICommand = CommandSystem.ICommand;

namespace RepeatCommand;

[CommandHandler(typeof(RemoteAdminCommandHandler))]

public partial class Repeat : ICommand
{
    public string Command { get; set; } = Main.Instance?.Config.Name ?? Defaults.Name;
    public string[] Aliases { get; set; } = Main.Instance?.Config.Aliases ?? Defaults.Aliases;
    public string Description { get; set; }  = "Command that permits repeating of other commands.";
    public static Dictionary<Player, int>? RepeatClientPermitted { get; set; }/* = [];*/
    private string Usage { get; } = EasyArgs.Build().CmdArguments($"{Main.Instance?.Config.Name ?? Defaults.Name} amount command").Done();
}
public partial class Repeat
{
    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        response = EasyArgs.Build().Orange("Plugin's instance is").Space().Red("null.").Space().Orange("Exiting.").Done();
        if (Main.Instance == null) 
            return false;
        
        response = EasyArgs.Build().Orange("Sorry, but this command is currently").Space().Red("disabled").Orange(".").Done();
        if (!Main.Instance.Config.RemoteAdminCommand) 
            return false;
        
        var plr = Player.Get(sender);
        
        response = EasyArgs.Build().Red("Error!").Space().Orange("player was null. Returning.").Done();
        if (plr == null)
            return false;
        
        response = EasyArgs.Build().Red("Error:").Space().Orange("you do not have the").Space().Blue("\"ServerConsoleCommands\"").Space().Orange("permission.").Done();
        if (!plr.HasPermission(PlayerPermissions.ServerConsoleCommands))
            return false;
        
        sender.Respond(EasyArgs.Build().Blue("Permission").Space().Green("approved").Orange(".").Done());
        
        response = Usage;
        if (arguments.Count == 0)
            return false;

        if (!int.TryParse(arguments.At(0), out var repeatTimes))
            return false;
        if (repeatTimes > Main.Instance.Config.MaximumRepetitions)
        {
            repeatTimes = Main.Instance.Config.MaximumRepetitions;
            sender.Respond($"<color=orange>[INFO] Noticed repeatTimes was higher than the maximum permitted in the configuration file.</color> <color=orange>(</color><color=blue>{repeatTimes}</color><color=orange>)</color>");
        }
        
        response = Usage + "\n<color=orange>You</color> <color=red>cannot</color> <color=orange>run a command zero times.</color>";
        if (repeatTimes == 0)
            return false;
        
        var args = string.Join(" ", arguments.Skip(1));
        
        Logger.Info($"Player {plr.UserId} (\"{plr.Nickname}\") is running {args}, {repeatTimes} time(s).");
        bool failedAtAll = false;
        string? lastOutput = null;
        
        for (var i = Main.Instance.Config.MinimumRepetitions; i < repeatTimes; i++)
        {
            var output = CommandProcessor.ProcessQuery(args, (CommandSender)sender);
            if (Main.Instance.Config.ExtraLogging) Logger.Debug($"Attempted \"{args}\" for {plr.Nickname}. Output: \"{output}\".");
            if (output.Contains("failed") || output.Contains("Unknown command!")) 
                failedAtAll = true;
            if (i == repeatTimes - 1)
                lastOutput = output;
        }

        lastOutput ??= "Unknown";
        
        response = failedAtAll ? EasyArgs.Build().Red("Failed").Space().Orange($"in one or more commands. Final output: \"{lastOutput}\"").Done() : EasyArgs.Build().Green("Successfully").Space().Orange($"ran \"{args}\" - {arguments.At(0)} times.").Done();
        return true;
    }
}
[CommandHandler(typeof(RemoteAdminCommandHandler))]
public partial class AddRepeatUser : ICommand
{
    public string Command { get; set; } = "AddRepeatUser";
    public string[] Aliases { get; set; } = ["AddRepeatUsers", "AllowRepeat", "PermitRepeat"];
    public string Description { get; set; }  = "Command to allow players to use `.repeat`.";
    private string Usage { get; } = EasyArgs.Build().CmdArguments($"addrepeatuser playerid (int)repeatmax").Done();
}

public partial class AddRepeatUser
{
    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        response = EasyArgs.Build().Orange("Plugin's instance is").Space().Red("null.").Space().Orange("Exiting.").Done();
        if (Main.Instance == null)
            return false;

        response = EasyArgs.Build().Orange("Sorry, but this command is currently").Space().Red("disabled").Orange(". The RA-based repeat command is disabled.").Done();
        if (!Main.Instance.Config.RemoteAdminCommand)
            return false;

        var plr = Player.Get(sender);

        response = EasyArgs.Build().Red("Error!").Space().Orange("player was null. Returning.").Done();
        if (plr == null)
            return false;

        response = EasyArgs.Build().Red("Error:").Space().Orange("you do not have the").Space().Blue("\"ServerConsoleCommands\"").Space().Orange("permission.").Done();
        if (!plr.HasPermission(PlayerPermissions.ServerConsoleCommands))
            return false;
        
        sender.Respond(EasyArgs.Build().Blue("Permission").Space().Green("approved").Orange(".").Done());
        
        response = Usage;
        if (arguments.Count != 2)
            return false;

        response = Usage + $"\n<color=red>Failed</color><color=orange> to get player by ID</color><color=orange> \"</color><color=blue>{arguments.At(0)}</color><color=orange>\", or no maximum repeats was defined. (MaxRepeats: {arguments.At(1)})</color>";
        if (!int.TryParse(arguments.At(0), out var playerId) || !Player.TryGet(playerId, out var targetPlayerObject) || !int.TryParse(arguments.At(1), out var maxRepeats))
            return false;
        
        Main.Instance.ClientCommandAllowed = true;

        
        Repeat.RepeatClientPermitted ??= [];
        Repeat.RepeatClientPermitted[targetPlayerObject] = maxRepeats;
        
        response = EasyArgs.Build().Orange("Added").Space().Blue(targetPlayerObject.Nickname).Space().Orange("to the list.").Done();
        return true;
    }
}

[CommandHandler(typeof(RemoteAdminCommandHandler))]
public partial class RemoveRepeatUser : ICommand
{
    public string Command { get; set; } = "RemoveRepeatUser";
    public string[] Aliases { get; set; } = ["RemoveRepeatUsers", "DenyRepeat", "ForbidRepeat"];
    public string Description { get; set; }  = "Command to disallow players to use `.repeat`.";
    private string Usage { get; } = EasyArgs.Build().CmdArguments($"removerepeatuser playerid").Done();
}

public partial class RemoveRepeatUser
{
    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        response = EasyArgs.Build().Orange("Plugin's instance is").Space().Red("null.").Space().Orange("Exiting.").Done();
        if (Main.Instance == null)
            return false;

        var plr = Player.Get(sender);

        response = EasyArgs.Build().Red("Error!").Space().Orange("player was null. Returning.").Done();
        if (plr == null)
            return false;

        response = EasyArgs.Build().Red("Error:").Space().Orange("you do not have the").Space().Blue("\"ServerConsoleCommands\"").Space().Orange("permission.").Done();
        if (!plr.HasPermission(PlayerPermissions.ServerConsoleCommands))
            return false;
        
        sender.Respond(EasyArgs.Build().Blue("Permission").Space().Green("approved").Orange(".").Done());
        
        response = Usage;
        if (arguments.Count != 1)
            return false;

        response = Usage + $"\n<color=red>Failed</color> <color=orange> to get player by ID</color> <color=orange> \"</color><color=blue>{arguments.At(0)}</color>\"<color=orange>.</color>";
        if (!int.TryParse(arguments.At(0), out var playerId) || !Player.TryGet(playerId, out var targetPlayerObject))
            return false;
        
        Repeat.RepeatClientPermitted ??= [];
        Repeat.RepeatClientPermitted.Remove(targetPlayerObject);
        
        response = EasyArgs.Build().Orange("Removed").Space().Blue(targetPlayerObject.Nickname).Space().Orange("from the list.").Done();
        return true;
    }
}


[CommandHandler(typeof(ClientCommandHandler))]
public partial class RepeatClient : ICommand
{
    public string Command { get; set; } = Main.Instance?.Config.Name ?? Defaults.Name;
    public string[] Aliases { get; set; } = Main.Instance?.Config.Aliases ?? Defaults.Aliases;
    public string Description { get; set; }  = "Client command to repeat commands multiple times.";
    private string Usage { get; } = EasyArgs.Build().CmdArguments($"{Main.Instance?.Config.Name ?? Defaults.Name} amount command").Done();
}

public partial class RepeatClient
{
    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        response = EasyArgs.Build().Orange("Plugin's instance is").Space().Red("null.").Space().Orange("Exiting.").Done();
        if (Main.Instance == null)
            return false;

        response = EasyArgs.Build().Orange("Sorry, but this command is currently").Space().Red("disabled").Orange(".").Done();
        if (!Main.Instance.ClientCommandAllowed)
            return false;

        var plr = Player.Get(sender);

        response = EasyArgs.Build().Red("Error!").Space().Orange("player was null. Returning.").Done();
        if (plr == null)
            return false;

        response = EasyArgs.Build().Red("Error:").Space().Orange($"you are not on the permitted list. Ask a staff member to do `addrepeatuser {plr.PlayerId} [someinteger]`").Done();
        if (Repeat.RepeatClientPermitted != null && !Repeat.RepeatClientPermitted.ContainsKey(plr))
            return false;
        
        sender.Respond(EasyArgs.Build().Blue("Permission").Space().Green("approved").Orange(".").Done());
        
        response = Usage;
        if (arguments.Count <= 2)
            return false;

        response = Usage + $"\n<color=red>Failed</color> <color=orange>to get Repeats. Please use an integer, with no decimals.</color>";
        if (!int.TryParse(arguments.At(0), out var repeatTimes))
            return false;
        
        if (repeatTimes > Main.Instance.Config.MaximumRepetitions)
        {
            repeatTimes = Main.Instance.Config.MaximumRepetitions;
            sender.Respond($"<color=orange>[INFO] Noticed repeatTimes was higher than the maximum permitted in the configuration file.</color> <color=orange>(</color><color=blue>{repeatTimes}</color><color=orange>)</color>");
        }
        
        response = Usage + "\n<color=orange>You</color> <color=red>cannot</color> <color=orange>run a command zero times.</color>";
        if (repeatTimes == 0) return false;
        
        var args = string.Join(" ", arguments.Skip(1));
        
        Logger.Info($"Player {plr.UserId} (\"{plr.Nickname}\") is running {args}, {repeatTimes} time(s).");
        bool failedAtAll = false;
        string lastOutput = "Unknown";
        
        for (var i = 0; i < repeatTimes; i++)
        {
            var output = CommandProcessor.ProcessQuery(args, (CommandSender)sender);
            if (Main.Instance.Config.ExtraLogging) Logger.Debug($"Attempted \"{args}\" for {plr.Nickname}. Output: \"{output}\".");
            if (output.Contains("failed") || output.Contains("Unknown command!")) 
                failedAtAll = true;
            if (i == repeatTimes - 1)
                lastOutput = output;
        }
        
        response = failedAtAll ? EasyArgs.Build().Red("Failed").Space().Orange($"in one or more commands. Final output: \"{lastOutput}\"").Done() : EasyArgs.Build().Green("Successfully").Space().Orange($"ran \"{args}\" - {arguments.At(0)} times.").Done();
        return true;
    }
}
[CommandHandler(typeof(GameConsoleCommandHandler))]
[CommandHandler(typeof(RemoteAdminCommandHandler))]
[CommandHandler(typeof(ClientCommandHandler))]
public partial class ListRepeatUsers : ICommand
{
    public string Command { get; set; } = "ListRepeatUsers";
    public string[] Aliases { get; set; } = ["ListRepeat", "Repeaters", "RepeatList", "lru"];
    public string Description { get; set; }  = "Command to show which players have permission to run `.repeat`.";
    private string Usage { get; } = EasyArgs.Build().CmdArguments($"listrepeatusers").Done();
}

public partial class ListRepeatUsers
{
    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        response = EasyArgs.Build().Orange("Plugin's instance is").Space().Red("null.").Space().Orange("Exiting.").Done();
        if (Main.Instance == null)
            return false;

        response = Usage;
        if (arguments.Count != 0)
            return false;

        
        Repeat.RepeatClientPermitted ??= [];
        var responseBuilder = EasyArgs.Build().NewLine().Orange("List:").NewLine();

        foreach (var target in Repeat.RepeatClientPermitted)
        {
            if (target.Key.DisplayName != target.Key.Nickname)
                responseBuilder.Blue($"{target.Key.Nickname} ({target.Key.DisplayName}) || (MaximumRepeats){target.Value}").NewLine();
            else 
                responseBuilder.Blue($"{target.Key.Nickname} || (MaximumRepeats){target.Value}").NewLine();
        }

        response = responseBuilder.Done();
        return true;
    }
}