using Unity.VisualScripting;
using UnityEngine;

public class Brain : MonoBehaviour
{
    private WakeUp wake;
    private Behavior[] allBehaviors;

    void Awake()
    {
        allBehaviors = GetComponents<Behavior>();
        foreach (var behavior in allBehaviors)
        {
            behavior.enabled = false;
        }
    }

    public void MyAwake(WakeUp wake)
    {
        this.wake = wake;

        InitBehavior();
    }

    private void InitBehavior()
    {
        Behavior b = null;
        foreach (var behavior in allBehaviors)
        {
            if (behavior.CanBeActive(wake.MyGens))
            {
                behavior.enabled = true;
                b = behavior;
                b.MyAwake(wake);
                break;
            }
        }

        if (b == null) Destroy(wake.gameObject);
        else
        {
            UnitManager.Sub(b);
        }
    }
}
