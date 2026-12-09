using UnityEngine;

public class GeneralGenetic
{
    private WakeUp wake;

    public SpesParasiticPlantGens spesParasiticPlantGens {get; private set; }

    private float mutationGen = 0.01f;
    private float energyMinuseGen = 0.0001f;
    private float weightGen = 1f;
    private float speedGen = 5f;
    private float devideImpulsGen = 0f;
    private float maxWeightChangeCountGen = 0;
    private float weightChangeCoeffGen = 0;
    private float weightChangeTriggerInPersentGen = 75;
    private float mutationRate = 0.01f;

    public float EnergyMinuseGen => energyMinuseGen;
    public float WeightGen => weightGen;
    public float SpeedGen => speedGen;
    public float DevideImpulsGen => devideImpulsGen;
    public float MaxWeightChangeCountGen => maxWeightChangeCountGen;
    public float WeightChangeCoeffGen => weightChangeCoeffGen;
    public float WeightChangeTriggerInPersentGen => weightChangeTriggerInPersentGen;
    public float MutationRate => mutationRate;


    private bool isCarnivorous = false;
    private bool isPlant = false;
    private bool isHerbivore = false;

    public bool IsCarnivorous => isCarnivorous;
    public bool IsPlant => isPlant;
    public bool IsHerbivore => isHerbivore;

    public GeneralGenetic() { }

    public GeneralGenetic(GeneralGenetic initialGen)
    {
        if (initialGen == null)
            throw new System.ArgumentNullException(nameof(initialGen));

        if (initialGen.spesParasiticPlantGens == null)
        {
            spesParasiticPlantGens = new SpesParasiticPlantGens();
        } else
        {
            spesParasiticPlantGens = initialGen.spesParasiticPlantGens.Clone();
        }

        mutationGen = initialGen.mutationGen;
        energyMinuseGen = initialGen.energyMinuseGen;
        weightGen = initialGen.weightGen;
        speedGen = initialGen.speedGen;
        devideImpulsGen = initialGen.devideImpulsGen;
        maxWeightChangeCountGen = initialGen.maxWeightChangeCountGen;
        weightChangeCoeffGen = initialGen.weightChangeCoeffGen;
        weightChangeTriggerInPersentGen = initialGen.weightChangeTriggerInPersentGen;
        mutationRate = initialGen.mutationRate;

        isCarnivorous = initialGen.isCarnivorous;
        isPlant = initialGen.isPlant;
        isHerbivore = initialGen.isHerbivore;

    }
    public void MyAwake(WakeUp wake)
    {
        this.wake = wake;

        SpriteRenderer sr = wake.Sr;

        mutationRate = mutationGen;

        Color color = sr.color;
        color.r += mutationRate * Random.Range(-1, 2);
        color.g += mutationRate * Random.Range(-1, 2);
        color.b += mutationRate * Random.Range(-1, 2);
        color.r = Mathf.Clamp01(color.r);
        color.g = Mathf.Clamp01(color.g);
        color.b = Mathf.Clamp01(color.b);
        sr.color = color;


        if (color.r > 0.4)
        {
            isCarnivorous = true;
        }
        else
        {
            isCarnivorous = false;
        }
        if (color.g > 0.4)
        {
            isPlant = true;
        }
        else
        {
            isPlant = false;
        }
        if (color.b > 0.4)
        {
            isHerbivore = true;
        }
        else
        {
            isHerbivore = false;
        }

        weightGen = weightGen + (mutationRate * Random.Range(-1, 2));
        if (weightGen < 0.1f) weightGen = 0.1f;

        devideImpulsGen += 0.01f * Random.Range(-1, 2);

        Vector3 newScale = Vector3.one;
        newScale *= weightGen;
        float r = Random.Range(-1, 2);
        if (r == 1 && newScale.y > 0.15)
        {
            newScale.x += 0.1f;
            newScale.y -= 0.1f;
        }
        else if (r == -1 && newScale.x > 0.15)
        {
            newScale.y += 0.1f;
            newScale.x -= 0.1f;
        }
        wake.transform.localScale = newScale;

        Rigidbody2D rb = wake.Rb;
        rb.mass = weightGen;

        maxWeightChangeCountGen += Random.Range(-1, 2);
        weightChangeCoeffGen += Random.Range(-1, 2) * mutationRate;
        weightChangeTriggerInPersentGen += Random.Range(-1, 2) * mutationRate;

    }

    public void DevideMoment()
    {
        mutationRate += (Random.Range(-1, 2) * mutationGen);
    }
}
