using System.Configuration;
using System.Data;
using System.Reflection;
using System.Windows;

namespace LogixTagger;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        
        ForceStandardMenuAlignment();
        SystemParameters.StaticPropertyChanged += (sender, args) =>
        {
            if (args.PropertyName == nameof(SystemParameters.IsMenuDropRightAligned))
            {
                ForceStandardMenuAlignment();
            }
        };
    }
    private void ForceStandardMenuAlignment()
    {
        bool alignment = SystemParameters.MenuDropAlignment;
        if (alignment != false)
        {
            var field = typeof(SystemParameters).GetField(
                "_menuDropAlignment",
                 BindingFlags.NonPublic | BindingFlags.Static);  
            if (field != null)
            {
                field.SetValue(null, false);
            }
        }
    }
}

