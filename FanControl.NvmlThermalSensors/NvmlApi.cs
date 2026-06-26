using System;
using System.Runtime.InteropServices;
using System.Text;

namespace FanControl.NvmlThermalSensors
{
    public static class NvmlApi
    {
        private const string NvmlDll = "nvml.dll";

        public enum NvmlReturn
        {
            Success = 0,
            Uninitialized = 1,
            InvalidArgument = 2,
            NotSupported = 3,
            NoPermission = 4,
            AlreadyInitialized = 5,
            NotFound = 6,
            Unknown = 999
        }

        public enum NvmlTemperatureSensors
        {
            Gpu = 0
        }

        [DllImport(NvmlDll, CallingConvention = CallingConvention.Cdecl)]
        public static extern NvmlReturn nvmlInit_v2();

        [DllImport(NvmlDll, CallingConvention = CallingConvention.Cdecl)]
        public static extern NvmlReturn nvmlShutdown();

        [DllImport(NvmlDll, CallingConvention = CallingConvention.Cdecl)]
        public static extern NvmlReturn nvmlDeviceGetCount_v2(out uint deviceCount);

        [DllImport(NvmlDll, CallingConvention = CallingConvention.Cdecl)]
        public static extern NvmlReturn nvmlDeviceGetHandleByIndex_v2(uint index, out IntPtr device);

        [DllImport(NvmlDll, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern NvmlReturn nvmlDeviceGetName(IntPtr device, StringBuilder name, uint length);

        [DllImport(NvmlDll, CallingConvention = CallingConvention.Cdecl)]
        public static extern NvmlReturn nvmlDeviceGetTemperature(IntPtr device, NvmlTemperatureSensors sensorType, out uint temp);
    }
}