using UnityEngine;

public static class IsometricHelper
{
    public static readonly Vector2Int NORTH = new Vector2Int(0, 1);
    public static readonly Vector2Int SOUTH = new Vector2Int(0, -1);
    public static readonly Vector2Int EAST = new Vector2Int(1, 0);
    public static readonly Vector2Int WEST = new Vector2Int(-1, 0);

    public static readonly Vector2Int NORTH_EAST = new Vector2Int(1, 1);
    public static readonly Vector2Int NORTH_WEST = new Vector2Int(-1, 1);
    public static readonly Vector2Int SOUTH_EAST = new Vector2Int(1, -1);
    public static readonly Vector2Int SOUTH_WEST = new Vector2Int(-1, -1);

    public const float TILE_WIDTH = 1f;
    public const float TILE_HEIGHT = 0.5f;

    public static readonly Vector3 ISO_RIGHT = new Vector3(TILE_WIDTH, 0f, 0f);
    public static readonly Vector3 ISO_UP = new Vector3(0f, TILE_HEIGHT, 0f);

    public static Vector3 GridToWorld(Vector2Int gridPos)
    {
        float x = (gridPos.x - gridPos.y) * (TILE_WIDTH / 2f);
        float y = (gridPos.x + gridPos.y) * (TILE_HEIGHT / 2f);
        return new Vector3(x, y, 0f);
    }

    public static Vector2Int WorldToGrid(Vector3 worldPos)
    {
        float x = (worldPos.x / (TILE_WIDTH / 2f) + worldPos.y / (TILE_HEIGHT / 2f)) / 2f;
        float y = (worldPos.y / (TILE_HEIGHT / 2f) - worldPos.x / (TILE_WIDTH / 2f)) / 2f;
        return new Vector2Int(Mathf.RoundToInt(x), Mathf.RoundToInt(y));
    }

    public static Vector3 WorldToIso(Vector3 worldPos)
    {
        float x = (worldPos.x - worldPos.y) * (TILE_WIDTH / 2f);
        float y = (worldPos.x + worldPos.y) * (TILE_HEIGHT / 2f);
        return new Vector3(x, y, worldPos.z);
    }

    public static Vector3 IsoToWorld(Vector3 isoPos)
    {
        float x = (isoPos.x / (TILE_WIDTH / 2f) + isoPos.y / (TILE_HEIGHT / 2f)) / 2f;
        float y = (isoPos.y / (TILE_HEIGHT / 2f) - isoPos.x / (TILE_WIDTH / 2f)) / 2f;
        return new Vector3(x, y, isoPos.z);
    }

    public static Vector3 ScreenToWorld(Vector2 screenPos, Camera cam, float planeZ = 0f)
    {
        Ray ray = cam.ScreenPointToRay(screenPos);
        float t = (planeZ - ray.origin.z) / ray.direction.z;
        return ray.origin + ray.direction * t;
    }

    public static Vector2Int ScreenToGrid(Vector2 screenPos, Camera cam, float planeZ = 0f)
    {
        Vector3 world = ScreenToWorld(screenPos, cam, planeZ);
        return WorldToGrid(world);
    }

    public static Vector2 GetIsoMoveVector(Vector2 rawInput)
    {
        if (rawInput == Vector2.zero)
            return Vector2.zero;

        float x = (rawInput.x - rawInput.y) * 0.707f;
        float y = (rawInput.x + rawInput.y) * 0.5f;
        return new Vector2(x, y).normalized;
    }

    public static float GetIsoAngle(Vector2 direction)
    {
        return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    }

    public static Vector2Int DirectionToGrid(Vector2 direction)
    {
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            return direction.x > 0 ? EAST : WEST;
        return direction.y > 0 ? NORTH : SOUTH;
    }
}