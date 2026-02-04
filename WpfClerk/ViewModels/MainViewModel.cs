using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace WpfClerk.ViewModels
{
    public sealed partial class MainViewModel : ObservableObject
    {
        public ObservableCollection<TabViewModel> Tabs { get; }

        [ObservableProperty]
        private TabViewModel? selectedTab;

        public AuthViewModel Auth { get; }

        public MainViewModel(
            View1ViewModel view1ViewModel,
            View2ViewModel view2ViewModel,
            AuthViewModel authViewModel)
        {
            Auth = authViewModel;
            Tabs = new ObservableCollection<TabViewModel>
            {
                view1ViewModel,
                view2ViewModel
            };

            SelectedTab = Tabs.Count > 0 ? Tabs[0] : null;
        }
    }
}
