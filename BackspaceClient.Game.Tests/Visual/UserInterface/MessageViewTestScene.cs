using BackspaceClient.Game.Graphics.UserInterface.Containers;
using BackspaceClient.Game.Tests.Visual.Templates;
using NUnit.Framework;

namespace BackspaceClient.Game.Tests.Visual.UserInterface;

public partial class MessageViewTestScene : ManualInputBackspaceClientTestScene
{
    private StyledContextMenuContainer contextMenu;
    private MessageView messageView;

    public MessageViewTestScene()
    {
        contextMenu ??= new();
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
}
