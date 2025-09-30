using System.Management;

class GamepadDisabler
{
    static void Main()
    {
        Console.WriteLine("=== Список HID устройств ===\n");
        ListDevices();
        
        Console.WriteLine("\n1 - Отключить геймпад");
        Console.WriteLine("2 - Включить геймпад");
        Console.Write("\nВыбери: ");
        
        string choice = Console.ReadLine();
        
        if (choice == "1")
        {
            DisableDevice();
        }
        else if (choice == "2")
        {
            EnableDevice();
        }
        
        Console.WriteLine("\nГотово! Нажми Enter...");
        Console.ReadLine();
    }

    static void ListDevices()
    {
        try
        {
            ManagementObjectSearcher searcher = new ManagementObjectSearcher(
                "SELECT * FROM Win32_PnPEntity WHERE PNPClass='HIDClass'"
            );

            foreach (ManagementObject device in searcher.Get())
            {
                string name = device["Name"]?.ToString() ?? "Unknown";
                string deviceId = device["DeviceID"]?.ToString() ?? "";
                string status = device["Status"]?.ToString() ?? "";
                
                Console.WriteLine($"Имя: {name}");
                Console.WriteLine($"ID: {deviceId}");
                Console.WriteLine($"Статус: {status}");
                Console.WriteLine("---");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    static void DisableDevice()
    {
        try
        {
            ManagementObjectSearcher searcher = new ManagementObjectSearcher(
                "SELECT * FROM Win32_PnPEntity WHERE PNPClass='HIDClass' OR DeviceID LIKE '%VID_045E%'"
            );

            foreach (ManagementObject device in searcher.Get())
            {
                string name = device["Name"]?.ToString() ?? "";
                string deviceId = device["DeviceID"]?.ToString() ?? "";
                string configManagerErrorCode = device["ConfigManagerErrorCode"]?.ToString() ?? "";
                
                // Пропускаем виртуальные устройства AMD и уже отключённые
                if (name.Contains("AMD") || name.Contains("Emulation"))
                {
                    continue;
                }
                
                // Ищем Xbox устройства по VID (045E = Microsoft)
                if (deviceId.Contains("VID_045E") || name.ToLower().Contains("xbox") || name.ToLower().Contains("wireless"))
                {
                    Console.WriteLine($"\nНайдено: {name}");
                    Console.WriteLine($"DeviceID: {deviceId}");
                    
                    // Вызываем метод Disable
                    ManagementBaseObject outParams = device.InvokeMethod("Disable", null, null);
                    
                    if (outParams != null)
                    {
                        uint returnValue = (uint)outParams["ReturnValue"];
                        if (returnValue == 0)
                        {
                            Console.WriteLine("✓ Успешно отключено!");
                        }
                        else
                        {
                            Console.WriteLine($"✗ Ошибка: код {returnValue}");
                            if (returnValue == 5)
                                Console.WriteLine("  (Нет прав доступа - запусти от администратора)");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
            Console.WriteLine("\nЗапусти программу от имени администратора!");
        }
    }

    static void EnableDevice()
    {
        try
        {
            ManagementObjectSearcher searcher = new ManagementObjectSearcher(
                "SELECT * FROM Win32_PnPEntity WHERE PNPClass='HIDClass' OR DeviceID LIKE '%VID_045E%'"
            );

            foreach (ManagementObject device in searcher.Get())
            {
                string name = device["Name"]?.ToString() ?? "";
                string deviceId = device["DeviceID"]?.ToString() ?? "";
                
                // Пропускаем виртуальные устройства AMD
                if (name.Contains("AMD") || name.Contains("Emulation"))
                {
                    continue;
                }
                
                // Ищем Xbox устройства
                if (deviceId.Contains("VID_045E") || name.ToLower().Contains("xbox") || name.ToLower().Contains("wireless"))
                {
                    Console.WriteLine($"\nНайдено: {name}");
                    
                    // Вызываем метод Enable
                    ManagementBaseObject outParams = device.InvokeMethod("Enable", null, null);
                    
                    if (outParams != null)
                    {
                        uint returnValue = (uint)outParams["ReturnValue"];
                        if (returnValue == 0)
                        {
                            Console.WriteLine("✓ Успешно включено!");
                        }
                        else
                        {
                            Console.WriteLine($"✗ Ошибка: код {returnValue}");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}