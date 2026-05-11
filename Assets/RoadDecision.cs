using UnityEngine;
using TMPro;

public class RoadDecision : MonoBehaviour
{
    public TextMeshProUGUI resultText;

    public void CorrectChoice()
    {
        resultText.text = "Good job! You crossed safely.";
        resultText.color = Color.green;
    }

    public void WrongChoice()
    {
        resultText.text = "Wrong choice! Always look before crossing.";
        resultText.color = Color.red;
    }
}
