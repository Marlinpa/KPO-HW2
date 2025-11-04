namespace lib_bigHW1.Menu
{
    public interface IMenuAction
    {
        string Name { get; }
        void Execute();
    }
}