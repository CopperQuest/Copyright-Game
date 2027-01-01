using System.Collections;
using TMPro;
using UnityEngine;

public class HostText : MonoBehaviour
{
    public TMP_Text textBox;
    public float delay = 3f;

    [TextArea]
    public string[] lines;

    void Start()
    {
        StartCoroutine(ShowLines());
    }

    IEnumerator ShowLines()
    {
        foreach (string line in lines)
        {
            textBox.text = line;
            yield return new WaitForSeconds(delay);
        }
    }
}
