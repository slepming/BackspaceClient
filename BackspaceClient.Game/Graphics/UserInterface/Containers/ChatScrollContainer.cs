using System;
using osu.Framework.Input.Events;

namespace BackspaceClient.Game.Graphics.UserInterface.Containers;

public partial class ChatScrollContainer : BackspaceScrollContainer
{
    public Action OnScolledToBegin;

    protected override bool OnScroll(ScrollEvent e)
    {
        if (Current < 0.1) OnScolledToBegin?.Invoke();

        return base.OnScroll(e);
    }
}

