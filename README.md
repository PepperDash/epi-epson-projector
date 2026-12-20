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
  - The plugin sends the ESC/VP.net login each time the TCP connection opens: with this password when it is set,
    and with a blank one when it is not and the port is 3629. Without the login the projector closes the
    connection on the first command. On another port (a serial-to-IP gateway) nothing is sent unless `passKey` is set
  - Ignored for serial (`com`) control
  - JSON property: `"passKey"`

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