namespace CorrespondenceApp.Strategies;
public static class FormatStrategyProvider
{
    public static IReadOnlyList<IFormatStrategy> GetAll() =>
        typeof(IFormatStrategy).Assembly.GetTypes()
            .Where(type => type.IsClass && !type.IsAbstract && !type.ContainsGenericParameters &&
                typeof(IFormatStrategy).IsAssignableFrom(type) &&
                type.GetConstructor(Type.EmptyTypes) != null)
            .Select(type => (IFormatStrategy)Activator.CreateInstance(type)!)
            .OrderBy(strategy => strategy.Name, StringComparer.OrdinalIgnoreCase)
            .ToArray();
}
