using FanControl.Plugins;
using System;

namespace FanControl.NvmlThermalSensors
{
    public class NvmlSensor : IPluginSensor
    {
        private readonly IntPtr _deviceHandle;
        private readonly NvmlApi.NvmlTemperatureSensors _sensorType;

        public NvmlSensor(string name, string id, IntPtr deviceHandle, NvmlApi.NvmlTemperatureSensors sensorType)
        {
            Name = name;
            Id = id;
            _deviceHandle = deviceHandle;
            _sensorType = sensorType;
        }

        public string Id { get; }
        public string Name { get; }
        public float? Value { get; private set; }

        public void Update()
        {
            if (NvmlApi.nvmlDeviceGetTemperature(_deviceHandle, _sensorType, out uint temp) == NvmlApi.NvmlReturn.Success)
            {
                Value = (float)temp;
            }
            else
            {
                Value = null;
            }
        }
    }
}