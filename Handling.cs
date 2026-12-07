using System;
using Microsoft.VisualBasic;
using SimpleSharpBLE;

class Battery
{
    public int Device = 0;
    static void Main()
    {
        var BLE = new Battery();
        var counter = new Battery();
        bool Tof = true;
        const string batteryServiceUuid = "0000180f-0000-1000-8000-00805f9b34fb";
        const string batteryLevelUuid = "00002a19-0000-1000-8000-00805f9b34fb";
        
        var adapters = Adapter.GetAdapters();
        while (Tof)
        {
            counter.Device = 0;
            using var adapter = adapters[0];
            Console.WriteLine("searching for your device");
            adapter.ScanFor(TimeSpan.FromSeconds(2));
            var peripherals = adapter.ScanGetResults();
            

            while (Tof)
            {
                foreach ( var device in peripherals)
                {
                    if (device.Address == "26:06:22:b6:78:7e")
                    {
                        Console.WriteLine($"found your device {device.Identifier}");
                        Tof = false;
                        break;
                    }
                    else
                    {
                        counter.Device ++;
                        if (counter.Device > 70)
                        {
                            Console.WriteLine("deivce wasnt found scanning again in 5 seconds");
                            
                        }
                    }
                }
            }
        }

        using var target = peripherals[counter.Device];
    }
}