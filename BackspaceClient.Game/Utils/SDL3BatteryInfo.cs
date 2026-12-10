using SDL;

namespace BackspaceClient.Game.Utils;

public unsafe class SDL3BatteryInfo : BatteryInfo
{
    public override double? ChargeLevel
    {
        get
        {
            int percentage;
            SDL3.SDL_GetPowerInfo(null, &percentage);

            if (percentage == -1)
                return null;

            return percentage / 100.0;
        }
    }

    public override bool OnBattery => SDL3.SDL_GetPowerInfo(null, null) == SDL_PowerState.SDL_POWERSTATE_ON_BATTERY;
}
