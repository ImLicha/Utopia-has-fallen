using System.Collections.Generic;
using UnityEngine;
using System.Linq;

[ExecuteInEditMode]
public class LevelGenerator : MonoBehaviour
{
    [Header("Room Settings")]
    [SerializeField] private GameObject[] roomPrefabs;
    [SerializeField] private GameObject spawnPointPrefab;
    [SerializeField] private int maxRooms = 10;
    [SerializeField] private float minOverlapThreshold = 0.15f;
    [SerializeField] private bool debugMode = true;

    [Header("Generation Settings")]
    [SerializeField] private int maxAttempts = 100;
    [SerializeField] private float doorAlignmentTolerance = 0.01f; // Tolerancja dla dopasowania drzwi

    private readonly List<Room> placedRooms = new List<Room>();
    private readonly HashSet<Transform> usedDoors = new HashSet<Transform>();
    private readonly List<RoomBounds> roomBounds = new List<RoomBounds>();

    private struct RoomBounds
    {
        public Vector2 Position { get; }
        public Vector2 Size { get; }

        public RoomBounds(Vector2 position, Vector2 size)
        {
            Position = position;
            Size = size;
        }

        public bool Overlaps(RoomBounds other, float threshold)
        {
            // Calculate room corners
            Vector2 minA = Position - Size / 2;
            Vector2 maxA = Position + Size / 2;
            Vector2 minB = other.Position - other.Size / 2;
            Vector2 maxB = other.Position + other.Size / 2;

            // Check for overlap
            bool overlaps = !(maxA.x < minB.x || minA.x > maxB.x ||
                            maxA.y < minB.y || minA.y > maxB.y);

            if (!overlaps) return false;

            // Calculate overlap area
            float overlapWidth = Mathf.Min(maxA.x, maxB.x) - Mathf.Max(minA.x, minB.x);
            float overlapHeight = Mathf.Min(maxA.y, maxB.y) - Mathf.Max(minA.y, minB.y);
            float overlapArea = overlapWidth * overlapHeight;

            float minArea = Mathf.Min(Size.x * Size.y, other.Size.x * other.Size.y);
            return overlapArea >= minArea * threshold;
        }
    }

    private void Start()
    {
        if (Application.isPlaying)
        {
            GenerateLevel();
        }
    }

    public void GenerateLevel()
    {
        Debug.Log("Starting level generation...");
        ClearExistingRooms();

        if (!ValidateComponents()) return;

        Room firstRoom = InstantiateFirstRoom(Vector3.zero);
        if (firstRoom == null) return;

        placedRooms.Add(firstRoom);
        var firstRoomSize = GetRoomSize(firstRoom);
        roomBounds.Add(new RoomBounds(Vector2.zero, firstRoomSize));

        Debug.Log($"First room placed. Size: {firstRoomSize}");

        int attempts = 0;
        int roomsPlaced = 1;

        while (roomsPlaced < maxRooms && attempts < maxAttempts)
        {
            Debug.Log($"Attempting to place room {roomsPlaced + 1}...");
            Room nextRoom = PlaceNextRoom();

            if (nextRoom != null)
            {
                roomsPlaced++;
                Debug.Log($"Successfully placed room {roomsPlaced}");
                attempts = 0;
            }
            else
            {
                attempts++;
                Debug.Log($"Failed to place room. Attempt {attempts}/{maxAttempts}");
            }
        }

        LogGenerationResults(roomsPlaced, attempts);
    }

    private bool ValidateComponents()
    {
        if (roomPrefabs == null || roomPrefabs.Length == 0)
        {
            Debug.LogError("Room prefabs array is empty!");
            return false;
        }

        if (spawnPointPrefab == null)
        {
            Debug.LogError("Spawn point prefab is not assigned!");
            return false;
        }

        foreach (var prefab in roomPrefabs.Concat(new[] { spawnPointPrefab }))
        {
            if (prefab == null)
            {
                Debug.LogError("One of the prefabs is null!");
                return false;
            }

            var room = prefab.GetComponent<Room>();
            if (room == null)
            {
                Debug.LogError($"Prefab {prefab.name} is missing Room component!");
                return false;
            }

            if (room.doors == null || room.doors.Count == 0)
            {
                Debug.LogError($"Room {prefab.name} has no doors assigned!");
                return false;
            }
        }

        return true;
    }

    private void ClearExistingRooms()
    {
        foreach (var room in placedRooms)
        {
            if (room != null)
            {
                if (Application.isPlaying)
                    Destroy(room.gameObject);
                else
                    DestroyImmediate(room.gameObject);
            }
        }

        placedRooms.Clear();
        usedDoors.Clear();
        roomBounds.Clear();
    }

    private Room InstantiateFirstRoom(Vector3 position)
    {
        GameObject roomObject = Instantiate(spawnPointPrefab, position, Quaternion.identity, transform);
        Room room = roomObject.GetComponent<Room>();

        if (room == null)
        {
            Debug.LogError("Failed to get Room component from spawn point!");
            return null;
        }

        Debug.Log($"First room instantiated with {room.doors.Count} doors at {position}");
        return room;
    }

    private Room PlaceNextRoom()
    {
        // Randomly shuffle existing rooms and their doors
        List<Room> shuffledRooms = new List<Room>(placedRooms);
        for (int i = shuffledRooms.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (shuffledRooms[i], shuffledRooms[j]) = (shuffledRooms[j], shuffledRooms[i]);
        }

        foreach (Room existingRoom in shuffledRooms)
        {
            if (existingRoom == null || existingRoom.doors == null) continue;

            List<Transform> availableDoors = existingRoom.doors
                .Where(door => door != null && !usedDoors.Contains(door))
                .ToList();

            // Shuffle available doors
            for (int i = availableDoors.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (availableDoors[i], availableDoors[j]) = (availableDoors[j], availableDoors[i]);
            }

            foreach (Transform existingDoor in availableDoors)
            {
                var (newRoom, matchedDoor) = TryPlaceRoomAtDoor(existingDoor);
                if (newRoom != null && matchedDoor != null)
                {
                    Debug.Log($"Successfully placed new room connecting to door at {existingDoor.position}");
                    placedRooms.Add(newRoom);
                    usedDoors.Add(existingDoor);
                    usedDoors.Add(matchedDoor);
                    return newRoom;
                }
            }
        }

        return null;
    }

    private (Room, Transform) TryPlaceRoomAtDoor(Transform existingDoor)
    {
        GameObject randomPrefab = roomPrefabs[Random.Range(0, roomPrefabs.Length)];
        GameObject newRoomObject = Instantiate(randomPrefab, Vector3.zero, Quaternion.identity, transform);
        Room newRoom = newRoomObject.GetComponent<Room>();

        if (newRoom == null || newRoom.doors == null || newRoom.doors.Count == 0)
        {
            if (newRoomObject != null) DestroyImmediate(newRoomObject);
            return (null, null);
        }

        foreach (Transform newDoor in newRoom.doors)
        {
            if (newDoor == null) continue;

            // Align the new room's door with the existing door
            AlignRoomWithDoor(newRoom, newDoor, existingDoor);

            // Check if the new position is valid
            Vector2 position = new(newRoom.transform.position.x, newRoom.transform.position.z);
            Vector2 size = GetRoomSize(newRoom);
            var newBounds = new RoomBounds(position, size);

            if (!IsRoomOverlapping(newBounds))
            {
                roomBounds.Add(newBounds);
                Debug.Log($"Room placed successfully at {position} with size {size}");
                return (newRoom, newDoor);
            }
        }

        DestroyImmediate(newRoomObject);
        return (null, null);
    }

    private void AlignRoomWithDoor(Room room, Transform newDoor, Transform existingDoor)
    {
        // Oblicz docelow¹ rotacjê
        Vector3 existingDoorForward = existingDoor.forward;
        Vector3 newDoorForward = newDoor.forward;
        float angle = Vector3.SignedAngle(-newDoorForward, existingDoorForward, Vector3.up);

        // Obróæ pokój
        room.transform.RotateAround(newDoor.position, Vector3.up, angle);

        // Oblicz pozycjê bez dodatkowego odstêpu
        Vector3 offset = existingDoor.position - newDoor.position;

        // Dodaj minimaln¹ korektê dla unikniêcia z-fighting
        offset += existingDoorForward * doorAlignmentTolerance;

        // Zastosuj offset
        room.transform.position += offset;

        // Dodatkowa precyzyjna korekta pozycji
        FineAdjustPosition(room, newDoor, existingDoor);
    }

    private void FineAdjustPosition(Room room, Transform newDoor, Transform existingDoor)
    {
        // Pobierz aktualne pozycje drzwi
        Vector3 currentNewDoorPos = newDoor.position;
        Vector3 targetDoorPos = existingDoor.position;

        // Oblicz dok³adn¹ ró¿nicê
        Vector3 positionError = targetDoorPos - currentNewDoorPos;

        // Jeœli ró¿nica jest wiêksza ni¿ tolerancja, zastosuj korektê
        if (positionError.magnitude > doorAlignmentTolerance)
        {
            room.transform.position += positionError;
        }

        // Upewnij siê, ¿e drzwi s¹ dok³adnie naprzeciwko siebie
        Vector3 doorDirection = (existingDoor.position - newDoor.position).normalized;
        float doorDistance = Vector3.Distance(existingDoor.position, newDoor.position);

        if (doorDistance > doorAlignmentTolerance)
        {
            Vector3 correction = doorDirection * (doorDistance - doorAlignmentTolerance);
            room.transform.position += correction;
        }
    }

    private Vector2 GetRoomSize(Room room)
    {
        var collider = room.GetComponent<Collider>();
        if (collider == null)
        {
            Debug.LogWarning($"Room {room.name} has no collider, using default size");
            return new Vector2(5, 5);
        }

        var bounds = collider.bounds;
        return new Vector2(bounds.size.x, bounds.size.z);
    }

    private bool IsRoomOverlapping(RoomBounds newRoom)
    {
        foreach (var existingRoom in roomBounds)
        {
            if (newRoom.Overlaps(existingRoom, minOverlapThreshold))
            {
                Debug.Log($"Room overlap detected with existing room at {existingRoom.Position}");
                return true;
            }
        }
        return false;
    }

    private void LogGenerationResults(int roomsPlaced, int attempts)
    {
        string result = $"\nLevel Generation Results:" +
                       $"\n- Rooms placed: {roomsPlaced}/{maxRooms}" +
                       $"\n- Final attempts: {attempts}" +
                       $"\n- Used doors: {usedDoors.Count}" +
                       $"\n- Total bounds: {roomBounds.Count}";

        Debug.Log(result);
    }

}