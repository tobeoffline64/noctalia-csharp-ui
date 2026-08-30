namespace Noctalia.Notes.ViewModels;

public class NoteFolderViewModel : ViewModelBase
{
    private string _id = string.Empty;
    private string _name = string.Empty;
    private string _icon = "📁";
    private int _noteCount;
    private bool _isSelected;
    private bool _isSystem;

    public string Id { get => _id; set => SetProperty(ref _id, value); }
    public string Name { get => _name; set => SetProperty(ref _name, value); }
    public string Icon { get => _icon; set => SetProperty(ref _icon, value); }
    public int NoteCount { get => _noteCount; set => SetProperty(ref _noteCount, value); }
    public bool IsSelected { get => _isSelected; set => SetProperty(ref _isSelected, value); }
    public bool IsSystem { get => _isSystem; set => SetProperty(ref _isSystem, value); }
}
