using System;
using Dalamud.Bindings.ImGui;

namespace PriceInsight;

internal class ConfigUI(PriceInsightPlugin plugin) : IDisposable {
    private bool settingsVisible = false;

    public bool SettingsVisible {
        get => settingsVisible;
        set => settingsVisible = value;
    }

    public void Dispose() {
    }

    public void Draw() {
        if (!SettingsVisible) {
            return;
        }

        var conf = plugin.Configuration;
        if (ImGui.Begin("Price Insight 配置（中国全区）", ref settingsVisible,
                ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoCollapse | ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse | ImGuiWindowFlags.AlwaysAutoResize)) {
            var configValue = conf.RefreshWithAlt;
            if (ImGui.Checkbox("按 Alt 刷新物价", ref configValue)) {
                conf.RefreshWithAlt = configValue;
                conf.Save();
            }

            configValue = conf.PrefetchInventory;
            if (ImGui.Checkbox("预取背包物品物价", ref configValue)) {
                conf.PrefetchInventory = configValue;
                conf.Save();
            }
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip("登录时预取背包、陆行鸟鞍囊、雇员背包中物品的物价。");

            configValue = conf.UseCurrentWorld;
            if (ImGui.Checkbox("把当前所在服务器当作原始服", ref configValue)) {
                conf.UseCurrentWorld = configValue;
                conf.Save();
                plugin.ClearCache();
            }
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip("跨服时把当前世界当作「本服」显示。\n适合人在别的服务器上想看那边本服价。");

            ImGui.Separator();
            ImGui.PushID(0);

            ImGui.Text("显示最低挂单范围：");

            configValue = conf.ShowRegion;
            if (ImGui.Checkbox("中国全区（推荐）", ref configValue)) {
                conf.ShowRegion = configValue;
                conf.Save();
            }
            TooltipRegion();

            configValue = conf.ShowDatacenter;
            if (ImGui.Checkbox("旧数据中心（鸟/猪/猫/狗）", ref configValue)) {
                conf.ShowDatacenter = configValue;
                conf.Save();
            }
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip("Universalis 仍按合并前四大区分别统计。\n7.59 后跨服已不限旧大区，一般不需要开。");

            configValue = conf.ShowWorld;
            if (ImGui.Checkbox("本服", ref configValue)) {
                conf.ShowWorld = configValue;
                conf.Save();
            }

            ImGui.PopID();
            ImGui.Separator();
            ImGui.PushID(1);

            ImGui.Text("显示最近成交范围：");

            configValue = conf.ShowMostRecentPurchaseRegion;
            if (ImGui.Checkbox("中国全区", ref configValue)) {
                conf.ShowMostRecentPurchaseRegion = configValue;
                conf.Save();
            }
            TooltipRegion();

            configValue = conf.ShowMostRecentPurchase;
            if (ImGui.Checkbox("旧数据中心", ref configValue)) {
                conf.ShowMostRecentPurchase = configValue;
                conf.Save();
            }

            configValue = conf.ShowMostRecentPurchaseWorld;
            if (ImGui.Checkbox("本服", ref configValue)) {
                conf.ShowMostRecentPurchaseWorld = configValue;
                conf.Save();
            }

            ImGui.PopID();
            ImGui.Separator();

            var selectValue = conf.ShowDailySaleVelocityIn;
            if (ImGui.Combo("显示日均销量", ref selectValue, ["不显示", "本服", "旧数据中心", "中国全区"])) {
                conf.ShowDailySaleVelocityIn = selectValue;
                conf.Save();
            }
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip("基于近 4 天成交估算的日均销量。");

            selectValue = conf.ShowAverageSalePriceIn;
            if (ImGui.Combo("显示均价", ref selectValue, ["不显示", "本服", "旧数据中心", "中国全区"])) {
                conf.ShowAverageSalePriceIn = selectValue;
                conf.Save();
            }
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip("基于近 4 天成交的平均价格。");

            configValue = conf.ShowStackSalePrice;
            if (ImGui.Checkbox("显示堆叠总价", ref configValue)) {
                conf.ShowStackSalePrice = configValue;
                conf.Save();
            }
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip("按当前悬停数量 × 单价显示总价。");

            configValue = conf.ShowAge;
            if (ImGui.Checkbox("显示数据新鲜度", ref configValue)) {
                conf.ShowAge = configValue;
                conf.Save();
            }
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip("显示物价上次刷新距今多久。\n可关掉以减少提示信息量。");

            configValue = conf.ShowBothNqAndHq;
            if (ImGui.Checkbox("始终同时显示 NQ 与 HQ", ref configValue)) {
                conf.ShowBothNqAndHq = configValue;
                conf.Save();
            }
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip("同时显示 NQ/HQ 价格。\n关闭后只显示当前品质（Ctrl 切换 NQ/HQ）。");
        }

        ImGui.End();
    }

    private static void TooltipRegion() {
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip("查询 Universalis 中国区全部服务器（合并后可跨服到达的全部世界服）。");
    }
}
