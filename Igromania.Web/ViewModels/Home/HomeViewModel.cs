namespace Igromania.Web.ViewModels.Home;

public sealed class HomeViewModel
{
    public int ContentId { get; set; }
    public HeadViewModel Head { get; set; } = new();
    public HeaderViewModel Header { get; set; } = new();
    public SidebarViewModel Sidebar { get; set; } = new();
    public MainViewModel Main { get; set; } = new();
    public FooterViewModel Footer { get; set; } = new();
    public MobileNavigationViewModel MobileNavigation { get; set; } = new();
    public NextDataViewModel NextData { get; set; } = new();
}
