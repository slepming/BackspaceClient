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
using osu.Framework.Logging;
using osuTK;

namespace BackspaceClient.Game.Tests.Visual.UserInterface;

public partial class ChatHeaderBarOverlayTestScene : BackspaceClientTestScene
{
    private ChatHeaderBarOverlay bar;

    private DependencyContainer dependencies;

    private TestBatteryInfo batteryInfo = new();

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

    [Test]
    public void Battery()
    {
        AddStep("Toggle bar", () => bar.ToggleVisibility());
        AddSliderStep("Battery charge level", 0.0, 1.0, 0.5, v => batteryInfo.CL.Value = v);
        AddAssert("Check charge level", () => batteryInfo.ChargeLevel == batteryInfo.CL.Value);
    }

    protected override IReadOnlyDependencyContainer CreateChildDependencies(IReadOnlyDependencyContainer parent)
    {
        dependencies = new(parent);
        dependencies.CacheAs<BatteryInfo>(batteryInfo);

        return dependencies;
    }
}

internal class TestBatteryInfo : BatteryInfo
{
    public BindableDouble CL { get; } = new();
    public override double? ChargeLevel => CL.Value;

    public BindableBool OB { get; } = new();
    public override bool OnBattery => true;
}

internal partial class ChatHeaderBarOverlay : OverlayContainer
{
    private static readonly Colour4 bar_bg_colour = Colour4.FromHex("#121215").Opacity(0.95f);
    private static readonly Colour4 bar_border_colour = Colour4.FromHex("#27272A");
    private static readonly Colour4 avatar_fallback_colour = Colour4.FromHex("#3F3F46");
    private static readonly Colour4 username_colour = Colour4.FromHex("#F4F4F5");
    private static readonly Colour4 display_name_colour = Colour4.FromHex("#71717A");

    private static readonly Colour4 battery_border_colour = new Colour4(0.153f, 0.153f, 0.165f, 1f); // From hex don't working here. Idk
    private static readonly Colour4 battery_bg_colour = new Colour4(0.035f, 0.035f, 0.043f, 1f);
    private static readonly Colour4 battery_ok_colour = new Colour4(0.133f, 0.773f, 0.369f, 1f);
    private static readonly Colour4 battery_warn_colour = new Colour4(0.961f, 0.620f, 0.043f, 1f);
    private static readonly Colour4 battery_low_colour = new Colour4(0.937f, 0.267f, 0.267f, 1f);
    private static readonly Colour4 battery_text_colour = new Colour4(0.631f, 0.631f, 0.667f, 1f);

    private const float bar_height = 52f;
    private const float avatar_size = 32f;
    private const float battery_width = 34f;
    private const float battery_height = 18f;

    public Bindable<string> Username { get; } = new();
    public Bindable<string> DisplayName { get; } = new();
    public Bindable<string> AvatarUrl { get; } = new();
    public Bindable<string> AvatarColor { get; } = new("sky");

    private readonly string instanceUrl;

    private Container avatarContainer;
    private Container batteryContainer;
    private Box batteryIndicator;
    private SpriteText batteryPercentText;

    private SpriteText usernameText;
    private SpriteText displayNameText;

    [Resolved(canBeNull: true)]
    private BatteryInfo batteryInfo { get; set; }

    private double? chargeLevel => batteryInfo?.ChargeLevel;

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
                        Padding = new MarginPadding
                        {
                            Left = avatar_size + 12,
                            Right = battery_width + 48,
                        },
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
                    batteryPercentText = new SpriteText
                    {
                        Anchor = Anchor.CentreRight,
                        Origin = Anchor.CentreRight,
                        Position = new Vector2(-(battery_width + 8f), 0f),
                        Font = new FontUsage(family: BackspaceFonts.Inter, size: 12, weight: "Bold"),
                        Colour = battery_text_colour,
                    },
                    batteryContainer = new Container
                    {
                        Width = battery_width,
                        Height = battery_height,
                        Anchor = Anchor.CentreRight,
                        Origin = Anchor.CentreRight,
                        Masking = true,
                        BorderColour = battery_border_colour,
                        BorderThickness = 1.5f,
                        CornerRadius = 4f,
                        Children =
                        [
                            new Box
                            {
                                RelativeSizeAxes = Axes.Both,
                                Colour = battery_bg_colour,
                            },
                            batteryIndicator = new Box
                            {
                                RelativeSizeAxes = Axes.Both,
                                Size = new Vector2(0f, 1f),
                                Anchor = Anchor.CentreLeft,
                                Origin = Anchor.CentreLeft,
                                Colour = battery_ok_colour,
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

        updateBattery();
        Scheduler.AddDelayed(updateBattery, 3000, true);
    }

    private void updateBattery()
    {
        Logger.Log($"Charge level: {chargeLevel}");

        if (chargeLevel is not double level)
        {
            batteryPercentText.Text = string.Empty;
            batteryIndicator.ResizeWidthTo(0f, 200, Easing.OutQuint);
            return;
        }

        float clamped = System.Math.Clamp((float)level, 0f, 1f);
        int percent = System.Math.Clamp((int)System.Math.Round(clamped * 100f), 0, 100);

        Colour4 levelColour = percent <= 10
            ? battery_low_colour
            : percent <= 20
                ? battery_warn_colour
                : battery_ok_colour;

        batteryPercentText.Text = $"{percent}%";
        batteryPercentText.FadeColour(levelColour, 200, Easing.OutQuint);
        batteryIndicator.ResizeWidthTo(clamped, 250, Easing.OutQuint);
        batteryIndicator.FadeColour(levelColour, 200, Easing.OutQuint);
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
