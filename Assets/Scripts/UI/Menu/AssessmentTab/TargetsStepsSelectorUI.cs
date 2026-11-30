namespace Assessment
{
    public class TargetsCountSelectorUI : CounterSelectorUI
    {
        protected override int Min => 1;
        protected override int Max => 4;
        protected override int Step => 1;
    }
}
