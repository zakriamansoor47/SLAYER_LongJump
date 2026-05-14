using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Utils;
using CounterStrikeSharp.API.Modules.Admin;
using System.Text.Json.Serialization;

namespace SLAYER_LongJump;

public class SLAYER_LongJumpConfig : BasePluginConfig
{
    [JsonPropertyName("JumpBoost")] public float JumpBoost { get; set; } = 1.0f;
    [JsonPropertyName("OnlyApplyForceInZAxis")] public bool OnlyApplyForceInZAxis { get; set; } = true;
    [JsonPropertyName("AdminFlagForLongJump")] public string AdminFlagForLongJump { get; set; } = "@css/root";
}
public class SLAYER_LongJump : BasePlugin, IPluginConfig<SLAYER_LongJumpConfig>
{
    public override string ModuleName => "SLAYER_LongJump";
    public override string ModuleVersion => "1.0.1";
    public override string ModuleAuthor => "SLAYER";
    public override string ModuleDescription => "Makes you jump higher";
    public required SLAYER_LongJumpConfig Config {get; set;}
    public void OnConfigParsed(SLAYER_LongJumpConfig config)
    {
        Config = config;
    }
    public override void Load(bool hotReload)
    {
        Server.ExecuteCommand($"sv_legacy_jump 1");
        RegisterEventHandler<EventPlayerJump>((@event, info) =>
        {
            var player = @event.Userid;
            
            if(player == null || !player.IsValid || !AdminManager.PlayerHasPermissions(player, Config.AdminFlagForLongJump)) return HookResult.Continue;
            Server.NextFrame(() =>
            {
                if (Config.OnlyApplyForceInZAxis) player.PlayerPawn.Value!.BaseVelocity.Add(new Vector(z: 100 * Config.JumpBoost));
                else player.PlayerPawn.Value!.BaseVelocity.Add(new Vector(player.PlayerPawn.Value!.Velocity.X * Config.JumpBoost, player.PlayerPawn.Value!.Velocity.Y * Config.JumpBoost, 100 * Config.JumpBoost));
            });

            return HookResult.Continue;
        });
    }
}