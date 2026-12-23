using System.Collections.Generic;
using Igromania.Web.ViewModels.Home;

namespace Igromania.Web.ViewModels.Game;

public sealed class GamePageViewModel
{
    public HeadViewModel Head { get; set; } = new();
    public HeaderViewModel Header { get; set; } = new();
    public SidebarViewModel Sidebar { get; set; } = new();
    public FooterViewModel Footer { get; set; } = new();
    public MobileNavigationViewModel MobileNavigation { get; set; } = new();
    public GameEntry Game { get; set; } = new();
}
