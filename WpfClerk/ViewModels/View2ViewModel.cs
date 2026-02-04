using System.Windows;
using CommunityToolkit.Mvvm.Input;

namespace WpfClerk.ViewModels
{
    public sealed partial class View2ViewModel : TabViewModel
    {
        public override string Title => "View 2";

        public string Email => "andrei.karymau@gmail.com";

        [RelayCommand]
        private void CopyEmail()
        {
            Clipboard.SetText(Email);
        }
    }
}
