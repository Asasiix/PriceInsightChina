using System;
using System.Collections.Generic;
using Dalamud.Configuration;
using Dalamud.Plugin;
using Newtonsoft.Json;

namespace PriceInsight;

[Serializable]
public class Configuration : IPluginConfiguration {
    public int Version { get; set; } = 3;

    /// <summary>中国全区（Universalis region=中国），覆盖原陆行鸟/莫古力/猫小胖/豆豆柴。</summary>
    public bool ShowRegion { get; set; } = true;

    /// <summary>Universalis 仍按旧四大区统计的「数据中心」最低价；合并后跨服已不限旧大区，一般可关。</summary>
    public bool ShowDatacenter { get; set; } = false;

    public bool ShowWorld { get; set; } = true;

    public bool ShowStackSalePrice { get; set; } = false;

    public bool ShowMostRecentPurchase { get; set; } = false;

    public bool ShowMostRecentPurchaseRegion { get; set; } = true;

    public bool ShowMostRecentPurchaseWorld { get; set; } = true;

    public int ShowDailySaleVelocityIn { get; set; } = 3;

    public int ShowAverageSalePriceIn { get; set; } = 0;

    public bool UseCurrentWorld { get; set; } = false;

    public bool RefreshWithAlt { get; set; } = true;

    public bool PrefetchInventory { get; set; } = true;

    public bool ShowAge { get; set; } = true;

    public bool ShowDatacenterOnCrossWorlds { get; set; } = true;

    public bool ShowBothNqAndHq { get; set; } = true;

    [JsonExtensionData]
    public Dictionary<string, object> AdditionalData { get; set; } = new();

    [NonSerialized] private IDalamudPluginInterface pluginInterface = null!;

    public static Configuration Get(IDalamudPluginInterface pluginInterface) {
        var config = pluginInterface.GetPluginConfig() as Configuration ?? new Configuration();
        config.pluginInterface = pluginInterface;
        config.Migrate();
        return config;
    }

    private void Migrate() {
        if (Version < 2) {
            ShowAverageSalePriceIn = Equals(AdditionalData.GetValueOrDefault("ShowAverageSalePrice"), true) ? 1 : 0;
            AdditionalData.Clear();
            Version = 2;
            Save();
        }

        // 国服改版：默认打开中国全区
        if (Version < 3) {
            ShowRegion = true;
            ShowMostRecentPurchaseRegion = true;
            ShowDatacenter = false;
            if (ShowDailySaleVelocityIn == 1)
                ShowDailySaleVelocityIn = 3;
            Version = 3;
            Save();
        }
    }

    public void Save() {
        pluginInterface.SavePluginConfig(this);
    }
}
