using UnityEngine;

public class BoilEffect : MonoBehaviour
{
    [SerializeField] private Fluid fluid;              // Reference to your water Fluid script
    [SerializeField] private ParticleSystem steam;     // Steam/boiling particles
    [SerializeField] private float boilingPoint = 100f; // °C
    [SerializeField] private float startBoiling = 90f;  // Temp where effect begins
    [SerializeField] private float maxEmission = 100f;  // Max particles per second

    private ParticleSystem.EmissionModule emission;

    void Start()
    {
        if (steam != null)
        {
            emission = steam.emission;
            emission.rateOverTime = 0f; // start disabled
        }
    }

    void Update()
    {
        if (fluid == null || steam == null) return;

        // Scale 0 → 1 between startBoiling and boilingPoint
        float t = Mathf.InverseLerp(startBoiling, boilingPoint, fluid.Temperature);

        // Adjust emission rate
        emission.rateOverTime = t * maxEmission;

        // Optional: clamp so water can't go past boiling point
        if (fluid.Temperature > boilingPoint)
        {
            fluid.Temperature = boilingPoint;
        }
    }
}
