using TMPro;
using UnityEngine;
using System.Collections;
using System.Linq;

public class ShipOxygenStorage : MonoBehaviour
{
    //call me paparazzi or whatever caleb said
    [HideInInspector] public int DrainModifier = 0;

    //private float totalOxygen => Mathf.Clamp(((batteries[0]!=null? batteries[0].CurrentOxygenPercentage : 0) + 
    //                                            (batteries[1] != null ? batteries[1].CurrentOxygenPercentage : 0)) / 2f, 0f, 100f);
    private float totalOxygenStorage => batteries.Where(b => b != null).Select(b => b.CurrentOxygenStorage).Sum();
    private float totalOxygenCapacity => batteries.Where(b => b != null).Select(b => b.maxOxygenStorage).Sum();

    [SerializeField] private float drainRate = 1;
    [SerializeField] private int drainAmount = 1;
    [Tooltip("Time in seconds before game over once all oxygen batteries are empty")]
    [SerializeField] private float gameOverBufferTime = 5;

    private Coroutine batteryDrain;

    public OxygenBattery[] batteries = new OxygenBattery[2];

    [SerializeField] private TextMeshPro oxygenDisplay;

    private void Start()
    {
        batteryDrain = StartCoroutine(BatteryDrain());
    }

    private void UpdateDisplay()
    {
        int percent = Mathf.RoundToInt(totalOxygenStorage / totalOxygenCapacity * 100);
        oxygenDisplay.text = percent + "%";
    }

    private void RestartDrain()
    {
        batteryDrain = StartCoroutine(BatteryDrain());
    }

    /// <summary>
    /// Drains batteries by given amount at the given rate.
    /// </summary>
    /// <returns></returns>
    private IEnumerator BatteryDrain()
    {
        int lastBatteryDrained = -1;
        for(; ; )
        {
            bool drainedAny = false;
            for (int i = 0; i < batteries.Length; i++)
            {
                if (batteries[i] == null || batteries[i].CurrentOxygenStorage <= 0) continue;

                if(lastBatteryDrained != i)
                {
                    Debug.Log($"<color=yellow>Ship is now draining battery from slot {i+1}/{batteries.Count()}</color>");
                }

                // modifying CurrentOxygenStorage updates the display on the actual battery
                batteries[i].CurrentOxygenStorage -= drainAmount + DrainModifier;
                drainedAny = true;
                lastBatteryDrained = i;
                break;
            }
            if (!drainedAny)
            {
                Debug.Log("<color=yellow>ship has run out of available batteries to drain from.</color>");
                StartCoroutine(EmptyBatteryBuffer());
                StopCoroutine(batteryDrain);
            }

            UpdateDisplay();

            yield return new WaitForSeconds(drainRate);
        }
    }

    /// <summary>
    /// Buffer to allow player's time to clutch before hitting game over.
    /// </summary>
    /// <returns></returns>
    private IEnumerator EmptyBatteryBuffer()
    {
        for(; ; )
        {
            //Activate warning UI

            yield return new WaitForSeconds(gameOverBufferTime);

            if (totalOxygenStorage <= 0)
            {
                //Activate game over
                Debug.Log("Game Over");
                PublicEvents.CallEndState?.Invoke(EndStateManager.EndType.Ship_Oxygen_Depletion);
            }
            else
            {
                RestartDrain();
            }
        }
    }


}
