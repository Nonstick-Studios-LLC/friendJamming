using NaughtyAttributes;
using NUnit.Framework.Interfaces;
using UnityEngine;

public class OxygenBattery : Pickup, IInteractable
{
    [SerializeField] private float defaultValue = 100;
    [SerializeField] public float maxOxygenStorage = 100;
    [SerializeField, ReadOnly] private float currentOxygenStorage;
    public float CurrentOxygenStorage { 
        get { return currentOxygenStorage; } 
        set { SetOxygenStorage(value); } 
    }
    public float CurrentOxygenPercent01 => CurrentOxygenStorage / maxOxygenStorage;

    [SerializeField] private ItemScriptable batteryData;
    [SerializeField] FillMeterTextureDisplay displayTexture;
    
    void Awake()
    {
        currentOxygenStorage = defaultValue;
    }
    protected override void Start()
    {
        base.Start();
        displayTexture.UpdateDisplay(currentOxygenStorage);
    }
    public override void PickupItem(PlayerController pc)
    {
        heldBy = pc;
        TogglePhysics(false);
        transform.parent = pc.PickupPoint;
        transform.localPosition = Vector3.zero;
        PublicEvents.AddToInventory(batteryData);
        PublicEvents.HoldingBattery(true);
        PublicEvents.InteractOverride(this);
    }

    public void PlaceBattery(BatterySlot bs)
    {
        PublicEvents.RemoveFromInventory?.Invoke();
        PublicEvents.HoldingBattery(false);
        bs.Placed(this);
    }

    public override void DropItem()
    {
        heldBy = null;
        transform.parent = null;
        TogglePhysics(true);
        PublicEvents.RemoveFromInventory?.Invoke();
        PublicEvents.HoldingBattery(false);
    }

    public void SetOxygenStorage(float value)
    {
        currentOxygenStorage = Mathf.Clamp(value, 0, maxOxygenStorage);
        displayTexture.UpdateDisplay(CurrentOxygenPercent01);
    }
}
