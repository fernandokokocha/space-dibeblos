using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickHero : MonoBehaviour
{
    public event Action<string> OnHeroPicked;
    public void Pick(string klass)
    {
        OnHeroPicked?.Invoke(klass);
    }
}
