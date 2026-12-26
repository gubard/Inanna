namespace Inanna.Generator;

[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
public sealed class ViewPair : Attribute
{
    public ViewPair(Type view, Type viewModel)
    {
        View = view;
        ViewModel = viewModel;
    }

    public Type View { get; }
    public Type ViewModel { get; }
}
