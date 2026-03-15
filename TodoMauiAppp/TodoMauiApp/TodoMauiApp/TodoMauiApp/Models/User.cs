using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TodoMauiApp.Models
{
    public class User : INotifyPropertyChanged
    {
        private int _userId;
        private string _userName = string.Empty;
        private string _email = string.Empty;
        private string _password = string.Empty;

        public int UserId
        {
            get { return _userId; }
            set { _userId = value; OnPropertyChanged(); }
        }

        public string UserName
        {
            get { return _userName; }
            set { _userName = value ?? string.Empty; OnPropertyChanged(); }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value ?? string.Empty; OnPropertyChanged(); }
        }

        public string Password
        {
            get { return _password; }
            set { _password = value ?? string.Empty; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}