using BackspaceClient.Game.Screens;
using BackspaceClient.Game.Utils;
using osu.Framework;
using osu.Framework.Screens;

namespace BackspaceClient.Game
{
    public partial class BackspaceClientGame : BackspaceClientGameBase
    {
        protected override void LoadComplete()
        {
            base.LoadComplete();

            ScreenStack.Push(new LoginScreen());
        }

        protected override BatteryInfo GetBatteryInfo() => FrameworkEnvironment.UseSDL3 ? new SDL3BatteryInfo() : new SDL2BatteryInfo();
    }
}
