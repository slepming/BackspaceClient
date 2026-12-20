using BackspaceClient.Game.Graphics.UserInterface.Containers;
using BackspaceClient.Game.Tests.Visual.Templates;
using NUnit.Framework;
using osu.Framework.Graphics.Textures;

namespace BackspaceClient.Game.Tests.Visual.UserInterface;

public partial class UserProfileOverlayTestScene : BackspaceClientTestScene
{
    private UserProfileOverlay overlay;

    private Texture texture;

    [SetUp]
    public void Setup()
    {
        Schedule(() =>
        {
            Clear();
            overlay = new(null);
            Add(overlay);
        });
    }

    [Test]
    public void Manipulations()
    {
        AddStep("Toggle overlay", () => overlay.ShowProfile(DataGenerator.CreateUser()));
    }
}

