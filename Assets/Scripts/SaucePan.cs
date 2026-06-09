using UnityEngine;

public class SaucePan : MonoBehaviour
{
    [SerializeField] private InductionUI ui;

    [Header("Pan Properties (meters, kg/m3, J/kgK)")]
    [SerializeField] private float diameter = 0.23f;            // m
    [SerializeField] private float thicknessOfTheBase = 0.005f;  // m
    [SerializeField] private float density = 7850f;              // steel
    [SerializeField] private float specificHeat = 500f;          // steel

    [Header("Stove & Heat Transfer")]
    [SerializeField] private float maxStovePower = 2800f;        // W at level 14
    [SerializeField] private float heatCoefficient = 5000f;      // W/m2K pan<->water
    [SerializeField] private float ambientTemperature = 20f;     // °C
    [SerializeField] private float airHeatCoefficient = 10f;     // W/m2K to air

    [Header("Fluid Reference")]
    [SerializeField] public Fluid fluid;

    private float area;      // m2
    private float mass;      // kg (pan base)
    private float panTemp = 20f;

    void Start()
    {
        area = Mathf.PI * Mathf.Pow(diameter * 0.5f, 2f);
        float volume = area * thicknessOfTheBase;  // m3
        mass = volume * density;                   // kg
    }

    public void Heat(int powerLevel, float deltaTime)
    {
        if (fluid == null) return;

        // --- Normal model with energy balance and cooling ---
        float actualPower = (powerLevel / 14f) * maxStovePower;  // W

        // 1) Stove heats pan
        panTemp += actualPower * deltaTime / (mass * specificHeat);

        // 2) Pan loses heat to air
        float panCoolingFlux = airHeatCoefficient * area * (panTemp - ambientTemperature); // W
        panTemp -= panCoolingFlux * deltaTime / (mass * specificHeat);

        // 3) Pan <-> water exchange (can heat either way)
        float panWaterFlux = heatCoefficient * area * (panTemp - fluid.Temperature); // W
        float dQ = panWaterFlux * deltaTime; // J
        panTemp -= dQ / (mass * specificHeat);
        fluid.Temperature += dQ / (fluid.MassOfFluid * fluid.HeatCapacity);

        // 4) Water loses heat to air
        float waterCoolingFlux = airHeatCoefficient * area * (fluid.Temperature - ambientTemperature); // W
        fluid.Temperature -= waterCoolingFlux * deltaTime / (fluid.MassOfFluid * fluid.HeatCapacity);

        // Optional clamps
        if (panTemp < ambientTemperature) panTemp = ambientTemperature;
        if (fluid.Temperature < ambientTemperature) fluid.Temperature = ambientTemperature;
        if (panTemp > 120f) panTemp = 120f;


        if (ui != null && ui.Temp != null)
            //ui.Temp.text = fluid.Temperature.ToString("F1") + " °C";
            ui.currentTemp = fluid.Temperature;
    }
}
