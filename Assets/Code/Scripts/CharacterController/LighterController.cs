using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class LighterController : MonoBehaviour
{
    [SerializeField, Range(0, 100)] private float lightChance;
    [SerializeField] private float lightChanceIncrease;
    // [SerializeField] private HandLighter lighterPrefab;
    [SerializeField] private Light lighterLight;
    [SerializeField] private float didLightHideTime;
    [SerializeField] private float didntLightHideTime;
    [Header("Animation")]
    [SerializeField] private float lightIntensityMin;
    [SerializeField] private float lightIntensityMax;
    [SerializeField] private float animationTime;
    [Header("DEBUG")]
    [SerializeField] private bool enableBeDefault;

    private HandController _handController;
    private InteractionController _interactionController;
    // private HandLighter _lighter;
    private Coroutine _lightRoutine;
    private int _attempts;

    public bool LighterOn { get; private set; }

    public bool Active { get; private set; } = false;

    private void Awake()
    {
        _handController = GetComponent<HandController>();
        _interactionController = GetComponent<InteractionController>();
    }

    private void Start()
    {
        if (enableBeDefault)
            Enable();
    }

    private void Update()
    {
        if (lighterLight == null)
            return;

        lighterLight.intensity = Mathf.Lerp(
            lightIntensityMin, lightIntensityMax, (Mathf.Sin(Time.time * animationTime) * Mathf.Sin(-Time.time * animationTime) + 1) / 2);
    }

    public void Enable()
    {
        if (Active)
            return;

        Active = true;
        // TODO: Re-enable when HandLighter is added
        // _lighter = Instantiate(lighterPrefab, transform);
        // _handController.OccupyLeftHand(_lighter.gameObject, false);
    }

    public void TryLight()
    {
        if (LighterOn)
        {
            HideLighter(0);
            return;
        }

        if (_handController != null)
            _handController.ToggleLeftHand(true);

        // _lighter.TryLight(_attempts);

        if (Random.Range(0, 100) < lightChance + _attempts * lightChanceIncrease)
            Light();
        else
        {
            HideLighter(didntLightHideTime);
            _attempts++;
        }
    }

    private void HideLighter(float delayTime)
    {
        if (_lightRoutine != null)
            StopCoroutine(_lightRoutine);

        _lightRoutine = StartCoroutine(HideLighterRoutine(delayTime));
    }

    private IEnumerator HideLighterRoutine(float time)
    {
        yield return new WaitForSeconds(time);

        Extinguish();

        yield return new WaitForSeconds(1);

        if (_handController != null)
            _handController.ToggleLeftHand(false);
    }

    private void Light()
    {
        if (_interactionController != null)
            _interactionController.AddInteractionTag(InteractionTag.Candles);

        LighterOn = true;
        _attempts = 0;

        // _lighter.Light();
        if (lighterLight != null)
            lighterLight.enabled = true;

        HideLighter(didLightHideTime);
    }

    private void Extinguish()
    {
        if (_interactionController != null)
            _interactionController.RemoveInteractionTag(InteractionTag.Candles);

        LighterOn = false;

        if (lighterLight != null)
            lighterLight.enabled = false;
        _lightRoutine = null;
        // _lighter.Extinguish();
    }
}
