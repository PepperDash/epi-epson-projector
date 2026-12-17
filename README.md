# epi-display-epson_projector
Crestron Essentials Plugin for Epson Projectors (4-Series)

## Features

- Power control (on/off/toggle)
- Video input switching (HDMI, DVI, Computer, Video, LAN, HDBaseT)
- Video mute control
- Video freeze control
- Lamp hours monitoring
- Serial number feedback
- Communication monitoring

## Configuration

### Properties

- **dontUnmuteVideoOnRoute** (bool, default: `false`)
  - When `true`, prevents video from being unmuted during input selection
  - When `false` (default), video is automatically unmuted when selecting an input (preserves current behavior)
  - JSON property: `"dontUnmuteVideoOnRoute"`

- **passKey** (string, optional)
  - The projector's Monitor Password, up to 16 ASCII characters, for control over TCP (ESC/VP.net, port 3629)
  - When set, the plugin sends the ESC/VP.net login with this password each time the TCP connection opens
  - When empty or missing, no login is sent and the plugin behaves exactly as before
  - Ignored for serial (`com`) control
  - JSON property: `"passKey"`

- **enableSetIpFromBridge** (bool, default: `false`)
  - When `true`, a string on bridge serial join 49 replaces `control.tcpSshProperties.address` and Essentials saves the config to `LocalConfig`
  - The new address takes effect after Essentials restarts; digital join 49 pulses when the address changed, so SIMPL can trigger the restart (the config is written about 30 seconds after the change)
  - A `LocalConfig` file overrides the main config file on later loads, so only turn this on where that is intended
  - JSON property: `"enableSetIpFromBridge"`

### Example Configuration

```json
{
  "key": "roomBBlueDisplay",
  "name": "1044 Blue Display",
  "type": "epsonProjector",
  "group": "display",
  "properties": {
    "warmingTimeMs": 14000,
    "coolingTimeMs": 14000,
    "dontUnmuteVideoOnRoute": true,
    "control": {
      "comParams": {
        "dataBits": 8,
        "softwareHandshake": "None",
        "baudRate": 9600,
        "parity": "None",
        "stopBits": 1,
        "hardwareHandshake": "None",
        "protocol": "RS232"
      },
      "method": "com",
      "controlPortDevKey": "nvxRxBBlueDisplay",
      "controlPortNumber": 1
    }
  }
}
```

#### TCP control with a projector password

```json
{
  "key": "display01",
  "name": "Projector",
  "type": "epsonProjector",
  "group": "display",
  "properties": {
    "passKey": "00000000",
    "control": {
      "method": "tcpIp",
      "tcpSshProperties": {
        "address": "192.168.1.50",
        "port": 3629,
        "autoReconnect": true,
        "autoReconnectIntervalMs": 5000
      }
    }
  }
}
```

## Usage

The plugin implements `IRoutingSinkWithSwitchingWithInputPort` for input switching and provides feedbacks for power status, video mute, freeze, and current input.

## Bridge Joins

The plugin links the standard Essentials display joins (power, inputs, name, online) plus these projector joins, relative to `joinStart`:

| Join | Type | Direction | Function |
|---|---|---|---|
| 9 / 10 | Digital | To SIMPL | Warming / Cooling |
| 21 / 22 / 23 | Digital | From SIMPL | Video mute off / on / toggle (21 and 22 also report the state) |
| 29 / 30 / 37 | Digital | From SIMPL | Freeze off / on / toggle (29 and 30 also report the state) |
| 40–47 | Digital | From SIMPL | Lens shift, focus and zoom (hold to repeat) |
| 49 | Digital | To SIMPL | IP address changed (pulse, only with `enableSetIpFromBridge`) |
| 2 | Analog | To SIMPL | Lamp hours |
| 5 | Analog | From SIMPL | Lens position memory recall (1–10) |
| 3 | Serial | To SIMPL | Serial number |
| 49 | Serial | From SIMPL | Set IP address (only with `enableSetIpFromBridge`) |

A custom `joinMaps` entry for the device applies to the standard display joins only.
