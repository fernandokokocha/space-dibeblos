using System;
using System.Collections.Generic;
using UnityEngine.Events;

public sealed class MenuWindows
{
    private readonly List<Action> closers = new List<Action>();

    public UnityAction Toggle(Func<bool> isOpen, Action open, Action close)
    {
        closers.Add(close);
        return () =>
        {
            bool wasOpen = isOpen();
            foreach (Action closeOne in closers) closeOne();
            if (!wasOpen) open();
        };
    }
}
