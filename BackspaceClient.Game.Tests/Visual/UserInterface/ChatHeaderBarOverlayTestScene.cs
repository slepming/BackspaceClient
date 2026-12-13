using BackspaceClient.Game.Graphics.UserInterface;
using BackspaceClient.Game.Graphics.UserInterface.Containers;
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
        AddSliderStep("Battery charge level", 0.0, 1.0, 0.5, v => batteryInfo?.CL.Value = v);
        AddAssert("Check charge level", () => batteryInfo?.ChargeLevel == batteryInfo.CL.Value);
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
