# Price Insight China

国服《最终幻想 XIV》卫月插件：悬停物品时显示 **中国全区** 市场板最低价（及所在服务器）。

基于 [Kouzukii/ffxiv-priceinsight](https://github.com/Kouzukii/ffxiv-priceinsight)（MIT）修改。

## 和原版的区别

| | 原版 Price Insight | 本改版 |
|---|---|---|
| 默认最低价范围 | 旧数据中心（陆行鸟/莫古力/猫小胖/豆豆柴） | **中国全区** |
| 悬停展示 | 可能附带旧大区名 | 只显示服务器名 |
| 配置界面 | 英文 | 中文 |
| 7.59 大区合并后 | Region 行常被误藏 | 始终显示中国全区价 |

数据来自 [Universalis](https://universalis.app/)（玩家上报，可能有延迟）。

## 安装（开发插件）

1. 编译得到 `PriceInsightChina.dll` 与同目录的 `PriceInsightChina.json`
2. 卫月设置 → 实验性功能 → **Dev Plugin Locations**，添加该 DLL 路径并启用
3. 插件安装器 → 开发插件页启用 **Price Insight China**
4. **请关闭原版 Price Insight**，避免 tooltip 重复显示

命令：`/priceinsight` 或 `/priceinsightcn`

## 编译

国服当前 Dalamud 多为 **.NET 10**。将 `DalamudLibPath` 指到本机 Hooks 目录（版本号按实际修改）：

```powershell
$env:DalamudLibPath = "$env:APPDATA\XIVLauncherCN\addon\Hooks\15.0.4.2\"
dotnet build -c Release
```

产物一般在 `bin\x64\Release\`。

## 不装插件也能查全区

原版 Price Insight 配置里勾选 **Region**，或打开 [Universalis](https://universalis.app/) 将地区设为 **China / 中国**。

## 许可

[MIT](LICENSE)。原作者 Kouzukii；本仓库为国服改版与汉化调整。
