using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using Content.Corvax.Interfaces.Shared;
using Content.Shared.Backmen.Sponsors;
using Content.Shared.Humanoid.Markings;
using Content.Shared.Preferences.Loadouts;
using Robust.Server.Player;
using Robust.Shared.Configuration;
using Robust.Shared.Network;
using Robust.Shared.Prototypes;
using Robust.Shared.Utility;

namespace Content.Server.Backmen.Sponsors;

public sealed class SponsorsManager : ISharedSponsorsManager
{
    [Dependency] private readonly IServerNetManager _netMgr = default!;
    [Dependency] private readonly IPlayerManager _playerManager = default!;
    [Dependency] private readonly IPrototypeManager _prototypeManager = default!;
    [Dependency] private readonly MarkingManager _markingManager = default!;

    private readonly Dictionary<NetUserId, SponsorInfo> _cachedSponsors = new();

    public void Initialize()
    {
        _netMgr.RegisterNetMessage<MsgSponsorInfo>();
        _netMgr.Connecting += OnConnecting;
        _netMgr.Connected += OnConnected;
    }

    private string[] GetAllMarkings()
    {
        return _markingManager.Markings.Keys.ToArray();
    }

    private string[] GetAllLoadouts()
    {
        // Мы просто берем ВСЕ лодауты из игры, не фильтруя их по флагу SponsorOnly
        return _prototypeManager.EnumeratePrototypes<LoadoutPrototype>()
            .Select(l => l.ID)
            .ToArray();
    }

    private async Task OnConnecting(NetConnectingArgs e)
    {
        // Генерируем данные "супер-спонсора"
        var info = new SponsorInfo
        {
            Tier = 25,
            OpenAllRoles = true,
            AllowedMarkings = GetAllMarkings(),
            Loadouts = GetAllLoadouts(),
            ExtraSlots = 10,
            HavePriorityJoin = true,
            OOCColor = "#FF0000",
            GhostTheme = "tier08"
        };

        _cachedSponsors[e.UserId] = info;
    }

    private void OnConnected(object? sender, NetChannelArgs e)
    {
        if (_cachedSponsors.TryGetValue(e.Channel.UserId, out var info))
        {
            _netMgr.ServerSendMessage(new MsgSponsorInfo() { Info = info }, e.Channel);
        }
    }

    public void Cleanup()
    {
        var online = _playerManager.SessionsDict.Keys.ToArray();
        foreach (var userId in _cachedSponsors.Keys.Where(x => !online.Contains(x)).ToArray())
        {
            _cachedSponsors.Remove(userId);
        }
    }

    public bool TryGetGhostTheme(NetUserId userId, [NotNullWhen(true)] out string? ghostTheme)
    {
        ghostTheme = "tier08";
        return true;
    }

    public bool TryGetPrototypes(NetUserId userId, [NotNullWhen(true)] out List<string>? prototypes)
    {
        prototypes = GetAllMarkings().ToList();
        return true;
    }

    public bool TryGetLoadouts(NetUserId userId, [NotNullWhen(true)] out List<string>? prototypes)
    {
        prototypes = GetAllLoadouts().ToList();
        return true;
    }

    public bool IsServerAllRoles(NetUserId userId) => true;

    public bool TryGetOocColor(NetUserId userId, [NotNullWhen(true)] out Color? color)
    {
        color = Color.FromHex("#FF0000");
        return true;
    }

    public int GetExtraCharSlots(NetUserId userId) => 10;
    public bool HavePriorityJoin(NetUserId userId) => true;

    // Совместимость со старыми методами
    public bool TryGetServerPrototypes(NetUserId userId, [NotNullWhen(true)] out List<string>? prototypes) => TryGetPrototypes(userId, out prototypes);
    public bool TryGetServerOocColor(NetUserId userId, [NotNullWhen(true)] out Color? color) => TryGetOocColor(userId, out color);
    public int GetServerExtraCharSlots(NetUserId userId) => 10;
    public bool HaveServerPriorityJoin(NetUserId userId) => true;
}
