namespace VBK.State;

public class AppState
{
    public bool IsBusy { get; private set; }

    public event Action? OnChange;

    public void SetBusy(bool value)
    {
        if (IsBusy == value)
        {
            return;
        }

        IsBusy = value;
        OnChange?.Invoke();
    }
}
