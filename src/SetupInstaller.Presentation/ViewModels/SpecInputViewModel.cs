using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;
using SetupInstaller.Presentation.Commands;

namespace SetupInstaller.Presentation.ViewModels;

public class SpecItemViewModel : ViewModelBase
{
    private string _name = string.Empty;
    private string _value = string.Empty;
    private SpecValueKind _valueKind = SpecValueKind.String;

    public string Name { get => _name; set => SetField(ref _name, value); }
    public string Value { get => _value; set => SetField(ref _value, value); }

    public SpecValueKind ValueKind
    {
        get => _valueKind;
        set => SetField(ref _valueKind, value);
    }

    public IEnumerable<SpecValueKind> ValueKinds => Enum.GetValues<SpecValueKind>();

    public ObservableCollection<SpecItemViewModel> Children { get; } = new();

    public SpecItemViewModel() { }

    public SpecItemViewModel(SpecItem item)
    {
        _name      = item.Name;
        _value     = item.Value;
        _valueKind = item.ValueKind;
        foreach (var child in item.Children)
            Children.Add(new SpecItemViewModel(child));
    }

    public SpecItem ToEntity()
    {
        var item = new SpecItem { Name = Name, Value = Value, ValueKind = ValueKind };
        foreach (var child in Children)
            item.Children.Add(child.ToEntity());
        return item;
    }
}

public class SpecInputViewModel : ViewModelBase
{
    private const string DefaultNewItemName = "새 항목";
    private readonly ISpecRepository _specRepository;
    private SpecItemViewModel? _selectedItem;

    public SpecInputViewModel(ISpecRepository specRepository)
    {
        _specRepository = specRepository;

        RootItems = new ObservableCollection<SpecItemViewModel>();

        LoadCommand = new RelayCommand(Load);
        SaveCommand = new RelayCommand(Save);
        AddRootItemCommand = new RelayCommand(AddRootItem);
        AddChildItemCommand = new RelayCommand(AddChildItem, () => SelectedItem != null);
        RemoveItemCommand = new RelayCommand(RemoveSelectedItem, () => SelectedItem != null);

        Load();
    }

    public ObservableCollection<SpecItemViewModel> RootItems { get; }

    public SpecItemViewModel? SelectedItem
    {
        get => _selectedItem;
        set
        {
            if (SetField(ref _selectedItem, value))
                System.Windows.Input.CommandManager.InvalidateRequerySuggested();
        }
    }

    public ICommand LoadCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand AddRootItemCommand { get; }
    public ICommand AddChildItemCommand { get; }
    public ICommand RemoveItemCommand { get; }

    private void Load()
    {
        var data = _specRepository.Load();
        RootItems.Clear();
        foreach (var item in data.Items)
            RootItems.Add(new SpecItemViewModel(item));
    }

    private void Save()
    {
        var data = new SpecData();
        foreach (var vm in RootItems)
            data.Items.Add(vm.ToEntity());
        _specRepository.Save(data);
        MessageBox.Show("스펙이 저장되었습니다.", "저장 완료", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void AddRootItem()
    {
        RootItems.Add(new SpecItemViewModel { Name = DefaultNewItemName });
    }

    private void AddChildItem()
    {
        if (SelectedItem == null) return;
        SelectedItem.Children.Add(new SpecItemViewModel { Name = DefaultNewItemName });
    }

    private void RemoveSelectedItem()
    {
        if (SelectedItem == null) return;

        TryRemoveFromCollection(RootItems, SelectedItem);
        SelectedItem = null;
    }

    private static bool TryRemoveFromCollection(ObservableCollection<SpecItemViewModel> collection, SpecItemViewModel target)
    {
        if (collection.Remove(target)) return true;
        foreach (var item in collection)
        {
            if (TryRemoveFromCollection(item.Children, target))
                return true;
        }
        return false;
    }
}
