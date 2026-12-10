using System.Linq;
using BackspaceClient.Game.Graphics.UserInterface.Containers;
using BackspaceClient.Game.Tests.Visual.Templates;
using NUnit.Framework;
using osu.Framework.Graphics;
using osu.Framework.Testing;

namespace BackspaceClient.Game.Tests.Visual.UserInterface;

public partial class MessageViewTestScene : ManualInputBackspaceClientTestScene
{
    private StyledContextMenuContainer contextMenu;
    private MessageView messageView;

    public MessageViewTestScene()
    {
        contextMenu ??= new() {
            RelativeSizeAxes = Axes.Both,
        };
        Add(contextMenu);
    }

    [SetUp]
    public void Setup()
    {
        Schedule(() =>
        {
            contextMenu.Clear();

            messageView = new(DataGenerator.CreateMessage(), null, null);

            contextMenu.Add(messageView);
        });
    }

    [Test]
    public void CursorManipulations()
    {
        AddAssert("Message view is not null", () => messageView != null);
        AddStep("Hover on message", () => InputManager.MoveMouseTo(messageView));
        AddStep("Right click on message", () => InputManager.Click(osuTK.Input.MouseButton.Right));
        AddAssert("Context menu opened", () => contextMenu.ChildrenOfType<StyledContextMenuContainer.StyledContextMenu>().First().State == osu.Framework.Graphics.UserInterface.MenuState.Open);
        AddStep("Hover on option", () => InputManager.MoveMouseTo(contextMenu.ChildrenOfType<StyledContextMenuContainer.StyledDrawableMenuItem>().First()));
        AddStep("Left click on message", () => InputManager.Click(osuTK.Input.MouseButton.Left));
    }
}
