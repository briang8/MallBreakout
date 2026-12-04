using System;

// Short player-facing messages ("Health Pack +25 HP"). Gameplay objects post here and the HUD
// listens, so pickups and doors never need a reference to any UI.
public static class HudMessages
{
    public static event Action<string> OnMessage;

    public static void Post(string message) => OnMessage?.Invoke(message);
}
