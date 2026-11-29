using Content.Shared.Movement.Events;
using Robust.Shared.Network;

namespace Content.Client.PhysicsSystem.Controllers;

public sealed partial class MoverController
{
    [Dependency] private IClientNetManager _net = default!;

    private void OnDefaultWalkChanged(bool value)
    {
        _defaultWalk = value;
        if (_net.IsConnected)
            RaiseNetworkEvent(new UpdateInputCVarsMessage());
    }
}
