using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ItemSpawn : MonoBehaviour
{
    public GameObject[] items;                // Các prefab của item
    public Tilemap tileMap;                   // Tilemap đã vẽ sẵn (nếu dùng)
    public List<Vector3> spawnableTiles;      // Danh sách các vị trí spawn trên tile map
    public GameObject groundArea;         

    public enum MapType { Ground, Tile }
    public MapType currentMapType;

    void Start()
    {
        if (currentMapType == MapType.Tile)
        {
            PopulateSpawnableTiles();         // Lấy vị trí spawn từ tile map
        }

        InvokeRepeating("SpawnItem", 5f, 5.0f); // Gọi hàm spawn mỗi 5 giây
    }

    // Hàm lấy vị trí spawn cho tile map
    void PopulateSpawnableTiles()
    {
        spawnableTiles = new List<Vector3>();

        // Duyệt qua các vị trí trong tilemap
        foreach (Vector3Int pos in tileMap.cellBounds.allPositionsWithin)
        {
            Vector3 worldPos = tileMap.CellToWorld(pos) + tileMap.tileAnchor;

            // Kiểm tra xem vị trí này có tile hay không
            if (!tileMap.HasTile(pos)) // Chỉ thêm các vị trí không có tile
            {
                spawnableTiles.Add(worldPos); // Thêm vị trí vào danh sách spawnableTiles
            }
        }
    }

    // Hàm spawn item cho map ground
    void SpawnItemOnGroundMap()
    {
        if (groundArea == null)
        {
            Debug.LogWarning("Ground area is not set for Ground Map.");
            return;
        }

        // Lấy vị trí và kích thước của groundArea
        Bounds groundBounds = groundArea.GetComponent<Renderer>().bounds;
        float spawnX = Random.Range(groundBounds.min.x, groundBounds.max.x);
        float spawnY = Random.Range(groundBounds.min.y+1, groundBounds.max.y+3);
        Vector3 spawnPosition = new Vector3(spawnX, spawnY, 0);

        // Chọn ngẫu nhiên item và spawn tại vị trí đó
        int itemIndex = Random.Range(0, items.Length);
        Instantiate(items[itemIndex], spawnPosition, Quaternion.identity);
    }

    // Hàm spawn item cho tile map
    void SpawnItemOnTileMap()
    {
        if (spawnableTiles.Count == 0)
        {
            Debug.LogWarning("No spawnable tiles available for Tile Map.");
            return;
        }

        // Chọn một vị trí ngẫu nhiên từ spawnableTiles
        Vector3 spawnPosition = spawnableTiles[Random.Range(0, spawnableTiles.Count)];

        // Chọn ngẫu nhiên item và spawn tại vị trí đó
        int itemIndex = Random.Range(0, items.Length);
        Instantiate(items[itemIndex], spawnPosition, Quaternion.identity);
    }

    void SpawnItem()
    {
        if (currentMapType == MapType.Tile)
        {
            SpawnItemOnTileMap();
        }
        else if (currentMapType == MapType.Ground)
        {
            SpawnItemOnGroundMap();
        }
    }
}
