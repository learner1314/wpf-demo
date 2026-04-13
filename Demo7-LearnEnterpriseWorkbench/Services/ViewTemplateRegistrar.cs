using System.Reflection;
using System.Windows;
using System.Windows.Controls;

namespace Demo7_LearnEnterpriseWorkbench.Services;

public static class ViewTemplateRegistrar
{
    /// <summary>
    /// 按命名约定自动注册 DataTemplate：
    /// XxxViewModel -> XxxView
    /// </summary>
    public static void RegisterByConvention(ResourceDictionary resources, Assembly assembly)
    {
        Type[] allTypes = assembly.GetTypes();

        Type[] vmTypes = allTypes
            .Where(t => t.IsClass
                        && !t.IsAbstract
                        && t.Name.EndsWith("ViewModel", StringComparison.Ordinal)
                        && t.Namespace?.Contains(".Models.ViewModels", StringComparison.Ordinal) == true)
            .ToArray();

        foreach (Type vmType in vmTypes)
        {
            string viewName = vmType.Name[..^"Model".Length]; // UserCenterViewModel -> UserCenterView
            Type? viewType = allTypes.FirstOrDefault(t =>
                t.IsClass
                && !t.IsAbstract
                && t.Name.Equals(viewName, StringComparison.Ordinal)
                && typeof(UserControl).IsAssignableFrom(t));

            if (viewType is null)
            {
                continue;
            }

            DataTemplateKey key = new(vmType);
            if (resources.Contains(key))
            {
                continue;
            }

            DataTemplate template = new(vmType)
            {
                VisualTree = new FrameworkElementFactory(viewType)
            };

            resources.Add(key, template);
        }
    }
}
