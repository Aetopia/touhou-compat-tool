using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;
using Touhou.Compat.Tool.Frontend.Dialogs.Metadata;
using Touhou.Compat.Tool.Games;
using static System.Windows.Forms.DialogResult;
using static Touhou.Compat.Tool.Games.Game;

namespace Touhou.Compat.Tool.Frontend;

sealed partial class MainView : Grid
{
    const string Description = "Select where to search for Touhou games.";

    readonly ItemsControl _items = new();

    readonly Button _search = new()
    {
        Margin = new(4),
        Content = "Search"
    };

    readonly UniformGrid _patches = new()
    {
        Columns = 2,
        Margin = new(4)
    };

    readonly Button _install = new()
    {
        Content = "Install",
        Margin = new(0, 0, 2, 0)
    };

    readonly Button _uninstall = new()
    {
        Content = "Uninstall",
        Margin = new(2, 0, 0, 0)
    };

    readonly System.Windows.Forms.IWin32Window _window;

    readonly System.Windows.Forms.FolderBrowserDialog _dialog = new()
    {
        Description = Description,
        ShowNewFolderButton = false,
    };

    internal MainView(System.Windows.Forms.IWin32Window window)
    {
        _window = window;

        _patches.Children.Add(_install);
        _patches.Children.Add(_uninstall);

        RowDefinitions.Add(new() { Height = GridLength.Auto });
        RowDefinitions.Add(new());
        RowDefinitions.Add(new() { Height = GridLength.Auto });

        ScrollViewer viewer = new()
        {
            Content = _items,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto
        };

        SetRow(_search, 0);
        SetColumn(_search, 0);

        SetRow(viewer, 1);
        SetColumn(viewer, 0);

        SetRow(_patches, 2);
        SetColumn(_patches, 0);

        Children.Add(viewer);
        Children.Add(_search);
        Children.Add(_patches);

        _search.Click += OnSearch;
        _install.Click += OnInstall;
        _uninstall.Click += OnUninstall;
    }

    void OnSearch(Game game) => Dispatcher.Invoke(() =>
    {
        _items.Items.Add(new GameView(game, _items));
    }, DispatcherPriority.Background);

    async Task ProcessAsync(Func<GameView, Task> callback)
    {
        List<Task> tasks = [with(_items.Items.Count)];

        foreach (var view in _items.Items.Cast<GameView>())
        {
            tasks.Add(callback(view));
            await Dispatcher.Yield();
        }

        await Task.WhenAll(tasks);
    }

    async void OnUninstall(object sender, object args)
    {
        IsEnabled = false;
        try
        {
            if (UninstallDialog._.Show())
            {
                await ProcessAsync(_ => _.UninstallAsync());
                SuccessDialog._.Show();
            }
        }
        finally { IsEnabled = true; }
    }

    async void OnInstall(object sender, object args)
    {
        IsEnabled = false;
        try
        {
            if (InstallDialog._.Show())
            {
                await ProcessAsync(_ => _.InstallAsync());
                SuccessDialog._.Show();
            }
        }
        finally { IsEnabled = true; }
    }

    async void OnSearch(object sender, object args)
    {
        IsEnabled = false;
        try
        {
            if (_dialog.ShowDialog(_window) is OK)
            {
                _items.Items.Clear();
                await SearchAsync(_dialog.SelectedPath, OnSearch);
            }
        }
        finally
        {
            _dialog.Reset();

            _dialog.Description = Description;
            _dialog.ShowNewFolderButton = false;

            IsEnabled = true;
        }
    }
}