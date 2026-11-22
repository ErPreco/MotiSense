public class IMUExtensionCalibration : BaseSerializer
{
    public override string Serialize()
    {
        return GetMessageCode("S", "IMUEC");
    }
}
