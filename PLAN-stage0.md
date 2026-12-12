# PLAN-stage0

Stage 0 is the window shell only. You write the C#. The agent names files, explains controls, reviews what you wrote, and gives the next hint.

XAML split:

- You write the C#: models, view models, commands, and code-behind.
- The agent may add or edit XAML elements only when you ask, and only for the elements you name.
- The agent suggests the next layout, and rewrites the window only after you confirm.
- If a XAML binding needs a C# property or command, the agent may put the binding in the markup. You still create the C# member it points at.
- Review and hints stay available for both XAML and C#.

Run the app after each numbered step:

```powershell
dotnet run
```

Close the window to stop it.

## What already exists

- [MainWindow.xaml](MainWindow.xaml) is an empty window. Layout work starts here.
- [MainWindow.xaml.cs](MainWindow.xaml.cs) is the code-behind. By the end of Stage 0 it should only create the view model and set `DataContext`.
- [App.xaml](App.xaml) starts the app with `StartupUri="MainWindow.xaml"`. Leave that alone unless a later step says otherwise.
- [LogixTagger.csproj](LogixTagger.csproj) already targets `net8.0-windows` and publishes as one executable. Do not change packages, runtime, or publish settings for Stage 0. New `.cs` files are picked up automatically.

The current window is 800 by 450. That is too small for three panes. When you start the shell, set a larger `Width` and `Height`, and set `MinWidth` and `MinHeight` so the panes cannot be crushed.

## Target shell

Top to bottom:

1. Menu
2. Toolbar
3. The pane area, which fills the remaining space
4. Status bar

The pane area, left to right:

1. Left tree
2. A splitter
3. Centre tabs, each tab holding a grid
4. A second splitter
5. Right properties pane

Behavior for Stage 0:

- Double-click a tree item to open that object type as a centre tab.
- If that tab is already open, activate it instead of opening a second copy.
- Several tabs may be open. A tab can be closed.
- Selecting a grid row fills the right pane with that row's properties.
- The right pane can be hidden and shown. When it is hidden, the centre uses the freed space.
- The status bar shows a short message, and that message changes when the selection changes.

## Files you will create

Create the C# files yourself. Do not ask the agent to generate C#. The agent may edit [MainWindow.xaml](MainWindow.xaml) only under the XAML split above.

Models:

- `Models/TreeNode.cs` holds a display name, a key for the object type, and optional child nodes.
- `Models/GridRow.cs` holds a few placeholder fields the grid can show, plus the property list for the right pane.
- `Models/PropertyItem.cs` holds a property name and a property value.

View models:

- `ViewModels/ViewModelBase.cs` implements `INotifyPropertyChanged` and nothing else.
- `ViewModels/RelayCommand.cs` implements `ICommand` so menu items and toolbar buttons can bind to the same actions.
- `ViewModels/WorkspaceTabViewModel.cs` holds the tab title, the rows for that tab, the selected row, and a close command.
- `ViewModels/MainWindowViewModel.cs` holds the tree items, open tabs, selected tab, whether the properties pane is visible, the status text, and the commands for Exit, toggle properties, and open tab.

You edit [MainWindow.xaml.cs](MainWindow.xaml.cs) for the view model hookup. [MainWindow.xaml](MainWindow.xaml) holds the shell and the bindings. You may edit that XAML yourself, or ask the agent to change named elements after you confirm the layout.

## Controls to look up

Look these up in the WPF docs as you reach them. The agent can explain a property if you ask. It suggests the next layout, and it changes the window XAML only after you confirm.

- `DockPanel` for the outer shell. Dock children to the top or bottom. The last child fills the leftover space, so put the pane grid last.
- `Menu`, `MenuItem`, and `Separator`.
- `ToolBarTray` and `ToolBar`. Put buttons on the toolbar.
- `StatusBar` and `StatusBarItem`. A `TextBlock` is enough for the message.
- `Grid` with `ColumnDefinition` widths. Use a fixed or auto width for splitters, and star widths for the panes that should share leftover space.
- `GridSplitter`. Set `ResizeDirection`, `HorizontalAlignment`, and a narrow width so the drag handle is visible.
- `TreeView` and `TreeViewItem`. For binding, use `ItemsSource` and a `HierarchicalDataTemplate` if you add child nodes. A flat list of types is enough for Stage 0.
- `TabControl` and `TabItem`. Bind `ItemsSource` to the open tabs and `SelectedItem` to the selected tab. Use an item template for the tab body.
- `DataGrid`. Turn off auto-generated columns and define the placeholder columns yourself. Bind `ItemsSource` to the tab rows and `SelectedItem` to the selected row.
- A simple properties list can be an `ItemsControl` or a `ListBox` of name and value. WPF has no built-in property grid. Stage 0 does not need one.

Menu headers can include an access key with an underscore, so Alt opens them. Look up `MenuItem.Header` and `InputGestureText` if you want Ctrl+ shortcuts later. Exit is enough for Stage 0.

## MVVM rules for this stage

- The view model owns the data and the commands. The window displays them.
- Raise `PropertyChanged` when a bound value changes, including status text, the selected tab, the selected row, and whether the properties pane is visible.
- Put placeholder lists in the main view model constructor. The lists should be obviously fake.
- Menu items and toolbar buttons bind `Command` to the same command objects. Do not write a separate click handler for each button.
- Exit can close the window from the view model only if you give the view model a way to do that. A common simple approach is a callback or an event the window subscribes to once, in the constructor, after creating the view model. Keep that as the one window-level action.
- Tree double-click is awkward in pure binding. Prefer an `EventSetter` or a small attached behavior that calls the open-tab command. If that blocks you, a single code-behind handler is an acceptable fallback. Ask for guidance before choosing the fallback.

## Build order

Do the steps in order. Stop after each step, run the app, and confirm the check before moving on.

### 1. Menu and status bar

In [MainWindow.xaml](MainWindow.xaml), replace the empty `Grid` with a `DockPanel`.

- Dock a `Menu` to the top. Add File, View, and Help. File needs Exit. View needs an item that will later toggle the properties pane. Help can be a placeholder item.
- Dock a `StatusBar` to the bottom. Put a `TextBlock` in it with a fixed message such as Ready.
- Increase the window size and set minimum sizes.

Check: the window resizes, the menu stays at the top, and the status bar stays at the bottom.

### 2. Toolbar

Add a `ToolBarTray` docked to the top, after the menu and before the pane area. Add one or two toolbar buttons. They do not need to do anything yet.

Check: menu, toolbar, and status bar all stay visible when the window is resized.

### 3. Left and centre columns

Fill the leftover space with a `Grid`. Give it three columns:

- left pane
- a narrow splitter column
- centre pane, which takes the remaining width

Put a `GridSplitter` in the splitter column.

Check: dragging the splitter changes the left column width, and the centre takes the rest.

### 4. Tree, tabs, and one grid

Put a `TreeView` in the left column. Add a few placeholder items by hand for this visual step. Names such as Controllers, Programs, and Tags are only examples.

Put a `TabControl` in the centre. Add one placeholder tab. Inside that tab, add a `DataGrid` with a few columns, such as Name, Type, and Value, and a couple of hand-entered rows if the grid allows it. If hand-entering rows in XAML feels awkward, leave the grid empty until the view model step. The point of this step is the layout.

Check: the tree is on the left, the tab and grid are in the centre, and the splitter still resizes them.

### 5. Right properties pane

Add two more columns: a splitter, then the properties pane.

- Give the properties pane a starting width.
- Put a heading and an empty list control in it.
- The View menu item can stay unwired until the view model step. For this step, you may temporarily collapse the column by editing the width, run the app, then restore it.

Check: the properties pane sits on the right, its splitter resizes it, and the centre still takes leftover space.

When the pane is hidden later, both its column and its splitter column need to collapse. Otherwise a gap remains. Plan for that when you bind visibility.

### 6. Models, commands, and bindings

Create the model and view model files listed above.

On [MainWindow.xaml.cs](MainWindow.xaml.cs), remove unused template usings if you want a clean file. Create the main view model and assign it to `DataContext`.

Then bind:

- the tree to the placeholder tree items
- the tab control to the open tabs
- each tab's grid to that tab's rows
- the properties list to the selected row's properties
- status text to the status property
- Exit, toggle properties, and tab close to commands

Open-tab behavior:

- double-clicking a tree item adds a tab for that type, or selects the tab if it is already open
- the new tab gets its own placeholder rows
- closing a tab removes it from the open-tab list

Properties-pane behavior:

- the View menu item and a toolbar button toggle visibility
- when the pane is hidden, its columns collapse and the centre expands
- selecting a grid row updates the properties list

Check: each item in the Stage 0 done list below.

### 7. Status bar text

Update the status message when the selected tab changes and when the selected grid row changes. A useful message names the tab and the selected row. When nothing is selected, show Ready.

Check: the status bar text changes as you switch tabs and select rows.

## Placeholder data

Use fake content until real PLC objects exist. Each tree item is an object type. Opening it shows a small grid for that type. Each row can expose the same fields as properties in the right pane. Keep the fake data inside the view model, not scattered through the XAML, once step 6 starts. Steps 4 and 5 may use temporary XAML items so you can see the layout.

## Stage 0 is done when

- Menu, toolbar, and status bar are visible and stay put while the window is resized.
- The left tree and centre tabs can be resized with the splitter.
- Double-clicking a tree item opens a tab, and doing it again activates the existing tab.
- The centre can show more than one tab, and a tab can be closed.
- Selecting a grid row fills the right pane.
- The right pane can be hidden and shown, and the centre uses the freed space.
- The status bar changes when the selection changes.
- No PLC reads, Excel export, or real object-browser behavior has been added.

## Out of scope

Saving the layout, docking libraries, icons, themes, real tag data, `libplctag` calls, and ClosedXML. Those come after the shell works.

## How to ask for help

Ask for one of these:

- which file to edit next
- what a control or property is for
- a review of a file you wrote
- why a binding or layout check failed
- a suggested next layout
- a XAML change, after you confirm the layout

If you want the next hint only, say so. The agent should not write C# for you, and it should not rewrite the window until you confirm.
