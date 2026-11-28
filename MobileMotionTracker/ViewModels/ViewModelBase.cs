//INotifyPropertyChanged értesítést biztosít a felhasználói felületnek, ha a ViewModel bármelyik tulajdonsága megváltozik.

using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MobileMotionTracker.ViewModels
{
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}