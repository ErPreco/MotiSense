using System;
using System.Globalization;
using System.IO.Ports;
using System.Text.RegularExpressions;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public partial class Teensy : MonoBehaviour
{
    [AutoStaticsCleanup]
    public static int ANALOG_WRITE_RES { get; private set; }

    public event EventHandler<OnIMUChangedEventArgs> OnIMUChanged;
    public class OnIMUChangedEventArgs : EventArgs
    {
        public float Value;
    }
    public event EventHandler OnBendedPoseCalibrated;
    public event EventHandler OnExtendedPoseCalibrated;
    public event EventHandler OnInvalidExtendedPoseCalibration;

    [SerializeField]
    private string portName;

    private SerialPort port;
    private readonly Regex protocolRegex = new(@"^(?<dest>[TU])(?<topic>[A-Z])(?:,(?<sub>[A-Z0-9]+))?:(?:(?<num>-?\d+(?:\.\d+)?)|(?<str>.*))$");

    void Start()
    {
        // Teensy uses the maximum baud rate available by the USB connection, so any value will be ignored.
        port = new SerialPort(portName, 9600)
        {
            // The Teensy’s Serial only counts as connected when the PC asserts the DTR line.
            // Since Unity does not do that by default, with "while (!Serial)" in the sketch setup,
            // Teensy would wait forever.
            DtrEnable = true,
            ReadTimeout = 100
        };

        try
        {
            port.Open();
        }
        catch (Exception e)
        {
            Debug.LogWarning("Error while opening serial communication: " + e);
        }
    }

    void Update()
    {
        if (port == null || !port.IsOpen) return;

        try
        {
            // Reads bytes from the port's receive buffer.
            while (port.BytesToRead > 0)
            {
                string line = port.ReadLine();
                ParseLine(line);
            }
        }
        catch (Exception)
        {
            // Either timeout expired (port.ReadLine() has waited port.ReadTimeout ms)
            // or half line has been received (e.g. "12" instead of "1234").
        }
    }

    public void Send(ISerializer _serializer)
    {
        if (port == null || !port.IsOpen)
        {
            Debug.LogWarning("Error while sending a serial message: port not initialized or not open");
            return;
        }

        port.WriteLine(_serializer.Serialize());
    }

    private void ParseLine(string _line)
    {
        Match match = protocolRegex.Match(_line.Trim());
        if (!match.Success) return;

        string dest = match.Groups["dest"].Value;
        if (dest != "U") return;

        string topic = match.Groups["topic"].Value;
        string sub = match.Groups["sub"].Success ? match.Groups["sub"].Value : null;
        float numValue = 0;
        string strValue = "";
        if (match.Groups["num"].Success)
        {
            // CultureInfo.InvariantCulture forces to expect a dot as decimal separator, as Teensy does,
            // regardless of the computer's language settings (e.g. in Italy the comma is used instead).
            numValue = float.Parse(match.Groups["num"].Value, CultureInfo.InvariantCulture);
        }
        else
        {
            strValue = match.Groups["str"].Value;
        }

        switch (topic)
        {
            // Configuration
            case "C":
                switch (sub)
                {
                    // Analog Write Resolution
                    case "AWR":
                        ANALOG_WRITE_RES = (int)numValue;
                        break;
                    default:
                        return;
                }
                break;
            // Knee
            case "K":
                switch (sub)
                {
                    // Bended pose calibrated
                    case "BPC":
                        OnBendedPoseCalibrated?.Invoke(this, EventArgs.Empty);
                        break;
                    // Extended pose calibrated
                    case "EPC":
                        OnExtendedPoseCalibrated?.Invoke(this, EventArgs.Empty);
                        break;
                    // Bending percentage
                    case "PERC":
                        OnIMUChanged?.Invoke(this, new OnIMUChangedEventArgs
                        {
                            Value = numValue
                        });
                        break;
                    default:
                        return;
                }
                break;
            // Error
            case "E":
                switch (sub)
                {
                    // Invalid message sent
                    case "IMSG":
                        Debug.LogWarning(strValue);
                        break;
                    // No IMU detected
                    case "NOIMU":
                        Debug.LogWarning(strValue);
                        break;
                    // No IMU calibration found in the EEPROM
                    case "NOIMUC":
                        Debug.LogWarning(strValue);
                        break;
                    // invalid extended pose calibration
                    case "IEPC":
                        Debug.LogWarning(strValue);
                        OnInvalidExtendedPoseCalibration?.Invoke(this, EventArgs.Empty);
                        break;
                    default:
                        return;
                }
                break;
            default:
                return;
        }
    }

    void OnDestroy()
    {
        if (port != null && port.IsOpen)
        {
            port.Close();
        }
    }
}
