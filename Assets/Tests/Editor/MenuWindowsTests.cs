using NUnit.Framework;
using UnityEngine.Events;

public class MenuWindowsTests
{
    private bool playOpen;
    private bool catalogOpen;
    private bool settingsOpen;
    private UnityAction play;
    private UnityAction catalog;
    private UnityAction settings;

    [SetUp]
    public void Build()
    {
        playOpen = catalogOpen = settingsOpen = false;
        MenuWindows windows = new MenuWindows();
        play = windows.Toggle(() => playOpen, () => playOpen = true, () => playOpen = false);
        catalog = windows.Toggle(() => catalogOpen, () => catalogOpen = true, () => catalogOpen = false);
        settings = windows.Toggle(() => settingsOpen, () => settingsOpen = true, () => settingsOpen = false);
    }

    [Test]
    public void OpeningAWindowClosesTheOthers()
    {
        play();
        catalog();
        Assert.That((playOpen, catalogOpen, settingsOpen), Is.EqualTo((false, true, false)));

        settings();
        Assert.That((playOpen, catalogOpen, settingsOpen), Is.EqualTo((false, false, true)));
    }

    [Test]
    public void ClickingTheOpenWindowsButtonClosesIt()
    {
        catalog();
        catalog();
        Assert.That((playOpen, catalogOpen, settingsOpen), Is.EqualTo((false, false, false)));
    }
}
