# Price Insight China（国服全区物价）

鼠标放在物品上，就能看到 **全国所有服务器里最便宜的价格**，以及这个低价在哪个服。

改自 [Price Insight](https://github.com/Kouzukii/ffxiv-priceinsight)，MIT 许可。

---

## 给普通玩家：怎么装（不用编程）

### 1. 下载

打开本仓库的 [Releases（发行版）](https://github.com/Asasiix/PriceInsightChina/releases) 页面，下载最新的：

`PriceInsightChina-vxxxx.zip`

解压到任意固定文件夹，例如：

`C:\FF14Plugins\PriceInsightChina\`

解压后里面应有 `PriceInsightChina.dll` 和 `PriceInsightChina.json`（还有一些 `.dll` 依赖，不要删）。

### 2. 告诉卫月这个插件在哪

1. 进游戏，聊天框输入：`/xlsettings`（打开卫月设置）
2. 点 **实验性功能**
3. 找到 **Dev Plugin Locations** / **开发插件位置**
4. 点 `+`，选中刚才解压目录里的 **`PriceInsightChina.dll`**
5. 勾选启用，保存

### 3. 打开插件

1. 打开卫月 **插件安装器**（一般是 `/xlplugins`）
2. 找到 **开发插件 / Dev Plugins** 这一页（不是普通「全部插件」列表）
3. 启用 **Price Insight China**
4. **关掉原来的 Price Insight**（两个一起开会重复显示价格）

### 4. 怎么用

- 鼠标移到物品上，物品说明底部会出现价格
- 看带 **「中国全区」** 的那一行，就是全国最低价和对应服务器
- 想刷新：鼠标停在物品上时按一下 **Alt**
- 打开设置：聊天框输入 `/priceinsightcn`

装好后不用每次编译。以后更新：下载新 zip → 关掉游戏 → 覆盖解压目录里的文件 → 再进游戏。

---

## 常见问题

**插件安装器里找不到？**  
看 **开发插件** 页，不要只在「已安装」里找。确认第 2 步已经添加并勾选了 DLL。

**只有旧大区、没有中国全区？**  
输入 `/priceinsightcn`，确认勾了「中国全区」；并关掉原版 Price Insight。然后重载本插件或重启游戏。

**价格是实时的吗？**  
不是。数据来自 [Universalis](https://universalis.app/)，靠玩家上报，可能有几分钟到更久的延迟。真正购买前请再进游戏市场板确认。

---

## 给会编译的人（可选）

一般玩家可以忽略本节。

国服 Dalamud 当前多为 .NET 10：

```powershell
$env:DalamudLibPath = "$env:APPDATA\XIVLauncherCN\addon\Hooks\15.0.4.2\"
dotnet build -c Release
```

产物在 `bin\x64\Release\`。Hooks 文件夹版本号以你本机为准。

---

## 许可

[MIT](LICENSE)。原作者 Kouzukii；本仓库为国服改版。
