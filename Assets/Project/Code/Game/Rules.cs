using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEditorInternal;
using UnityEngine;

public class Rules
{
    public static float ArmorToDamageReduction(int armor)
    {
        return ((float)armor) / ((float)armor + 50f);
    }
}
