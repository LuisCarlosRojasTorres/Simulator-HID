namespace Example_HID;

using HidSharp;
/*
 * Human Interface Devices (HID)
 * https://learn.microsoft.com/en-us/windows-hardware/drivers/ddi/_hid/
 * Develop Windows device drivers for Human Interface Devices (HID)
 * https://learn.microsoft.com/en-us/windows-hardware/drivers/hid/
 * Human Interface Devices Reference
 * https://learn.microsoft.com/en-us/windows/win32/api/_hid/
 */

using System;


internal class Program
{
    // Replace with your joystick's VID and PID
    const int VendorId = 0x045E; // Example VID
    const int ProductId = 0x028E; // Example PID


    static byte[] _lastReport;

    static void Main()
    {
        try
        {
            var deviceList = DeviceList.Local;
            var hidDevices = deviceList.GetHidDevices().ToList();

            if (!hidDevices.Any())
            {
                Console.WriteLine("No HID devices found.");
                return;
            }

            Console.WriteLine("Available HID devices:");
            foreach (var dev in hidDevices)
            {
                Console.WriteLine($"VID: {dev.VendorID:X4}, PID: {dev.ProductID:X4}, Product: {dev.ProductName}");
            }

            // Try to find a joystick/gamepad
            var joystick = hidDevices.FirstOrDefault(d =>
                !string.IsNullOrEmpty(d.ProductName) &&
                (d.ProductName.ToLower().Contains("joystick") ||
                 d.ProductName.ToLower().Contains("game") ||
                 d.ProductName.ToLower().Contains("controller")));

            if (joystick == null)
            {
                Console.WriteLine("No joystick/gamepad found.");
                return;
            }

            Console.WriteLine($"\nOpening: {joystick.ProductName} (VID: {joystick.VendorID:X4}, PID: {joystick.ProductID:X4})");

            if (joystick.TryOpen(out var stream))
            {
                var buffer = new byte[joystick.GetMaxInputReportLength()];
                Console.WriteLine("Move joystick or press buttons to detect layout. Press Ctrl+C to exit.\n");

                while (true)
                {
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead > 0)
                    {
                        if (_lastReport == null)
                        {
                            _lastReport = new byte[bytesRead];
                            Array.Copy(buffer, _lastReport, bytesRead);
                            continue;
                        }

                        bool anyChange = false;
                        for (int i = 0; i < bytesRead; i++)
                        {
                            if (buffer[i] != _lastReport[i])
                            {
                                anyChange = true;
                                Console.WriteLine($"Byte[{i}] changed: {_lastReport[i]:X2} -> {buffer[i]:X2}");
                            }
                        }

                        if (anyChange)
                        {
                            Console.Write("Full Report: ");
                            for (int i = 0; i < bytesRead; i++)
                            {
                                Console.Write($"{buffer[i]:X2} ");
                            }
                            Console.WriteLine("\n" + new string('-', 40));
                        }

                        Array.Copy(buffer, _lastReport, bytesRead);
                    }
                }
            }
            else
            {
                Console.WriteLine("Failed to open joystick.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }


}