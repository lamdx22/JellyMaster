using TMPro;
using UnityEngine;

public class Test : MonoBehaviour
{
    private void Awake()
    {
        var textmeshPro = GetComponent<TextMeshProUGUI>();
        textmeshPro.outlineWidth = 0.2f;
        textmeshPro.outlineColor = new Color32(255, 128, 0, 255);
    }

    [ContextMenu("Test")]
    public void TestSpring()
    {

    }
}
