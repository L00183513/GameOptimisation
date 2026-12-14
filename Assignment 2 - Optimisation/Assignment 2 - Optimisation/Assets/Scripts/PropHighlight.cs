using UnityEngine;

// Makes a prop glow warmer when the camera is close to it, like a shopkeeper's
// stall lighting up as you walk past. MarketSetup adds this to props automatically.
public class PropHighlight : MonoBehaviour
{
    public float highlightRange = 15f;                  // how close the camera has to be
    public Color nearColour = new Color(1f, 0.85f, 0.6f);
    public Color farColour = Color.white;

    public string status;                               // a description, shown in the Inspector

    void Update()
    {
        // Find the camera
        GameObject cam = GameObject.FindWithTag("MainCamera");
        if (cam == null) return;

        // Get this prop's renderer
        Renderer rend = GetComponent<Renderer>();
        if (rend == null) return;

        // How far away is the camera?
        float distance = Vector3.Distance(transform.position, cam.transform.position);

        // Change the colour depending on distance
        rend.material.color = distance < highlightRange ? nearColour : farColour;

        // Update the description
        status = "Prop " + name + " is " + distance.ToString("F1") + " m from the camera";
    }
}
