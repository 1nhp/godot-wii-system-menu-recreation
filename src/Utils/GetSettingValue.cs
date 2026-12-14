using System.Reflection;
using Core.Autoloads;
namespace Utils;

public static class GetSettingValue
{
    public static T Get<T>(string setting)
    {
        var settings = Globals.Savedata;

        var property = typeof(AppSaveData).GetProperty(
            setting,
            BindingFlags.Public | BindingFlags.Instance
        );

        return (T)property.GetValue(settings);
    }
}
