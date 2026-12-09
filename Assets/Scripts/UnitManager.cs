using NUnit.Framework;
using System;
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
            Destroy(behavior.gameObject);
            Remove(behavior);
            unSubbedUnits.RemoveAt(i);
        }

        b += Time.deltaTime;
        if (b > 10)
        {
            b = 0;
            LogUnits();
        }

        foreach (var unit in units)
        {
            unit.MyUpdate(Time.deltaTime); 
        }
    }

    float b = 0;
    void FixedUpdate()
    {
        for (int i = 0; i < units.Count; i++)
        {
            units[i].managerIndex = i;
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

    private static void Remove(Behavior b)
    {
        int index = b.managerIndex;       
        int last = units.Count - 1;
        units[index] = units[last];       
        units[index].managerIndex = index;
        units.RemoveAt(last);
    }

    public static void LogUnits()
    {
        if (units == null)
        {
            Debug.LogWarning("units == null");
            return;
        }

        Debug.Log($"units.Count = {units.Count}");

        for (int i = 0; i < units.Count; i++)
        {
            try
            {
                var u = units[i];

                if (u == null) { Debug.Log($"[{i}] <unit null>"); continue; }
                if (u.Wake == null) { Debug.Log($"[{i}] <Wake null>"); continue; }
                if (u.gameObject == null) { Debug.Log($"[{i}] <gameObject null>"); continue; }

                Debug.Log($"[{i}] name='{u.Wake.name}', managerIndex={u.managerIndex}, " +
                          $"instanceID={u.Wake.GetEntityId()}, active={u.gameObject.activeInHierarchy}");
            }
            catch (Exception e)
            {
                Debug.LogError($"[{i}] EXCEPTION: {e}");
            }
        }

        Debug.Log("------------------------------------------------------------");
    }
}
