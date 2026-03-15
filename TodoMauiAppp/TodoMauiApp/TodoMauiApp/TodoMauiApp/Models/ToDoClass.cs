using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TodoMauiApp.Models
{
    public class ToDoClass : INotifyPropertyChanged
    {
        private int _item_id;
        private string _item_name = string.Empty;
        private string _item_description = string.Empty;
        private string _status = "pending";
        private int _user_id;

        public int item_id
        {
            get { return _item_id; }
            set { _item_id = value; OnPropertyChanged(); }
        }

        public string item_name
        {
            get { return _item_name; }
            set { _item_name = value ?? string.Empty; OnPropertyChanged(); }
        }

        public string item_description
        {
            get { return _item_description; }
            set { _item_description = value ?? string.Empty; OnPropertyChanged(); }
        }

        public string status
        {
            get { return _status; }
            set { _status = value ?? "pending"; OnPropertyChanged(); }
        }

        public int user_id
        {
            get { return _user_id; }
            set { _user_id = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}