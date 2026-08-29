using System;
using GTA;
using GTA.Native;

public class GTA5E_EmergencyRadio : Script
{
    // Классы машин, для которых включаем обычное радио
    // 18 = Emergency (police, ambulance, firetruk и т.д.)
    // 17 = Service (некоторые служебные)
    private static readonly VehicleClass[] AllowedClasses =
    {
        VehicleClass.Emergency,
        VehicleClass.Service
    };

    // Хэш натива SET_VEH_HAS_NORMAL_RADIO (он же _SET_VEH_HAS_RADIO_OVERRIDE)
    private const Hash SET_VEH_HAS_NORMAL_RADIO = (Hash)0x3E45765F3FBB582F;

    public GTA5E_EmergencyRadio()
    {
        Tick += OnTick;
        Interval = 0; // каждый кадр
    }

    private void OnTick(object sender, EventArgs e)
    {
        Ped player = Game.Player.Character;
        if (player == null || !player.Exists() || !player.IsInVehicle())
            return;

        Vehicle veh = player.CurrentVehicle;
        if (veh == null || !veh.Exists())
            return;

        // Проверяем, служебный ли транспорт
        if (!IsEmergencyOrService(veh))
            return;

        try
        {
            // Разрешаем обычное радио (главный трюк)
            Function.Call(SET_VEH_HAS_NORMAL_RADIO, veh.Handle);

            // Принудительно включаем радио
            Function.Call(Hash.SET_VEHICLE_RADIO_ENABLED, veh.Handle, true);

            // На всякий случай — форсируем радио в этом кадре
            Function.Call((Hash)0xC1805D05E6D4FE10, veh.Handle); // SET_VEH_FORCED_RADIO_THIS_FRAME
        }
        catch
        {
            // игнорируем ошибки нативов
        }
    }

    private bool IsEmergencyOrService(Vehicle veh)
    {
        try
        {
            VehicleClass cls = veh.ClassType;
            for (int i = 0; i < AllowedClasses.Length; i++)
            {
                if (cls == AllowedClasses[i])
                    return true;
            }

            // Дополнительная проверка по флагу модели (на случай кастомных машин)
            if (veh.Model.IsEmergencyVehicle)
                return true;
        }
        catch { }

        return false;
    }
}