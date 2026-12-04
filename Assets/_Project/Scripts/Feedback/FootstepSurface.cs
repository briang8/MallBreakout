using UnityEngine;

// Put on a scene's floor to tell the player's footsteps what they're walking on.
public class FootstepSurface : MonoBehaviour
{
    public enum Surface { Tile, Wood, Concrete }

    public static Surface Current { get; private set; } = Surface.Tile;

    [SerializeField] private Surface surface = Surface.Tile;

    private void OnEnable() => Current = surface;
}
