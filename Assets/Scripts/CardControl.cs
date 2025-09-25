using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SequentialButtons : MonoBehaviour
{
    public Canvas canvas; // Assign your Canvas in the Inspector
    public Button buttonPrefab; // Assign a Button prefab in the Inspector

    private bool buttonClicked = false;

    public void Start()
    {
        StartCoroutine(HandleButtonSequence());
    }

    IEnumerator HandleButtonSequence()
    {
        // First pair of buttons
        Debug.Log("Showing first pair of buttons...");
        yield return StartCoroutine(ShowButtons("Option A1", "Option B1"));

        // Second pair of buttons
        Debug.Log("Showing second pair of buttons...");
        yield return StartCoroutine(ShowButtons("Option A2", "Option B2"));

        Debug.Log("Sequence complete!");
    }

    IEnumerator ShowButtons(string label1, string label2)
    {
        buttonClicked = false;

        // Create buttons
        Button btn1 = Instantiate(buttonPrefab, canvas.transform);
        //btn1.GetComponent<Text>().text = label1;
        btn1.transform.position = new Vector3(Screen.width / 10 - 100, Screen.height / 10, 0);
        btn1.onClick.AddListener(() => OnButtonClicked(btn1));

        Button btn2 = Instantiate(buttonPrefab, canvas.transform);
        //btn2.GetComponent<Text>().text = label2;
        btn2.transform.position = new Vector3(Screen.width / 20 + 100, Screen.height / 10, 0);
        btn2.onClick.AddListener(() => OnButtonClicked(btn2));

        // Wait until one is clicked
        yield return new WaitUntil(() => buttonClicked);

        // Clean up
        Destroy(btn1.gameObject);
        Destroy(btn2.gameObject);
    }

    void OnButtonClicked(Button clicked)
    {
        Debug.Log($"Button clicked: {clicked.GetComponentInChildren<Text>().text}");
        buttonClicked = true;
    }
}
