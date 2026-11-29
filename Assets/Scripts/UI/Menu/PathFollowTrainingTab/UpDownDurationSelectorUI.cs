namespace PathFollowTraining
{
    public class UpDownDurationSelectorUI : CounterSelectorUI
    {
        protected override int Min => 1;
        protected override int Max => 10;
        protected override int Step => 1;
    }
}
