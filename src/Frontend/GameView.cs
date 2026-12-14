using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Windows.Navigation;
using Touhou.Compat.Tool.Extensions;
using Touhou.Compat.Tool.Games;
using Touhou.Compat.Tool.Patches;
using Windows.Win32.Foundation;
using static System.Windows.Window;
using static Windows.Win32.PInvoke;
using static Windows.Win32.UI.WindowsAndMessaging.SHOW_WINDOW_CMD;

namespace Touhou.Compat.Tool.Frontend;

sealed class GameView : GroupBox
{
    readonly Game _game;
    readonly IList _list;

    readonly ComboBox _patches = new()
    {
        IsEnabled = false,
        Margin = new(0, 0, 2, 0)
    };

    readonly Button _options = new()
    {
        Content = "...",
        ContextMenu = new(),
        Margin = new(2, 0, 0, 0),
        Padding = new(6, 0, 6, 0)
    };

    internal GameView(Game game, IList list)
    {
        (_game, _list) = (game, list);

        Margin = new(2);
        Header = $"{game.Info.Id}";

        Grid grid = new() { Margin = new(2) };
        grid.ColumnDefinitions.Add(new());
        grid.ColumnDefinitions.Add(new() { Width = GridLength.Auto });

        List<MenuItem> properties = [];
        properties.Add(new() { Header = "Steam", IsChecked = game.Info.IsSteam });
        properties.Add(new() { Header = "Original", IsChecked = game.Info.IsOriginal });
        properties.Add(new() { Header = "Recommended", IsChecked = game.Info.IsRecommended });

        MenuItem[] location = [new()];
        location[0].Header = game.File;
        location[0].Click += OnLocation;

        MenuItem remove = new() { Header = "Remove" };
        remove.Click += OnRemove;

        grid.Children.Add(_patches);
        grid.Children.Add(_options);

        Grid.SetColumn(_patches, 0);
        Grid.SetColumn(_options, 1);

        _options.ContextMenu.Items.Add(new MenuItem()
        {
            Header = "Location",
            ItemsSource = location
        });

        _options.ContextMenu.Items.Add(new MenuItem()
        {
            Header = "Properties",
            ItemsSource = properties,
        });

        _options.Click += OnOptions;
        _options.ContextMenu.Items.Add(remove);

        _options.ContextMenu.PlacementTarget = _options;
        _options.ContextMenu.Placement = PlacementMode.MousePoint;

        Content = grid;
        Loaded += OnLoaded;
    }

    async void OnLoaded(object sender, object args)
    {
        Loaded -= OnLoaded;

        _patches.ItemsSource = await _game.PatchesAsync();
        _patches.SelectedItem = _patches.Items[0];
        
        _patches.IsEnabled = _patches.Items.Count > 1;
    }

    void OnRemove(object sender, object args)
    {
        _list.Remove(this);
    }

    void OnOptions(object sender, object args)
    {
        _options.ContextMenu.IsOpen = true;
    }

    unsafe void OnLocation(object sender, object args)
    {
        fixed (char* file = _game.Folder)
        {
            var window = GetWindow(this);
            WindowInteropHelper helper = new(window);

            HWND hwnd = new(helper.EnsureHandle());
            ShellExecute(hwnd, lpFile: file, nShowCmd: SW_SHOW);
        }
    }

    internal Task InstallAsync()
    {
        var patch = (Patch)_patches.SelectedItem;
        return _game.InstallAsync(patch);
    }

    internal Task UninstallAsync()
    {
        return _game.UninstallAsync();
    }
}