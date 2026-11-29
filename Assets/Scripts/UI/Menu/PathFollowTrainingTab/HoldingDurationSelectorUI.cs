namespace PathFollowTraining
{
    public class HoldingDurationSelectorUI : CounterSelectorUI
    {
        protected override int Min => 1;
        protected override int Max => 10;
        protected override int Step => 1;
    }
}
