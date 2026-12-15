using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;

// Shows information about the market on screen: how many items are in the
// scene, how many have fallen to the ground, and the time.
// Put this on a Canvas object and drag a TextMeshPro text into "Info Text".
public class MarketHUD : MonoBehaviour
{
    public TMP_Text infoText;
    public bool logToConsole = false;      // also write the info to the Console

    private float updateTimer = 0f;
    private float updateInterval = 0.25f;

    void Update()
    {
        updateTimer += Time.deltaTime;

        // Only update the information four times per second
        if (updateTimer <  updateInterval)
            return;

        updateTimer = 0f;

        // Count every Rigidbody (the spawned items) in the scene
        Rigidbody[] bodies = FindObjectsByType<Rigidbody>(FindObjectsSortMode.None);

        int landedCount = 0;

        foreach (Rigidbody body in bodies)
        {
            if (body.transform.position.y < 1f)
            {
                landedCount++;
            }
        }

        // Build the text
        string info = "Market items: " + bodies.Length +
                      "\nOn the ground: " + landedCount +
                      "\nTime: " + Time.time.ToString("F1") + " s";

        if (infoText != null) infoText.text = info;
        if (logToConsole) Debug.Log(info);
    }
}
