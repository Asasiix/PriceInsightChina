# Price Insight China（国服全区物价）

鼠标放在物品上，就能看到 **全国所有服务器里最便宜的价格**，以及这个低价在哪个服。

改自 [Price Insight](https://github.com/Kouzukii/ffxiv-priceinsight)，MIT 许可。

---

## 怎么装（推荐：加仓库链接）

不用自己下载、也不用编译。

1. 游戏里输入 `/xlsettings`，打开卫月设置  
2. 打开 **实验性功能**  
3. 找到 **自定义插件仓库**，点 `+`，填入下面这一行：

```text
https://raw.githubusercontent.com/Asasiix/PriceInsightChina/main/pluginmaster.json
```

4. 保存  
5. 打开插件安装器（`/xlplugins`），搜 **Price Insight China**，安装并启用  
6. **关掉原来的 Price Insight**（两个一起开会重复显示价格）

装好后，鼠标移到物品上就能看到 **「中国全区」** 那一行最低价。想刷新时，鼠标停在物品上按一下 **Alt**。设置命令：`/priceinsightcn`

> 若 raw.githubusercontent.com 打不开，可先开系统代理，或把链接换成你能访问的 GitHub 加速地址（把前面域名换成加速站，路径保持不变）。

---

## 备选：手动下 zip（网络不好时）

1. 打开 [Releases](https://github.com/Asasiix/PriceInsightChina/releases)  
2. 下载 `PriceInsightChina.zip` 并解压  
3. `/xlsettings` → 实验性功能 → Dev Plugin Locations → 添加解压目录里的 `PriceInsightChina.dll` 并勾选  
4. 插件安装器 → 开发插件页 → 启用本插件，并关掉原版 Price Insight  

---

## 常见问题

**仓库加了但搜不到？**  
确认已保存自定义仓库；插件安装器里刷新一下；看是否被过滤成「仅官方」。

**只有旧大区、没有中国全区？**  
输入 `/priceinsightcn`，确认勾了「中国全区」；关掉原版 Price Insight；重载本插件或重启游戏。

**价格准不准？**  
数据来自 [Universalis](https://universalis.app/)，靠玩家上报，可能有延迟。买之前建议再进游戏市场板确认一眼。

---

## 许可

[MIT](LICENSE)。原作者 Kouzukii；本仓库为国服改版。
