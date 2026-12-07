using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Testing.Input;

namespace BackspaceClient.Game.Tests.Visual;

public abstract partial class ManualInputBackspaceClientTestScene : BackspaceClientTestScene
{
    private Container<Drawable> content;
    protected override Container<Drawable> Content => content;

    protected ManualInputManager InputManager { get; }

    protected ManualInputBackspaceClientTestScene()
    {
        var mainContent = content = new Container { RelativeSizeAxes = Axes.Both };

        base.Content.Add(InputManager = new() {
                UseParentInput = true,
                Child = mainContent
        });
    }
}
