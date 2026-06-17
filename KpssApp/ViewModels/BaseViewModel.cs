using CommunityToolkit.Mvvm.ComponentModel;

namespace KpssApp.ViewModels
{
    public partial class BaseViewModel : ObservableObject
    {
        [ObservableProperty]
        private string title;

        [ObservableProperty]
        private bool isBusy;
    }
}