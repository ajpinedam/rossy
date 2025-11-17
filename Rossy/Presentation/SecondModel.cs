namespace Rossy.Presentation;

public partial record SecondModel(Entity Entity)
{

    public IState<bool> IsInViewMode => State<bool>.Value(this, () => false);
    public IFeed<bool> IsInEditMode => IsInViewMode.Select(b => !b);

    public IState<string> Name => State<string>.Value(this, () => Entity.Name);

    public IState<string> Description => State<string>.Value(this, () => string.Empty);

    public IState<string> ImageUrl => State<string>.Value(this, () => "https://avatars.githubusercontent.com/u/52228309");

    public async Task ToggleEditMode()
    {
        await IsInViewMode.UpdateAsync( t => !t);
    }
}
