using Gaia.Models;

namespace Inanna.Models;

public class NamedViewModel : Named<ViewModelBase>
{
    public NamedViewModel(string name, ViewModelBase value)
        : base(name, value) { }
}
