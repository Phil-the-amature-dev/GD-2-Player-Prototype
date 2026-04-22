using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerInputManager : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform[] spawnPoints;

    private bool wasdJoined = false;
    private bool arrowsJoined = false;
    

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current == null) return;

        if (!wasdJoined && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            var player = PlayerInput.Instantiate(playerPrefab, controlScheme: "WASD", pairWithDevice: Keyboard.current);
            player.neverAutoSwitchControlSchemes = true;
            if (spawnPoints.Length > 1)
            {
                player.transform.position = spawnPoints[1].transform.position;
            }
            wasdJoined = true;
            GameManager.instance.SetPlayer(player.gameObject, 1);
        }

        if (!arrowsJoined && Keyboard.current.periodKey.wasPressedThisFrame)
        {
            var player = PlayerInput.Instantiate(playerPrefab, controlScheme: "Arrows", pairWithDevice: Keyboard.current);
            player.neverAutoSwitchControlSchemes = true;
            if (spawnPoints.Length > 2)
            {
                player.transform.position = spawnPoints[2].transform.position;
            }
            arrowsJoined = true;
            GameManager.instance.SetPlayer(player.gameObject, 2);
        }


    }
}
