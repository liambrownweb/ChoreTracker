using CommunityToolkit.Mvvm.ComponentModel;

namespace ChoreTracker.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _greeting = "Chore Tracker";
}
