# FanControl.NvmlThermalSensors

[RU] Плагин для программы **Fan Control**, использующий библиотеку NVML для мониторинга температуры видеокарт NVIDIA, работающих в режиме **TCC (Tesla Compute Cluster)** или серверных версий (Quadro, RTX PRO, Blackwell Server Edition).

[EN] A plugin for **Fan Control** that uses the NVML library to monitor temperatures of NVIDIA GPUs running in **TCC (Tesla Compute Cluster)** mode or professional/server editions (Quadro, RTX PRO, Blackwell Server Edition).

---

## Why this plugin? / Зачем нужен этот плагин?

**[RU]**
Стандартные плагины Fan Control и встроенная поддержка NVIDIA обычно используют **NVAPI**. Однако, когда видеокарта (например, RTX PRO 6000 Blackwell) переключается в режим **TCC**, она перестает определяться как графический адаптер и исчезает из NVAPI. В результате Fan Control выдает ошибку "No GPUs found". 

Этот плагин использует **NVML (NVIDIA Management Library)** — прямой интерфейс драйвера, который видит карту независимо от её режима работы (WDDM или TCC).

**[EN]**
Standard Fan Control plugins and built-in NVIDIA support usually rely on **NVAPI**. However, when a GPU (like the RTX PRO 6000 Blackwell) is switched to **TCC** mode, it stops being identified as a VGA device and disappears from NVAPI. This results in the "No GPUs found" error.

This plugin uses **NVML (NVIDIA Management Library)** — a direct driver interface that sees the GPU regardless of its operating mode (WDDM or TCC).

---

## Supported Hardware / Поддерживаемое железо

- **NVIDIA Blackwell Architecture** (RTX PRO 6000 Blackwell Server Edition, etc.)
- **NVIDIA Ada Lovelace PRO** (RTX 6000 Ada, etc.)
- **NVIDIA Tesla / Ampere / Hopper** (A100, H100, etc.)
- Any NVIDIA GPU in **TCC mode**.

---

## Installation / Установка

1. **Download** the `FanControl.NvmlThermalSensors.dll`.
2. **Place** the file into the `Plugins` folder of your Fan Control installation directory.
3. **Restart** Fan Control.
4. The new sensor should appear as `[GPU Name] - GPU Temp`.

**Note:** Ensure you have NVIDIA drivers installed. The `nvml.dll` is usually located in `C:\Windows\System32\`, and the plugin will load it automatically.

---

1. **Скачайте** файл `FanControl.NvmlThermalSensors.dll`.
2. **Положите** файл в папку `Plugins` внутри директории программы Fan Control.
3. **Перезапустите** Fan Control.
4. Новый датчик появится под именем `[Имя GPU] - GPU Temp`.

**Примечание:** Убедитесь, что установлены драйверы NVIDIA. Файл `nvml.dll` обычно находится в `C:\Windows\System32\`, плагин подхватит его автоматически.

---

## Troubleshooting / Решение проблем

**[RU]**
Если плагин не видит карту:
- Проверьте, работает ли команда `nvidia-smi` в командной строке. Если она показывает температуру, плагин тоже будет работать.
- Убедитесь, что версия Fan Control поддерживает сторонние плагины.

**[EN]**
If the plugin doesn't see the card:
- Check if the `nvidia-smi` command works in the command prompt. If it shows the temperature, the plugin will work too.
- Make sure your Fan Control version supports third-party plugins.

---

## License / Лицензия
MIT