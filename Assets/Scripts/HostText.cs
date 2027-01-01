using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HostText : MonoBehaviour
{
    [System.Serializable]
    public class Line
    {
        [TextArea] public string text;
        public string[] answers;   // leave empty for normal lines
        public int correctAnswer;  // 0 = first button, 1 = second...
    }

    public TMP_Text textBox;
    public Button[] buttons;
    public float delay = 3f;
    public Line[] lines;

    int chosen;
    int score;
    int totalQuestions;

    void Start()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            int index = i;
            buttons[i].onClick.AddListener(() => chosen = index);
        }
        StartCoroutine(ShowLines());
    }

    IEnumerator ShowLines()
    {
        HideButtons();

        foreach (Line line in lines)
        {
            textBox.text = line.text;

            if (line.answers.Length == 0)
            {
                yield return new WaitForSeconds(delay);
                continue;
            }

            chosen = -1;
            for (int i = 0; i < buttons.Length && i < line.answers.Length; i++)
            {
                buttons[i].GetComponentInChildren<TMP_Text>().text = line.answers[i];
                buttons[i].gameObject.SetActive(true);
            }

            yield return new WaitUntil(() => chosen >= 0);
            HideButtons();

            totalQuestions++;

            if (chosen == line.correctAnswer)
            {
                score++;
                textBox.text = "Correct!";
            }
            else
            {
                textBox.text = "Not quite!";
            }

            yield return new WaitForSeconds(delay);
        }

        textBox.text = "You got " + score + " out of " + totalQuestions + " right!";

    }

    void HideButtons()
    {
        foreach (Button button in buttons)
            button.gameObject.SetActive(false);
    }
}
