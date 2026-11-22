public abstract class BaseSerializer : ISerializer
{
    protected string GetMessageCode(string _topic, string _sub = "")
    {
        string code = "T" + _topic;
        if (_sub != "")
        {
            code += "," + _sub;
        }
        return code + ":";
    }

    public abstract string Serialize();
}
