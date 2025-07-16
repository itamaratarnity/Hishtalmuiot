namespace BindingIsFun.Models;

public class Pokemon : ObservableObject
{
    private int _id;
    public int Id
    {
        get => _id;
        set
        {
            _id = value;
            OnPropertyChanged(nameof(Id));
        }
    }
    private string _name = string.Empty;

    public string Name
    {
        get => _name;
        set
        {
            if (_name != value) {
                _name = value;
                OnPropertyChanged();
            }
        }
    }

    private string _imageUrl = string.Empty;
    public string ImageUrl
    {
        get => _imageUrl;
        set
        {
            if (_imageUrl == value) return; // Avoid unnecessary updates
            _imageUrl = value;
            OnPropertyChanged(nameof(ImageUrl));
        }
    }

    private string _type = string.Empty;
    public string Type
    {
        get => _type;
        set
        {
            if (_type == value) return; // Avoid unnecessary updates
            _type = value;
            OnPropertyChanged(nameof(Type));
        }
    }

    private int _hitpoints = 0;
    public int Hitpoints
    {
        get => _hitpoints;
        set
        {
            if (_hitpoints == value) return; // Avoid unnecessary updates
            _hitpoints = value;
            OnPropertyChanged(nameof(Hitpoints));
        }
    }

    private string _location = string.Empty;
    public string Location
    {
        get => _location;
        set
        {
            if (_location == value) return; // Avoid unnecessary updates
            _location = value;
            OnPropertyChanged(nameof(Location));
        }
    }
}

