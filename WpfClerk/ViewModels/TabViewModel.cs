using CommunityToolkit.Mvvm.ComponentModel;

namespace WpfClerk.ViewModels
{
    public abstract partial class TabViewModel : ObservableObject
    {
        public abstract string Title { get; }
    }
}
