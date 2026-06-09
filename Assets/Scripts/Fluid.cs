using UnityEngine;

public class Fluid : MonoBehaviour
{
    [Header("Fluid Properties")]
    public float HeatCapacity = 4184f;  // J/kgK (water)
    public float MassOfFluid = 1f;      // kg (≈ 1 liter of water)
    public float Temperature = 20f;     // °C
}
