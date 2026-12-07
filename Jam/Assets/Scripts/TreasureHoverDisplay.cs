using UnityEngine;
using TMPro;

public class TreasureHoverDisplay : MonoBehaviour
{
    [SerializeField] TMP_Text treasureNameDisplay;
    [SerializeField] TMP_Text treasureValueDisplay;

    private void OnEnable()
    {
        PublicEvents.TreasureHoverCalled += DisplayTreasureInfo;
        PublicEvents.TreasureHoverCanceled += HideTreasureInfo;
    }

    private void OnDisable()
    {
        PublicEvents.TreasureHoverCalled -= DisplayTreasureInfo;
        PublicEvents.TreasureHoverCanceled -= HideTreasureInfo;
    }

    /// <summary>
    /// displays a treasure's name and price when it's hovered over
    /// </summary>
    void DisplayTreasureInfo(string hoverName, string hoverValue)
    {
        if(treasureNameDisplay == null || treasureValueDisplay == null)
        {
            return;
        }

        treasureNameDisplay.text = hoverName;
        treasureValueDisplay.text = $"VALUE: ${hoverValue}";

        treasureNameDisplay.gameObject.SetActive(true);
        treasureValueDisplay.gameObject.SetActive(true);
    }

    /// <summary>
    /// hides treasure info ui when the player is not hovering over a treasure
    /// </summary>
    void HideTreasureInfo()
    {
        if (treasureNameDisplay == null || treasureValueDisplay == null)
        {
            return;
        }

        treasureNameDisplay.gameObject.SetActive(false);
        treasureValueDisplay.gameObject.SetActive(false);
    }
}
