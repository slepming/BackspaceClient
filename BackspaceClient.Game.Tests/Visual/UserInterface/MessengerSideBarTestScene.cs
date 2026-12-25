using System;
using System.Linq;
using BackspaceClient.Game.Graphics.UserInterface;
using BackspaceClient.Game.Tests.Visual.Templates;
using NUnit.Framework;

namespace BackspaceClient.Game.Tests.Visual.UserInterface;

public partial class MessengerSideBarTestScene : ManualInputBackspaceClientTestScene
{
    private MessengerSideBar sideBar;

    protected readonly Random Random = new();

    [SetUp]
    public void Setup()
    {
        Scheduler.Add(() =>
        {
            Clear();
            sideBar = new();
            Add(sideBar);
            sideBar.Show();
        });
    }

    [Test]
    public void CardManipulations()
    {
        AddStep("Open sidebar", () =>
        {
            InputManager.ReleaseKey(osuTK.Input.Key.ControlLeft);
            InputManager.PressKey(osuTK.Input.Key.ControlLeft);
            InputManager.MoveMouseTo(sideBar, new(500));
        });
        AddRepeatStep("Increment cards count", () =>
        {
            sideBar.AddOrUpdateChannel(new()
            {
                Id = RandomString(15),
                Members = [
                    DataGenerator.CreateUser()
                ]
            }, null);
        }, 5);

        AddAssert("Sidebar opened?", () => sideBar.IsOpened);

        AddStep("Hover card", () => InputManager.MoveMouseTo(sideBar.Channels.First().Value));

        AddWaitStep("Delay", 5);

        AddStep("Select channel", () => {
            InputManager.MoveMouseTo(sideBar.Channels.First().Value);
            InputManager.Click(osuTK.Input.MouseButton.Left);
        });

        AddWaitStep("Delay", 5);

        AddStep("Increment unread message", () =>
        {
            foreach (var kv in sideBar.Channels)
                ++kv.Value.UnreadMessagesCount.Value;
        });

        AddWaitStep("Delay", 5);

        AddStep("Decrement unread message", () =>
        {
            foreach (var kv in sideBar.Channels)
                --kv.Value.UnreadMessagesCount.Value;
        });

        AddWaitStep("Delay", 5);

        AddStep("Hide sidebar", () => {
            InputManager.ReleaseKey(osuTK.Input.Key.ControlLeft);
            InputManager.MoveMouseTo(sideBar, new(500));
        });
    }

    public string RandomString(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789abcdefghijklmnopqrstuvwxyz :?.\"";
        return new string([.. Enumerable.Repeat(chars, length).Select(s => s[Random.Next(s.Length)])]);
    }
}
