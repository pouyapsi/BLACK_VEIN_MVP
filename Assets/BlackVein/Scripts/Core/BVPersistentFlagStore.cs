using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BVBoolFlag
{
    public string id;
    public bool value;
}

[Serializable]
public class BVIntFlag
{
    public string id;
    public int value;
}

public class BVPersistentFlagStore : MonoBehaviour
{
    [Header("Flags")]
    public List<BVBoolFlag> boolFlags = new List<BVBoolFlag>();
    public List<BVIntFlag> intFlags = new List<BVIntFlag>();

    public bool GetBool(string id)
    {
        BVBoolFlag flag = FindBoolFlag(id);
        return flag != null && flag.value;
    }

    public void SetBool(string id, bool value)
    {
        if (string.IsNullOrWhiteSpace(id)) return;

        BVBoolFlag flag = FindBoolFlag(id);

        if (flag == null)
        {
            flag = new BVBoolFlag();
            flag.id = id;
            boolFlags.Add(flag);
        }

        flag.value = value;
    }

    public int GetInt(string id)
    {
        BVIntFlag flag = FindIntFlag(id);
        return flag != null ? flag.value : 0;
    }

    public void SetInt(string id, int value)
    {
        if (string.IsNullOrWhiteSpace(id)) return;

        BVIntFlag flag = FindIntFlag(id);

        if (flag == null)
        {
            flag = new BVIntFlag();
            flag.id = id;
            intFlags.Add(flag);
        }

        flag.value = value;
    }

    public void AddInt(string id, int delta)
    {
        SetInt(id, GetInt(id) + delta);
    }

    private BVBoolFlag FindBoolFlag(string id)
    {
        for (int i = 0; i < boolFlags.Count; i++)
        {
            if (boolFlags[i] != null && boolFlags[i].id == id) return boolFlags[i];
        }

        return null;
    }

    private BVIntFlag FindIntFlag(string id)
    {
        for (int i = 0; i < intFlags.Count; i++)
        {
            if (intFlags[i] != null && intFlags[i].id == id) return intFlags[i];
        }

        return null;
    }
}
