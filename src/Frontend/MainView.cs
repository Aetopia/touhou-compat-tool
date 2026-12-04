using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Windows.Threading;
using Touhou.Compat.Tool.Frontend.Dialogs.Metadata;
using Touhou.Compat.Tool.Games;
using Windows.Win32.Foundation;
using Windows.Win32.UI.Shell;
using static System.Runtime.InteropServices.Marshal;
using static System.Windows.Forms.DialogResult;
using static System.Windows.Window;
using static Touhou.Compat.Tool.Games.Game;
using static Windows.Win32.UI.Shell.FILEOPENDIALOGOPTIONS;
using static Windows.Win32.UI.Shell.SIGDN;

namespace Touhou.Compat.Tool.Frontend;

sealed partial class MainView : Grid
{
    const string Description = "Select where to search for Touhou games.";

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

    readonly ItemsControl _items = new();
    readonly IFileDialog _dialog = (IFileDialog)new FileOpenDialog();

    internal MainView()
    {
        _dialog.SetOptions(FOS_PICKFOLDERS | FOS_DONTADDTORECENT);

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
        IsEnabled = false; try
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
        IsEnabled = false; try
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
        IsEnabled = false; try
        {
            string path;

            unsafe
            {
                PWSTR name = null; try
                {
                    var window = GetWindow(this);
                    WindowInteropHelper helper = new(window);

                    _dialog.Show(new(helper.EnsureHandle()));
                    _dialog.GetResult(out var item);

                    item.GetDisplayName(SIGDN_FILESYSPATH, &name);
                    path = new(name);
                }
                catch { return; }
                finally { FreeCoTaskMem((nint)name.Value); }
            }

            await SearchAsync(path, OnSearch);
        }
        finally { IsEnabled = true; }
    }
}