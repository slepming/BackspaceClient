using BackspaceClient.Game.Graphics.UserInterface;
using BackspaceClient.Game.Tests.Visual.Templates;
using BackspaceClient.Game.Utils;
using NUnit.Framework;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osuTK;

namespace BackspaceClient.Game.Tests.Visual.UserInterface;

public partial class ChatHeaderBarOverlayTestScene : BackspaceClientTestScene
{
    private ChatHeaderBarOverlay bar;

    [SetUp]
    public void Setup()
    {
        Schedule(() =>
        {
            Clear();
            bar = new();
            Add(bar);
            bar.Username.Value = DataGenerator.RandomString(10);
            bar.DisplayName.Value = DataGenerator.RandomString(10);
        });
    }

    [Test]
    public void State()
    {
        AddStep("Toggle bar", () => bar.ToggleVisibility());
        AddStep("Change username", () => bar.Username.Value = DataGenerator.RandomString(10));
        AddStep("Change Display name", () => bar.DisplayName.Value = DataGenerator.RandomString(10));
    }
}

internal partial class ChatHeaderBarOverlay : OverlayContainer
{
    private static readonly Colour4 bar_bg_colour = Colour4.FromHex("#121215").Opacity(0.95f);
    private static readonly Colour4 bar_border_colour = Colour4.FromHex("#27272A");
    private static readonly Colour4 avatar_fallback_colour = Colour4.FromHex("#3F3F46");
    private static readonly Colour4 username_colour = Colour4.FromHex("#F4F4F5");
    private static readonly Colour4 display_name_colour = Colour4.FromHex("#71717A");

    private const float bar_height = 52f;
    private const float avatar_size = 32f;

    public Bindable<string> Username { get; } = new();
    public Bindable<string> DisplayName { get; } = new();
    public Bindable<string> AvatarUrl { get; } = new();
    public Bindable<string> AvatarColor { get; } = new("sky");

    private Bindable<float> battery { get; } = new(0f);

    private readonly string instanceUrl;

    private Container avatarContainer;
    private Container batteryContainer;

    private Box batteryIndicator;

    private SpriteText usernameText;
    private SpriteText displayNameText;

    public ChatHeaderBarOverlay(string currentInstance = null)
    {
        instanceUrl = currentInstance;

        Anchor = Anchor.TopLeft;
        Origin = Anchor.TopLeft;
        RelativeSizeAxes = Axes.X;
        Height = bar_height;
    }

    [BackgroundDependencyLoader]
    private void load()
    {
        InternalChildren =
        [
            new Box
            {
                RelativeSizeAxes = Axes.Both,
                Colour = bar_bg_colour,
            },
            new Box
            {
                Anchor = Anchor.BottomLeft,
                Origin = Anchor.BottomLeft,
                RelativeSizeAxes = Axes.X,
                Height = 1f,
                Colour = bar_border_colour,
            },
            new Container
            {
                RelativeSizeAxes = Axes.Both,
                Padding = new MarginPadding { Horizontal = 14 },
                Children =
                [
                    avatarContainer = new Container
                    {
                        Anchor = Anchor.CentreLeft,
                        Origin = Anchor.CentreLeft,
                        Size = new Vector2(avatar_size),
                        Masking = true,
                        CornerRadius = avatar_size / 2f,
                        Children =
                        [
                            new Box
                            {
                                RelativeSizeAxes = Axes.Both,
                                Colour = avatar_fallback_colour,
                            },
                            new BindableAvatar(AvatarUrl, AvatarColor, instanceUrl)
                            {
                                RelativeSizeAxes = Axes.Both,
                            }
                        ]
                    },
                    new Container
                    {
                        RelativeSizeAxes = Axes.Both,
                        Padding = new MarginPadding { Left = avatar_size + 12 },
                        Children =
                        [
                            usernameText = new SpriteText
                            {
                                Anchor = Anchor.CentreLeft,
                                Origin = Anchor.BottomLeft,
                                Position = new Vector2(0, -1f),
                                Font = new FontUsage(family: BackspaceFonts.Inter, size: 14, weight: "Bold"),
                                Colour = username_colour,
                                Truncate = true,
                            },
                            displayNameText = new SpriteText
                            {
                                Anchor = Anchor.CentreLeft,
                                Origin = Anchor.TopLeft,
                                Position = new Vector2(0, 1f),
                                Font = new FontUsage(family: BackspaceFonts.Inter, size: 12),
                                Colour = display_name_colour,
                                Truncate = true,
                            }
                        ]
                    },
                    batteryContainer = new()
                    {
                        Width = 50,
                        Height = 30,
                        Anchor = Anchor.CentreRight,
                        Origin = Anchor.CentreRight,
                        Margin = new(5f),
                        Masking = true,
                        BorderColour = Colour4.White,
                        BorderThickness = 4f,
                        CornerRadius = 3f,
                        Children =
                        [
                            new Box()
                            {
                                Colour = Colour4.Transparent,
                                RelativeSizeAxes = Axes.Both,
                            },
                            batteryIndicator = new Box()
                            {
                                RelativeSizeAxes = Axes.Both,
                                Size = new(0.1f, 0.8f),
                                Anchor = Anchor.CentreLeft,
                                Origin = Anchor.CentreLeft,
                                Colour = Colour4.Pink,
                            }
                        ]
                    }
                ]
            }
        ];
    }

    protected override void LoadComplete()
    {
        base.LoadComplete();

        Username.BindValueChanged(u =>
        {
            usernameText.Text = u.NewValue ?? string.Empty;
            updateTextPositions();
        }, true);

        DisplayName.BindValueChanged(d =>
        {
            displayNameText.Text = d.NewValue ?? string.Empty;
            updateTextPositions();
        }, true);
    }

    private void updateTextPositions()
    {
        bool hasDisplayName = !string.IsNullOrEmpty(displayNameText.Text.ToString()) && displayNameText.Text != usernameText.Text;

        displayNameText.Alpha = hasDisplayName ? 1f : 0f;

        if (hasDisplayName)
        {
            usernameText.Anchor = Anchor.CentreLeft;
            usernameText.Origin = Anchor.BottomLeft;
            usernameText.Y = -1f;
        }
        else
        {
            usernameText.Anchor = Anchor.CentreLeft;
            usernameText.Origin = Anchor.CentreLeft;
            usernameText.Y = 0f;
        }
    }

    protected override void PopIn()
    {
        this.FadeIn(200, Easing.OutQuint)
            .MoveToY(0f, 240, Easing.OutQuint);
    }

    protected override void PopOut()
    {
        this.FadeOut(160, Easing.InQuint)
            .MoveToY(-bar_height, 200, Easing.InQuint);
    }
}

