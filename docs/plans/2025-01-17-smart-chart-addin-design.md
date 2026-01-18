# Smart Chart PowerPoint Add-in 設計文件

## 專案概述

復刻 think-cell 的核心功能，建立一個 PowerPoint VSTO Add-in，提供智慧圖表、資料自動化和智慧版面功能。

## 技術決策

| 項目 | 決策 | 原因 |
|------|------|------|
| **Add-in 類型** | VSTO (C#/.NET) | 需要完整 COM API 存取，實現像素級控制 |
| **開發環境** | Windows VM (Parallels/UTM) on Mac | 開發者使用 Apple Silicon Mac |
| **IDE** | Visual Studio 2022 | VSTO 開發標準工具 |
| **測試框架** | xUnit + Moq | TDD 開發 |
| **目標 Office** | PowerPoint 2019+ / Microsoft 365 | 主流版本 |

## MVP 功能範圍

### Phase 1: 資料自動化（基礎層）
- [ ] Excel 資料讀取與綁定
- [ ] JSON 資料格式支援
- [ ] 資料模型定義

### Phase 2: 智慧圖表
- [ ] **瀑布圖 (Waterfall Chart)** ← MVP 首要目標
  - 自動計算小計、總計
  - 正負值顏色區分（綠漲紅跌）
  - 連接線繪製
  - 數值標註
  - CAGR 箭頭（可選）
- [ ] Mekko 圖（後續）
- [ ] 甘特圖（後續）

### Phase 3: 智慧版面
- [ ] 自動對齊與吸附
- [ ] 智慧文字框
- [ ] 版面鎖定

## 瀑布圖規格

### 資料結構
```csharp
public class WaterfallDataPoint
{
    public string Label { get; set; }        // 類別標籤
    public double Value { get; set; }        // 數值（正=增加，負=減少）
    public WaterfallType Type { get; set; }  // Start, Delta, Subtotal, Total
}

public enum WaterfallType
{
    Start,      // 起始值（如：期初營收）
    Delta,      // 增減值（如：+銷售、-成本）
    Subtotal,   // 小計（自動計算）
    Total       // 總計（自動計算）
}
```

### 視覺規格
```
┌─────┐
│ 100 │ ← Start (灰色)
└──┬──┘
   │    ┌─────┐
   └────┤ +30 │ ← Delta 正值 (綠色)
        └──┬──┘
           │    ┌─────┐
           └────┤ -20 │ ← Delta 負值 (紅色)
                └──┬──┘
                   │    ┌─────┐
                   └────┤ 110 │ ← Total (深灰色)
                        └─────┘
```

### 顏色配置
| 類型 | 預設顏色 | 用途 |
|------|----------|------|
| Start | #808080 (灰) | 起始基準 |
| Delta+ | #4CAF50 (綠) | 正向增加 |
| Delta- | #F44336 (紅) | 負向減少 |
| Subtotal | #607D8B (藍灰) | 中間小計 |
| Total | #424242 (深灰) | 最終結果 |

## 架構設計

```
┌─────────────────────────────────────────────────────┐
│                    PowerPoint                        │
├─────────────────────────────────────────────────────┤
│                   VSTO Add-in                        │
│  ┌───────────────┐  ┌───────────────┐               │
│  │   Ribbon UI   │  │  Task Pane    │               │
│  └───────┬───────┘  └───────┬───────┘               │
│          │                  │                        │
│  ┌───────▼──────────────────▼───────┐               │
│  │         Chart Engine              │               │
│  │  ┌─────────────────────────────┐ │               │
│  │  │   WaterfallChartBuilder     │ │               │
│  │  │   MekkoChartBuilder         │ │               │
│  │  │   GanttChartBuilder         │ │               │
│  │  └─────────────────────────────┘ │               │
│  └───────────────┬───────────────────┘               │
│                  │                                   │
│  ┌───────────────▼───────────────┐                  │
│  │        Data Layer             │                  │
│  │  ┌───────────┐ ┌────────────┐ │                  │
│  │  │ExcelReader│ │ JsonParser │ │                  │
│  │  └───────────┘ └────────────┘ │                  │
│  └───────────────────────────────┘                  │
└─────────────────────────────────────────────────────┘
```

## 專案結構

```
SmartChartAddin/
├── SmartChartAddin/              # 主專案
│   ├── ThisAddIn.cs              # VSTO 入口點
│   ├── Ribbon.cs                 # Ribbon UI
│   ├── TaskPane/                 # 側邊面板 UI
│   ├── Charts/                   # 圖表引擎
│   │   ├── IChartBuilder.cs
│   │   ├── WaterfallChartBuilder.cs
│   │   ├── MekkoChartBuilder.cs
│   │   └── ChartStyles.cs
│   ├── Data/                     # 資料層
│   │   ├── IDataSource.cs
│   │   ├── ExcelDataSource.cs
│   │   ├── JsonDataSource.cs
│   │   └── Models/
│   │       └── WaterfallDataPoint.cs
│   └── Layout/                   # 版面引擎
│       ├── SmartAlign.cs
│       └── SnapEngine.cs
│
├── SmartChartAddin.Tests/        # 測試專案
│   ├── Charts/
│   │   └── WaterfallChartBuilderTests.cs
│   └── Data/
│       └── ExcelDataSourceTests.cs
│
└── SmartChartAddin.sln           # Solution 檔案
```

## TDD 開發順序（瀑布圖）

1. **資料模型測試**
   - 測試 WaterfallDataPoint 建立
   - 測試資料驗證邏輯

2. **計算邏輯測試**
   - 測試小計計算
   - 測試總計計算
   - 測試累計值計算（決定 bar 的 Y 位置）

3. **座標計算測試**
   - 測試 bar 的位置計算
   - 測試連接線的端點計算
   - 測試標籤位置計算

4. **渲染整合測試**
   - 測試 Shape 建立（需要 Mock PowerPoint API）
   - 測試顏色套用
   - 測試整體圖表生成

## 下一步

1. 設定 Windows VM 開發環境
2. 建立 Visual Studio VSTO 專案
3. 開始 TDD：從資料模型測試開始
