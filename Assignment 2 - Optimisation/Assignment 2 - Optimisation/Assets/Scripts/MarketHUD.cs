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
    public bool logToConsole = true;      // also write the info to the Console

    void Update()
    {
        // Count every Rigidbody (the spawned items) in the scene
        Rigidbody[] bodies = FindObjectsByType<Rigidbody>(FindObjectsSortMode.None);

        // Make a list of the ones that are on (or near) the ground
        List<Rigidbody> landed = bodies.Where(b => b.transform.position.y < 1f).ToList();

        // Build the text
        string info = "Market items: " + bodies.Length +
                      "\nOn the ground: " + landed.Count +
                      "\nTime: " + Time.time.ToString("F1") + " s";

        if (infoText != null) infoText.text = info;
        if (logToConsole) Debug.Log(info);
    }
}
