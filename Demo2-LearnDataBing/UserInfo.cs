using System.ComponentModel;

namespace Demo2_LearnDataBing
{
    public class UserInfo : INotifyPropertyChanged
    {
        public string _name;

        public string Name
        {
            get { return _name; }
            set
            {
                if (_name != value)
                {
                    _name = value;

                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Name)));
                }
            }
        }

        private string _position;
        public string Position
        {
            get => _position;
            set
            {
                _position = value;

                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Position)));
            }
        }

        private int _level;
        public int Level
        {
            get => _level;
            set
            {
                if (_level == value)
                    return;

                _level = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Level)));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
