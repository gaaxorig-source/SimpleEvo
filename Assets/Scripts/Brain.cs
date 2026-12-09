using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Brain
{
    private WakeUp wake;

    public PlantBehavior plantBehavior { get; private set; }
    public ParasiticPlantBehavior parasiticPlantBehavior { get; private set; }

    private List<Behavior> allBehaviors;

    public Behavior currentBehavior { get; private set; }

    public void MyAwake(WakeUp wake)
    {
        this.wake = wake;
        if (allBehaviors == null)
        {
            allBehaviors = new List<Behavior>();

            if (plantBehavior == null) plantBehavior = new PlantBehavior();
            if (parasiticPlantBehavior == null) parasiticPlantBehavior = new ParasiticPlantBehavior();

            allBehaviors.Add(plantBehavior);
            allBehaviors.Add(parasiticPlantBehavior);
        }

        InitBehavior();
    }

    private void InitBehavior()
    {
        Behavior b = null;
        foreach (var behavior in allBehaviors)
        {
            if (behavior.CanBeActive(wake.MyGens))
            {
                b = behavior;
                b.MyAwake(wake);
                wake.SetCurrentBehavior(b);
                break;
            }
        }

        if (b == null) GameObject.Destroy(wake.gameObject);
        else
        {
            currentBehavior = b;
            UnitManager.Sub(b);
        }
    }
}
