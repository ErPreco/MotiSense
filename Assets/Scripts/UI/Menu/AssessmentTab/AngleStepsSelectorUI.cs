namespace Assessment
{
    public class TargetsCountSelectorUI : CounterSelectorUI
    {
        protected override int Min => 2;
        protected override int Max => 10;
        protected override int Step => 1;
    }
}
