# Price Insight China

国服《最终幻想 XIV》的卫月插件。光标移到物品上时，在说明底部显示中国区内当前已知的最低挂单价格，以及该挂单所在的服务器。

本项目基于 [Kouzukii/ffxiv-priceinsight](https://github.com/Kouzukii/ffxiv-priceinsight) 修改，协议为 MIT。价格数据来自 [Universalis](https://universalis.app/)，由玩家客户端上报汇总，并非游戏服务器实时接口；实际购买前请以游戏内市场布告板为准。

国服在 7.59 起取消了原有四大区隔离，角色可前往全部世界服，但市场板仍按服务器分开。上游 Price Insight 默认按旧数据中心展示，且在合并后容易把「全区」一行隐藏掉。本改版默认按 Universalis 的「中国」范围取最低价，悬停时只标注服务器名称。

请勿与原版 Price Insight 同时启用，否则物品说明里会出现两套价格文字。

## 安装

在卫月设置中加入自定义插件仓库（国内优先 jsDelivr）：

```text
https://cdn.jsdelivr.net/gh/Asasiix/PriceInsightChina@main/pluginmaster.json
```

备用：

```text
https://fastly.jsdelivr.net/gh/Asasiix/PriceInsightChina@main/pluginmaster.json
```

操作顺序：`/xlsettings` → 实验性功能 → 自定义插件仓库 → 添加上述地址并保存 → `/xlplugins` 刷新后搜索「Price Insight China」→ 安装并启用 → 停用原版 Price Insight。

说明：卫月要求 `pluginmaster.json` 顶层为 JSON 数组；安装包指向 jsDelivr 上的 `plugins/PriceInsightChina/latest.zip`，避免直接拉 GitHub Releases。若仍失败，可从 [Releases](https://github.com/Asasiix/PriceInsightChina/releases) 下载 zip，解压后在「开发插件位置」指定 `PriceInsightChina.dll`。

## 使用

启用后，将鼠标移到可交易物品上即可看到价格行。带「中国全区」字样的为全国范围最低价。悬停时按住 Shift，会按单价从低到高列出更多挂单（默认前 10 条，同一服务器可以出现多次）。悬停时按 Alt 可强制刷新。配置界面命令为 `/priceinsightcn`（`/priceinsight` 亦可）。

## 说明

上游与多数汉化版仍按本服或旧数据中心（陆行鸟、莫古力、猫小胖、豆豆柴）组织展示；国际服上的 Marketboard Tooltip 等工具面向的是北美、欧洲等区域，与国服中国区不是同一套范围。需要在游戏内悬停即查看国服全部世界服最低价时，可使用本插件。

安装后若列表中搜不到，请确认自定义仓库已保存，并在插件安装器中刷新；勿仅筛选官方源。若未出现「中国全区」一行，请在配置中确认相关选项已开启，并确认原版 Price Insight 已关闭。

## 许可

见 [LICENSE](LICENSE)。原作者 Kouzukii；本仓库在其基础上做国服范围与展示调整。
