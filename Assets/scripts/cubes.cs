using UnityEngine;

public class GridGenerator : MonoBehaviour
{
    public GameObject tilePrefab;
    public int rows = 8;
    public int cols = 8;
    public float spacing = 1.1f;

    void Start()
    {
        for (int x = 0; x < cols; x++)
        {
            for (int z = 0; z < rows; z++)
            {
                Vector3 pos = new Vector3(x * spacing, 0, z * spacing);
                Instantiate(tilePrefab, pos, Quaternion.identity, transform);
            }
        }
    }
}