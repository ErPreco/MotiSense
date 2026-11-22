public class IMUBendingCalibration : BaseSerializer
{
    public override string Serialize()
    {
        return GetMessageCode("S", "IMUBC");
    }
}
