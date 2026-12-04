using UnityEngine;

// Sits on the corridor's PlayerSpawn. When the player comes back from a store (or presses
// Continue), it places them just outside that store's door instead of at the default spawn.
public class HubEntry : MonoBehaviour
{
    [SerializeField] private Transform player;
    [Tooltip("Where the player stands relative to a door's trigger when arriving at it.")]
    [SerializeField] private Vector2 doorOffset = new Vector2(0f, -1.4f);

    private void Awake()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
        if (player == null) return;

        int doorLevel = LevelManager.Instance != null ? LevelManager.Instance.ReturnDoorLevel : 0;
        HubDoor target = null;
        if (doorLevel > 0)
        {
            foreach (HubDoor door in FindObjectsByType<HubDoor>(FindObjectsSortMode.None))
                if (door.LevelIndex == doorLevel) target = door;
        }

        // Done in Awake, before the follow camera's first update, so the camera starts on the player.
        Vector3 pos = target != null ? target.transform.position + (Vector3)doorOffset : transform.position;
        player.position = new Vector3(pos.x, pos.y, player.position.z);
    }
}
