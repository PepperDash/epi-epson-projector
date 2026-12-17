using System.Collections.Generic;
using Newtonsoft.Json;
using PepperDash.Essentials.Core;
using PepperDash.Essentials.Core.Config;
using PepperDash.Core;

namespace EpsonProjectorEpi
{
    public class PropsConfig
    {
        public static PropsConfig FromDeviceConfig(DeviceConfig config)
        {
            return JsonConvert.DeserializeObject<PropsConfig>(config.Properties.ToString());
        }

        public EssentialsControlPropertiesConfig Control { get; set; }
        public CommunicationMonitorConfig Monitor { get; set; }
        public bool EnableBridgeComms { get; set; }

        [JsonProperty("activeInputs")]
        public List<ActiveInputs> ActiveInputs { get; set; } 

        public long WarmupTimeMs { get; set; }

        public long CooldownTimeMs { get; set; }

        [JsonProperty("dontUnmuteVideoOnRoute")]
        public bool DontUnmuteVideoOnRoute { get; set; } = false;

        /// <summary>
        /// Projector password (Monitor Password) for the ESC/VP.net login over TCP, up to 16 ASCII characters.
        /// When set, the plugin sends the ESC/VP.net connect packet with this password each time the TCP
        /// connection opens. When empty or missing, no login is sent and the plugin behaves as before.
        /// </summary>
        [JsonProperty("passKey")]
        public string PassKey { get; set; }

        /// <summary>
        /// When true, a string on the SetIpAddress bridge join (serial 49) replaces control.tcpSshProperties.address
        /// and saves the config to LocalConfig. Essentials must restart for the new address to take effect, and
        /// the IpAddressChanged join (digital 49) pulses so SIMPL can do that. Note that a LocalConfig file
        /// overrides the main config file on later loads. Default false: the join is ignored.
        /// </summary>
        [JsonProperty("enableSetIpFromBridge")]
        public bool EnableSetIpFromBridge { get; set; }
    }
    
    public class ActiveInputs
    {
        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        public ActiveInputs()
        {
            Key = string.Empty;
            Name = string.Empty;
        }
    }
}