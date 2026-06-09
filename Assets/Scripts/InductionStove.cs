using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InductionStove : MonoBehaviour
{
    [SerializeField] private SaucePan saucePan;
    [SerializeField] private InductionUI ui;
    [SerializeField] private int power;
    [SerializeField] private int simulationMultiplyer = 1;

    [SerializeField] public TMP_Text SelectionPower;

    [SerializeField] private Slider slider;

    void Update()
    {
        saucePan.Heat(power, Time.deltaTime * simulationMultiplyer);
    }

    public void SliderValueChanged(float value)
    {
        power = Mathf.RoundToInt(value);
        // server sendable value
        ui.currentPower = value;
        // local slider value
        SelectionPower.text = value.ToString();
    }
}
