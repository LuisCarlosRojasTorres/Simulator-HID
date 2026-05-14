using SharpDX.DirectInput;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace DummyTests
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int deviceTypeValue = 17;
            DeviceType deviceSelected;
            ClientOptions clientOptions;
            try
            {
                Console.WriteLine("USB device interface by TWP (Powered with SharpDX)");
                Console.WriteLine("--------------------------------------------------");

                Console.WriteLine("List of compatible devices:");

                List<DeviceType> listOfStatus = new List<DeviceType>((DeviceType[])Enum.GetValues(typeof(DeviceType)));
                List<int> listOfValues = new List<int>((int[])Enum.GetValues(typeof(DeviceType)));

                for (int i= 0; i < listOfStatus.Count();i++)
                {
                    Console.WriteLine(   "> Value: " + listOfValues[i] + ", Device: " + listOfStatus[i]);
                }

                Console.WriteLine();
                Console.WriteLine("Reading application data...");

                using (StreamReader file = File.OpenText(Path.Combine("ApplicationData.json")))
                {
                    clientOptions = JsonSerializer.Deserialize<ClientOptions>(file.ReadToEnd())!;
                    deviceTypeValue = clientOptions!.DeviceType;
                    string nome = Enum.GetName(typeof(DeviceType), deviceTypeValue);
                    Console.WriteLine($"> Device was set as: {nome}");
                    deviceSelected = (DeviceType)deviceTypeValue;
                }

                // Initialize DirectInput
                var directInput = new DirectInput();

                // Find a Joystick/Gamepad
                var joystickGuid = Guid.Empty;


                foreach (var deviceInstance in directInput.GetDevices(deviceSelected, DeviceEnumerationFlags.AllDevices))
                    joystickGuid = deviceInstance.InstanceGuid;

                // If no Gamepad found, look for a Joystick
                /*
                if (joystickGuid == Guid.Empty)
                {
                    foreach (var deviceInstance in directInput.GetDevices(DeviceType.Joystick, DeviceEnumerationFlags.AllDevices))
                        joystickGuid = deviceInstance.InstanceGuid;
                }
                */

                if (joystickGuid == Guid.Empty)
                {
                    Console.WriteLine("No joystick/gamepad found.");
                    return;
                }

                Console.WriteLine($"Found Joystick/Gamepad with GUID: {joystickGuid}");

                // Create the joystick device
                var joystick = new Joystick(directInput, joystickGuid);

                // Set BufferSize for buffered data
                joystick.Properties.BufferSize = 128;

                // Acquire the joystick
                joystick.Acquire();

                Console.WriteLine("Reading joystick input... Press Ctrl+C to exit.");

                while (true)
                {
                    // Poll the device
                    joystick.Poll();
                    var datas = joystick.GetBufferedData();

                    foreach (var state in datas)
                    {
                        Console.WriteLine($"Offset: {state.Offset}, Value: {state.Value}");
                    }

                    // Small delay to avoid CPU overuse
                    System.Threading.Thread.Sleep(50);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
