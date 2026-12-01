using System.Collections.Generic;

public class ReasonMachine
{
    private Dictionary<string, bool> reasons = new Dictionary<string, bool>();

    public bool Can()
    {
        foreach (string key in reasons.Keys) if (reasons[key]) return false;
        return true;
    }

    public void SetReason(string reason, bool state)
    {
        if (!reasons.ContainsKey(reason)) reasons.Add(reason, state);
        else reasons[reason] = state;
    }
}
