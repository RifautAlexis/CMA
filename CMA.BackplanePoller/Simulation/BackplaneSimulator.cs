namespace CMA.BackplanePoller.Simulation;

public class BackplaneSimulator
{
    public readonly Dictionary<int, SimulatedModule?> Backplane = BackplaneBuilder();

    private static Dictionary<int, SimulatedModule?> BackplaneBuilder()
    {
        var backplane = new Dictionary<int, SimulatedModule?>(20)
        {
            { 1, SimulatedModule.MonitoringChannel },
            { 2, SimulatedModule.PowerAmplifier },
            { 3, null },
            { 4, SimulatedModule.PowerSensor },
            { 5, null },
            { 6, SimulatedModule.PowerAmplifier },
            { 7, null },
            { 8, SimulatedModule.MonitoringChannel },
            { 9, null },
            { 10, SimulatedModule.PowerAmplifier },
            { 11, null },
            { 12, SimulatedModule.PowerSensor },
            { 13, null },
            { 14, SimulatedModule.MonitoringChannel },
            { 15, SimulatedModule.PowerAmplifier },
            { 16, SimulatedModule.PowerSensor },
            { 17, null },
            { 18, null },
            { 19, null },
            { 20, SimulatedModule.PowerSensor }
        };

        return backplane;
    }
}