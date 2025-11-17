using UnityEngine;

public class DiscoTile : MonoBehaviour
{
    private Renderer rend;

    // Expanded color palette
    private Color[] colors = {
        Color.red, Color.blue, Color.green, Color.magenta, Color.yellow, Color.cyan,
        new Color(1f, 0.5f, 0f),   // orange
        new Color(0.5f, 0f, 1f),   // violet
        new Color(0f, 1f, 0.5f),   // teal
        new Color(1f, 0.2f, 0.6f), // hot pink
        new Color(0.2f, 1f, 0.8f), // aqua
        new Color(1f, 1f, 1f)      // white flash
    };

    void Start()
    {
        rend = GetComponent<Renderer>();

        // Randomize starting color
        ChangeColor();

        // Randomize timing per tile
        float startDelay = Random.Range(0f, 1f);
        float interval = Random.Range(0.2f, 1.5f); // crazy timings: fast strobe to slow flash
        InvokeRepeating("ChangeColor", startDelay, interval);
    }

    void ChangeColor()
    {
        // Pick a random color each time
        int index = Random.Range(0, colors.Length);
        rend.material.SetColor("_EmissionColor", colors[index]);
    }
}
