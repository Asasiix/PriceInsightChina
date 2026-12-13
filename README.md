# Price Insight China

**最终幻想14 / FF14 / FFXIV 国服**卫月（Dalamud）插件：鼠标悬停在物品上，直接显示 **中国全区市场板最低价** 和所在服务器。

适合搜这些关键词的人：

- 国服全大区最低价 / 中国全区物价 / 跨服最低价  
- 大区合并后查全国物价（原陆行鸟、莫古力、猫小胖、豆豆柴）  
- Price Insight 国服改版 / Universalis 悬停查价  

改自 [Kouzukii/Price Insight](https://github.com/Kouzukii/ffxiv-priceinsight)，MIT。

---

## 和其他插件差在哪

| 插件 | 悬停出最低价 | 国服「中国全区」 | 说明 |
|------|-------------|------------------|------|
| **Price Insight China（本插件）** | 是 | **默认就是** | 专为 7.59 国服大区合并后跨全部世界服查价 |
| Price Insight / Price Insight CN | 是 | 需自己勾 Region，合并后还常显示成旧大区 | 官方库/汉化库常见，默认多是本服或旧数据中心 |
| Marketboard Tooltip | 是 | 面向国际服 NA/EU 区域 | 不覆盖国服中国区 |
| Simple / Complicated Market Board | 多为弹窗比价 | 看具体配置 | 更适合仔细翻挂单，不是一行塞进 tooltip |
| 抹茶（ACT） | 悬浮窗 | 多为「当前大区」 | 文档仍按旧大区逻辑 |

一句话：**要国服悬停就看「全国最便宜在哪个服」→ 用本插件。**

数据来自 [Universalis](https://universalis.app/) 社区上报，可能过期；下单前请再打开游戏内市场板确认。

---

## 怎么装（推荐：加仓库链接）

不用自己下载、也不用编译。

1. 游戏里输入 `/xlsettings`，打开卫月设置  
2. 打开 **实验性功能**  
3. 找到 **自定义插件仓库**，点 `+`，填入：

```text
https://raw.githubusercontent.com/Asasiix/PriceInsightChina/main/pluginmaster.json
```

4. 保存  
5. `/xlplugins` 搜 **Price Insight China**，安装并启用  
6. **关掉原来的 Price Insight**（两个一起开会重复显示）

用法：鼠标移到物品上看 **「中国全区」** 那一行；悬停时按 **Alt** 刷新。设置：`/priceinsightcn`

> `raw.githubusercontent.com` 打不开时，开代理，或换 GitHub 加速域名（路径不变）。

---

## 备选：手动下 zip

1. 打开 [Releases](https://github.com/Asasiix/PriceInsightChina/releases)  
2. 下载 `PriceInsightChina.zip` 并解压  
3. `/xlsettings` → 实验性功能 → Dev Plugin Locations → 添加 `PriceInsightChina.dll` 并勾选  
4. 插件安装器 → 开发插件页启用；关掉原版 Price Insight  

---

## 常见问题

**仓库加了但搜不到？**  
确认已保存自定义仓库并刷新插件列表；不要只开「仅官方」。

**没有「中国全区」？**  
`/priceinsightcn` 勾选中国全区；关掉原版 Price Insight；重载或重启游戏。

**和网页 Universalis 什么关系？**  
同源数据。网页把地区选成 China / 中国也能查全区；本插件是游戏内悬停直接看。

---

## 许可

[MIT](LICENSE)。原作者 Kouzukii；本仓库为国服改版。
