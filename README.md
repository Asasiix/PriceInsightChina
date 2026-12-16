# Price Insight China（国服改版） / Chinese-Region Port

鼠标移到物品上，查看中国区内市场板最低价与所在服务器。  
See China-region marketboard lowest prices on hover.

**简体中文：** 这是 [Price Insight](https://github.com/Kouzukii/ffxiv-priceinsight) 的国服改版。国服自 7.59 起取消原有四大区隔离，角色可前往全部世界服，但市场板仍按服务器分开。本改版默认按 Universalis 的「中国」范围汇总最低挂单，悬停时标注服务器名称。本项目仅做国服范围与展示调整，**非官方、非原作维护**；原始功能与设计著作权归原作者 Kouzukii。

**English:** A Chinese-region adaptation of Price Insight for the CN client. Since patch 7.59, CN characters can travel across former data-center boundaries while marketboards remain per-world. This build queries Universalis’s China aggregate by default and labels the world name on hover. Compatibility / region adaptation only — **unofficial and not maintained by the original author**. All original work © Kouzukii.

请勿与原版 Price Insight 同时启用，否则物品说明中会出现两套价格文字。  
Do not enable alongside the original Price Insight.

---

## 这是什么 / About

光标移到可交易物品上时，在说明底部显示中国区内当前已知的最低挂单价格，以及该挂单所在的服务器。价格数据来自 [Universalis](https://universalis.app/)，由玩家客户端上报汇总，并非游戏服务器实时接口；实际购买前请以游戏内市场布告板为准。

悬停时按住 **Shift**：按单价从低到高列出更多挂单（默认前 10 条；同一服务器可出现多次）。  
悬停时按 **Alt**：强制刷新。  
配置命令：`/priceinsightcn`（`/priceinsight` 亦可）。

When you hover a tradeable item, the tooltip shows the known lowest listing in the China region and which world it is on. Data comes from Universalis (player-reported), not a live game API — always confirm on the in-game marketboard before buying.

Hold **Shift** while hovering to list more listings by unit price (default top 10; the same world may appear more than once). Hold **Alt** to refresh. Config: `/priceinsightcn` (or `/priceinsight`).

---

## 安装 / Installation

### 自定义插件仓库（推荐）

国内网络请优先使用 jsDelivr，勿使用 `raw.githubusercontent.com`（卫月侧常会提示下载失败）。

1. 使用 XIVLauncherCN 启动国服客户端，并确认卫月已注入。  
2. 游戏内输入 `/xlsettings` → **实验性功能** → **自定义插件仓库**。  
3. 若列表中已有旧的 `raw.githubusercontent.com` 或 `pluginmaster.json` 地址，请先删除。  
4. 粘贴下列地址，点「+」添加并保存：

```text
https://cdn.jsdelivr.net/gh/Asasiix/PriceInsightChina@main/repo.json
```

备用：

```text
https://fastly.jsdelivr.net/gh/Asasiix/PriceInsightChina@main/repo.json
```

5. 若出现第三方仓库或「未经卫月团队审核」提示，属正常现象；确认风险后继续即可。  
6. 输入 `/xlplugins`，刷新列表，搜索 **Price Insight China** → 安装 → 启用。  
7. 停用原版 **Price Insight**（若已安装）。

**English**

1. Launch the CN client with XIVLauncherCN and ensure Dalamud is injected.  
2. `/xlsettings` → Experimental → Custom Plugin Repositories.  
3. Remove any old `raw.githubusercontent.com` / `pluginmaster.json` entries.  
4. Add one of the URLs above and save.  
5. Acknowledge the third-party / unreviewed-plugin warning if shown.  
6. `/xlplugins` → search **Price Insight China** → Install → Enable.  
7. Disable the original **Price Insight** if present.

### 开发插件（仓库安装失败时）

1. 打开 [Releases](https://github.com/Asasiix/PriceInsightChina/releases)，下载 `PriceInsightChina.zip`。  
2. 解压到固定目录（例如 `C:\FF14Plugins\PriceInsightChina\`），保持目录内 dll 与 json 完整。  
3. `/xlsettings` → 实验性功能 → **开发插件位置** → 添加其中的 `PriceInsightChina.dll` 并保存。  
4. `/xlplugins` → **开发插件** 页启用；停用原版 Price Insight。

---

## 对应版本 / Compatibility

| 项目 / Item | 版本 / Version |
| --- | --- |
| 游戏 / Game | 国服 FFXIV（含 7.59 及之后大区合并环境） |
| 卫月 / Dalamud | XIVLauncherCN / ottercorp，API 15 |
| 本插件 / This build | v2.12.1.0 |
| 改自上游 / Based on upstream | Price Insight（Kouzukii） |

上游与多数汉化版仍按本服或旧数据中心（陆行鸟、莫古力、猫小胖、豆豆柴）组织展示；国际服工具面向的是北美、欧洲等区域。需要悬停查看**国服全部世界服**最低价时，可使用本插件。

---

## 原作与授权 / Credits & License

本项目基于 [kouzukii/ffxiv-priceinsight](https://github.com/Kouzukii/ffxiv-priceinsight) 修改，协议为 MIT。原始功能与设计著作权归 Kouzukii；本仓库在其基础上做国服范围与展示调整。

Forked / adapted from kouzukii/ffxiv-priceinsight under MIT. Original work © Kouzukii; this repository adjusts China-region scope and presentation.

正式 fork（便于对照上游）：https://github.com/Asasiix/ffxiv-priceinsight  
发布与安装仓库：https://github.com/Asasiix/PriceInsightChina

---

## 自律说明与使用风险 / Disclaimer

1. 本工具为卫月（Dalamud）**第三方插件**，未经卫月团队官方审核，亦不代表游戏官方认可。  
2. 按游戏用户协议，使用第三方插件存在账号风险，请自行判断；作者与转载渠道不承担因此产生的损失。  
3. 价格数据来自 Universalis 玩家上报，可能延迟或缺报；购买前请以游戏内市场布告板为准。  
4. 请仅用于查看市场信息；禁止倒卖、收费分发。  
5. 国服改版相关问题请到本仓库 [Issues](https://github.com/Asasiix/PriceInsightChina/issues) 反馈，**请勿打扰上游原作者**。

Third-party Dalamud plugin — unreviewed by the Dalamud team; use at your own risk. For CN-port issues open an Issue here; do not contact the upstream author about this fork.
