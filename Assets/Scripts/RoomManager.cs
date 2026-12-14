using UnityEngine;

public class RoomManager : MonoBehaviour
{
    public static RoomManager Instance;

    public GameObject[] rooms;   // e.g. Bedroom, Hallway, BoilerRoom
    public int startRoom = 0;    // which room shows when the game starts

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (rooms.Length > 0) GoToRoom(rooms[startRoom]);
    }

    public void GoToRoom(GameObject target)
    {
        foreach (GameObject room in rooms)
            room.SetActive(room == target);
    }
}
