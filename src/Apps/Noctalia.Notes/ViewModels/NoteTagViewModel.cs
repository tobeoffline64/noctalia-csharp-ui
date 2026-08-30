namespace Noctalia.Notes.ViewModels;

public class NoteTagViewModel : ViewModelBase
{
    private string _name = string.Empty;
    private int _count;
    private bool _isSelected;

    public string Name { get => _name; set => SetProperty(ref _name, value); }
    public int Count { get => _count; set => SetProperty(ref _count, value); }
    public bool IsSelected { get => _isSelected; set => SetProperty(ref _isSelected, value); }
    public string DisplayName => $"#{Name}";
}
