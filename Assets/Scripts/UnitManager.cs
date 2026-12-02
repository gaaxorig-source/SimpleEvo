using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class UnitManager : MonoBehaviour
{
    private static List<Behavior> units;
    private static List<Behavior> unSubbedUnits;
    void Awake()
    {
        units = new List<Behavior>(32);
        unSubbedUnits = new List<Behavior>(32);
    }

    void Update()
    {
        for (int i = unSubbedUnits.Count - 1; i >= 0; i--)
        {
            Behavior behavior = unSubbedUnits[i];
            Remove(behavior.managerIndex);
            unSubbedUnits.RemoveAt(i);
            Destroy(behavior.gameObject);
        }

        foreach (var unit in units)
        {
            unit.MyUpdate(Time.deltaTime); 
        }
    }

    //float b = 0;
    void FixedUpdate()
    {
        for (int i = 0; i < units.Count; i++)
        {
            units[i].MyFixedUpdate(Time.fixedDeltaTime);
        }

        
    }

    public static void Sub(Behavior b)
    {
        b.managerIndex = units.Count;
        units.Add(b);
    }

    public static void UnSub(Behavior b)
    {
        unSubbedUnits.Add(b);
    }

    private static void Remove(int index)
    {
        units[index] = units[units.Count - 1];
        units.RemoveAt(units.Count - 1);
        units[index].managerIndex = index;
    }

    public static void LogUnits()
    {
        if (units == null)
        {
            Debug.Log("units == null");
            return;
        }

        Debug.Log($"units.Count = {units.Count}");

        for (int i = 0; i < units.Count; i++)
        {
            var u = units[i];

            if (u == null)
            {
                Debug.Log($"[{i}] <null>");
                continue;
            }

            //Debug.Log($"[{i}] name='{u.name}', managerIndex={u.managerIndex}, instanceID={u.GetEntityId()}, active={u.gameObject.activeInHierarchy}");
        }

        Debug.Log("------------------------------------------------------------");
    }
}
