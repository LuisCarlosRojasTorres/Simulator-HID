using SharpDX.DirectInput;

namespace DummyTests
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Initialize DirectInput
                var directInput = new DirectInput();

                // Find a Joystick/Gamepad
                var joystickGuid = Guid.Empty;

                foreach (var deviceInstance in directInput.GetDevices(DeviceType.Gamepad, DeviceEnumerationFlags.AllDevices))
                    joystickGuid = deviceInstance.InstanceGuid;

                // If no Gamepad found, look for a Joystick
                if (joystickGuid == Guid.Empty)
                {
                    foreach (var deviceInstance in directInput.GetDevices(DeviceType.Joystick, DeviceEnumerationFlags.AllDevices))
                        joystickGuid = deviceInstance.InstanceGuid;
                }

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
