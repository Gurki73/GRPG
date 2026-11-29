using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IntroStep
{
    public System.Action OnStart;
    public System.Func<bool> Condition;
    public float DelayAfter;

    public bool WaitForInput;
}

