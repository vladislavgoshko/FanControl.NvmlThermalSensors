using System;
using System.Collections.Generic;
using System.Text;
using FanControl.Plugins;

namespace FanControl.NvmlThermalSensors
{
    public class NvThermalSensorsPlugin : IPlugin
    {
        private readonly IPluginLogger _logger;
        private List<IntPtr> _nvmlHandles;
        private bool _nvmlInitialized = false;

        public NvThermalSensorsPlugin(IPluginLogger logger)
        {
            _logger = logger;
        }

        public string Name => "NVIDIA TCC/Server Thermal Plugin";

        public void Initialize()
        {
            _logger.Log("NvThermalSensors: Initializing NVML for TCC support...");

            try
            {
                var res = NvmlApi.nvmlInit_v2();
                if (res == NvmlApi.NvmlReturn.Success)
                {
                    _nvmlInitialized = true;
                    _nvmlHandles = new List<IntPtr>();

                    if (NvmlApi.nvmlDeviceGetCount_v2(out uint count) == NvmlApi.NvmlReturn.Success)
                    {
                        for (uint i = 0; i < count; i++)
                        {
                            if (NvmlApi.nvmlDeviceGetHandleByIndex_v2(i, out IntPtr handle) == NvmlApi.NvmlReturn.Success)
                            {
                                _nvmlHandles.Add(handle);
                            }
                        }
                        _logger.Log($"NvThermalSensors: Found {count} GPU(s) via NVML.");
                    }
                }
                else
                {
                    _logger.Log($"NvThermalSensors: NVML Init failed with error: {res}");
                }
            }
            catch (Exception ex)
            {
                _logger.Log($"NvThermalSensors: Critical Exception: {ex.Message}");
            }
        }

        public void Load(IPluginSensorsContainer container)
        {
            if (!_nvmlInitialized || _nvmlHandles == null) return;

            for (int i = 0; i < _nvmlHandles.Count; i++)
            {
                var sb = new StringBuilder(64);
                NvmlApi.nvmlDeviceGetName(_nvmlHandles[i], sb, 64);
                string gpuName = sb.ToString().Trim();

                container.TempSensors.Add(new NvmlSensor(
                    $"{gpuName} - GPU Temp",
                    $"nvml_gpu_{i}",
                    _nvmlHandles[i],
                    NvmlApi.NvmlTemperatureSensors.Gpu));
            }
        }

        public void Close()
        {
            if (_nvmlInitialized)
            {
                NvmlApi.nvmlShutdown();
                _nvmlInitialized = false;
            }
            _nvmlHandles?.Clear();
        }
    }
}