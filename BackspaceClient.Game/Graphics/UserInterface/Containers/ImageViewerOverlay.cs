using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Framework.Input.Events;
using osuTK;
using osuTK.Input;

namespace BackspaceClient.Game.Graphics.UserInterface.Containers;

public partial class ImageViewerOverlay : OverlayContainer
{
    private static readonly Colour4 dim_background_colour = Colour4.Black.Opacity(0.75f);

    private WindowContainer windowContainer;

    private Sprite imageSprite;

    public ImageViewerOverlay()
    {
        RelativeSizeAxes = Axes.Both;
    }

    [BackgroundDependencyLoader]
    private void load()
    {
        InternalChildren =
        [
            new Box
            {
                RelativeSizeAxes = Axes.Both,
                Colour = dim_background_colour,
            },
            windowContainer = new WindowContainer
            {
                OnClose = Hide,
                Title = "Image viewer",
                Icon = FontAwesome.Solid.Image,
            }
        ];
        windowContainer.Add(imageSprite = new Sprite
        {
            RelativeSizeAxes = Axes.Both,
            FillMode = FillMode.Fit,
            Anchor = Anchor.Centre,
            Origin = Anchor.Centre,
        });
    }


    public void SetImage(Texture texture) => imageSprite.Texture = texture;

    public void ShowImage(Texture texture)
    {
        if (texture == null)
            return;

        SetImage(texture);
        windowContainer.Position = Vector2.Zero;
        Show();
    }

    protected override void PopIn()
    {
        this.FadeIn(220, Easing.OutQuint);
        windowContainer.ScaleTo(1f, 280, Easing.OutBack);
    }

    protected override void PopOut()
    {
        this.FadeOut(180, Easing.InQuint);
        windowContainer.ScaleTo(0.95f, 200, Easing.InQuint);
    }

    protected override bool OnClick(ClickEvent e)
    {
        if (!windowContainer.ReceivePositionalInputAt(e.ScreenSpaceMousePosition))
            Hide();

        return true;
    }

    protected override bool OnKeyDown(KeyDownEvent e)
    {
        if (e.Key == Key.Escape)
        {
            Hide();
            return true;
        }

        return base.OnKeyDown(e);
    }
}
