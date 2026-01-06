using System.Diagnostics.CodeAnalysis;
using Content.Corvax.Interfaces.Shared;
using Content.Shared.Preferences.Loadouts;
using Robust.Shared.Network;

namespace Content.Server.Backmen.Sponsors;

public sealed class LoadoutsManager : ISharedLoadoutsManager
{
    [Dependency] private readonly ISharedSponsorsManager _sponsorsManager = default!;

    public void Initialize() { }

    public bool TryGetServerPrototypes(NetUserId userId, [NotNullWhen(true)] out List<string>? prototypes)
    {
        // Теперь это автоматически вернет все спонсорские вещи
        return _sponsorsManager.TryGetLoadouts(userId, out prototypes);
    }
}
