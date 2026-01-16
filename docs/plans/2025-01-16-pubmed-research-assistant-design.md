# PubMed Research Assistant - 產品設計文件 (PRD)

> 狀態：已完成
> 建立日期：2025-01-16
> 版本：v1.0

---

## 1. 產品概述

### 產品名稱
**PubMed Research Assistant**

### 產品定位
一個 AI 驅動的文獻研究助手，幫助研究人員和醫療專業人員更有效率地搜尋、整理、理解 PubMed 上的生物醫學文獻。

### 目標使用者
| 使用者 | 痛點 | 解法 |
|--------|------|------|
| 研究人員/學者 | PubMed 進階搜尋語法複雜、文獻回顧耗時 | 自然語言搜尋 + AI 自動摘要 |
| 醫療專業人員 | 需快速找到臨床相關實證、沒時間讀完整篇 | 智慧篩選 + 重點摘要 |

### 核心價值主張
> 「用說的找論文，讓 AI 幫你讀」

- **說人話搜尋**：不用學複雜語法，描述需求即可
- **AI 幫你讀**：多篇論文自動整合摘要
- **個人文獻庫**：收藏、分類、隨時取用
- **趨勢洞察**：視覺化掌握研究動態

### 使用規模
- 初期目標：個人/小團隊（幾人到幾十人）
- 先求有再求好，架構保持簡單

---

## 2. 功能規格

### 功能模組總覽

| 模組 | 優先級 | 說明 |
|------|--------|------|
| 🔐 使用者認證 | P0 | 註冊/登入/個人設定 |
| 🔍 智慧搜尋 | P0 | 自然語言 → AI 轉換 → PubMed 查詢 |
| 📚 文獻庫管理 | P0 | 收藏/資料夾/標籤/搜尋歷史 |
| 🤖 AI 摘要 | P1 | 單篇摘要 + 多篇綜合分析 |
| 📊 趨勢分析 | P1 | 發表數量/關鍵字/作者視覺化 |
| ⚙️ LLM 設定 | P1 | 使用者自帶 API Key |

### 2.1 使用者認證

- **註冊**：Email + 密碼
- **登入**：Email/密碼 或 Google OAuth
- **個人資料**：個人文獻庫、搜尋歷史、LLM API Keys（加密儲存）

### 2.2 智慧搜尋

**輸入範例**：
```
「找 2020 年後關於 mRNA 疫苗副作用的臨床試驗」
```

**AI 處理流程**：
1. 解析使用者意圖
2. 轉換為 PubMed 查詢語法：
   ```
   ("mRNA vaccine"[Title/Abstract]) AND ("adverse effects"[MeSH])
   AND ("clinical trial"[Publication Type]) AND (2020:2025[Date])
   ```
3. 顯示轉換後的查詢（可編輯）
4. 執行搜尋並顯示結果

### 2.3 文獻庫管理

- **收藏論文** → 加入個人庫
- **建立資料夾** → 例如「博士論文參考」「COVID 專案」
- **標籤系統** → 自訂標籤如 #重要 #待讀 #方法學
- **搜尋歷史** → 可重複執行、追蹤更新

### 2.4 AI 摘要

- **單篇模式**：選一篇 → AI 產生結構化摘要（背景/方法/結果/結論）
- **多篇模式**：勾選多篇 → AI 綜合分析，找出共識與分歧

### 2.5 趨勢分析

輸入關鍵字或選擇已收藏論文，產出圖表：
- 逐年發表數量折線圖
- 熱門關鍵字文字雲
- 主要作者/機構排名

### 2.6 LLM 設定

- 支援多種 LLM：OpenAI (GPT-4o)、Anthropic (Claude)、Google (Gemini)
- 使用者自帶 API Key
- API Key 使用 AES-256 加密儲存

---

## 3. 技術架構

### 系統架構圖

```
┌─────────────────────────────────────────────────────────────────┐
│                        Next.js 14 App                           │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────────────────┐ │
│  │   Pages     │  │ Components  │  │     API Routes          │ │
│  ├─────────────┤  ├─────────────┤  ├─────────────────────────┤ │
│  │ /           │  │ SearchBar   │  │ /api/auth/*             │ │
│  │ /search     │  │ ArticleCard │  │ /api/search             │ │
│  │ /library    │  │ ArticleList │  │ /api/library/*          │ │
│  │ /analysis   │  │ Summary     │  │ /api/summarize          │ │
│  │ /settings   │  │ Charts      │  │ /api/analyze            │ │
│  └─────────────┘  └─────────────┘  └───────────┬─────────────┘ │
│                                                │               │
└────────────────────────────────────────────────┼───────────────┘
                                                 │
                    ┌────────────────────────────┼────────────────────────────┐
                    │                            │                            │
                    ▼                            ▼                            ▼
          ┌─────────────────┐         ┌─────────────────┐         ┌─────────────────┐
          │   NCBI API      │         │   LLM APIs      │         │   SQLite DB     │
          │   (PubMed)      │         │ (OpenAI/Claude) │         │   (Prisma)      │
          │                 │         │                 │         │                 │
          │ • E-utilities   │         │ • 查詢轉換       │         │ • Users         │
          │ • ESearch       │         │ • 摘要生成       │         │ • Articles      │
          │ • EFetch        │         │ • 趨勢分析       │         │ • Collections   │
          │ • ELink         │         │                 │         │ • Tags          │
          └─────────────────┘         └─────────────────┘         └─────────────────┘
```

### 技術選型

| 層級 | 技術 | 選擇原因 |
|------|------|----------|
| 框架 | Next.js 14 (App Router) | React 生態系、SSR/SSG、API Routes 整合 |
| 語言 | TypeScript | 型別安全、減少 runtime 錯誤 |
| 樣式 | Tailwind CSS + shadcn/ui | 快速開發、一致的設計系統 |
| 資料庫 | SQLite → PostgreSQL | 本地開發零配置、生產環境無痛升級 |
| ORM | Prisma | 型別安全、Migration 管理方便 |
| 認證 | NextAuth.js v5 | 支援多種 Provider、Session 管理 |
| 圖表 | Recharts | React 原生、輕量、易客製 |
| AI SDK | Vercel AI SDK | 統一介面支援多 LLM |

### 目錄結構

```
pubmed-research-assistant/
├── app/
│   ├── (auth)/
│   │   ├── login/
│   │   └── register/
│   ├── (main)/
│   │   ├── search/
│   │   ├── library/
│   │   ├── analysis/
│   │   └── settings/
│   ├── api/
│   │   ├── auth/[...nextauth]/
│   │   ├── search/
│   │   ├── library/
│   │   ├── summarize/
│   │   └── analyze/
│   ├── layout.tsx
│   └── page.tsx
├── components/
│   ├── ui/              # shadcn 元件
│   ├── search/          # 搜尋相關元件
│   ├── library/         # 文獻庫元件
│   └── charts/          # 圖表元件
├── lib/
│   ├── db.ts            # Prisma client
│   ├── pubmed.ts        # PubMed API 封裝
│   ├── llm.ts           # LLM API 封裝
│   └── utils.ts
├── prisma/
│   └── schema.prisma
└── package.json
```

---

## 4. 資料模型

### ER Diagram

```
┌─────────────────┐       ┌─────────────────┐       ┌─────────────────┐
│      User       │       │   Collection    │       │     Article     │
├─────────────────┤       ├─────────────────┤       ├─────────────────┤
│ id          PK  │───┐   │ id          PK  │   ┌───│ id          PK  │
│ email           │   │   │ userId      FK  │───┤   │ pmid            │
│ name            │   └──►│ name            │   │   │ title           │
│ passwordHash    │       │ description     │   │   │ authors         │
│ createdAt       │       │ createdAt       │   │   │ journal         │
│ updatedAt       │       │ updatedAt       │   │   │ pubDate         │
└────────┬────────┘       └─────────────────┘   │   │ abstract        │
         │                                      │   │ meshTerms       │
         │                ┌─────────────────┐   │   │ doi             │
         │                │ CollectionItem  │   │   │ createdAt       │
         │                ├─────────────────┤   │   └─────────────────┘
         │                │ id          PK  │   │
         │                │ collectionId FK │───┘
         │                │ articleId   FK  │───────►
         │                │ notes           │
         │                │ createdAt       │
         │                └─────────────────┘
         │
         │                ┌─────────────────┐       ┌─────────────────┐
         │                │      Tag        │       │   ArticleTag    │
         │                ├─────────────────┤       ├─────────────────┤
         └───────────────►│ id          PK  │◄──────│ tagId       FK  │
                          │ userId      FK  │       │ articleId   FK  │
                          │ name            │       │ userId      FK  │
                          │ color           │       └─────────────────┘
                          │ createdAt       │
                          └─────────────────┘

┌─────────────────┐       ┌─────────────────┐
│  SearchHistory  │       │    Summary      │
├─────────────────┤       ├─────────────────┤
│ id          PK  │       │ id          PK  │
│ userId      FK  │       │ userId      FK  │
│ query           │       │ articleIds      │
│ parsedQuery     │       │ content         │
│ resultCount     │       │ model           │
│ createdAt       │       │ createdAt       │
└─────────────────┘       └─────────────────┘

┌─────────────────┐
│   UserApiKey    │
├─────────────────┤
│ id          PK  │
│ userId      FK  │
│ provider        │  ← 'openai' | 'anthropic' | 'google'
│ encryptedKey    │  ← AES-256 加密儲存
│ createdAt       │
│ updatedAt       │
└─────────────────┘
```

### Prisma Schema

```prisma
model User {
  id           String    @id @default(cuid())
  email        String    @unique
  name         String?
  passwordHash String?

  collections   Collection[]
  tags          Tag[]
  searchHistory SearchHistory[]
  summaries     Summary[]
  apiKeys       UserApiKey[]
  articleTags   ArticleTag[]

  createdAt    DateTime  @default(now())
  updatedAt    DateTime  @updatedAt
}

model Article {
  id        String   @id @default(cuid())
  pmid      String   @unique
  title     String
  authors   String                  // JSON array
  journal   String
  pubDate   DateTime?
  abstract  String?
  meshTerms String?                 // JSON array
  doi       String?

  collectionItems CollectionItem[]
  articleTags     ArticleTag[]

  createdAt DateTime @default(now())
}

model Collection {
  id          String   @id @default(cuid())
  userId      String
  user        User     @relation(fields: [userId], references: [id], onDelete: Cascade)
  name        String
  description String?

  items       CollectionItem[]

  createdAt   DateTime @default(now())
  updatedAt   DateTime @updatedAt
}

model CollectionItem {
  id           String     @id @default(cuid())
  collectionId String
  collection   Collection @relation(fields: [collectionId], references: [id], onDelete: Cascade)
  articleId    String
  article      Article    @relation(fields: [articleId], references: [id])
  notes        String?

  createdAt    DateTime   @default(now())

  @@unique([collectionId, articleId])
}

model Tag {
  id        String   @id @default(cuid())
  userId    String
  user      User     @relation(fields: [userId], references: [id], onDelete: Cascade)
  name      String
  color     String   @default("#6366f1")

  articleTags ArticleTag[]

  createdAt DateTime @default(now())

  @@unique([userId, name])
}

model ArticleTag {
  id        String  @id @default(cuid())
  tagId     String
  tag       Tag     @relation(fields: [tagId], references: [id], onDelete: Cascade)
  articleId String
  article   Article @relation(fields: [articleId], references: [id])
  userId    String
  user      User    @relation(fields: [userId], references: [id], onDelete: Cascade)

  @@unique([tagId, articleId, userId])
}

model SearchHistory {
  id          String   @id @default(cuid())
  userId      String
  user        User     @relation(fields: [userId], references: [id], onDelete: Cascade)
  query       String
  parsedQuery String?
  resultCount Int      @default(0)

  createdAt   DateTime @default(now())
}

model Summary {
  id         String   @id @default(cuid())
  userId     String
  user       User     @relation(fields: [userId], references: [id], onDelete: Cascade)
  articleIds String   // JSON array of PMIDs
  content    String
  model      String   // e.g., "gpt-4o", "claude-3-opus"

  createdAt  DateTime @default(now())
}

model UserApiKey {
  id           String   @id @default(cuid())
  userId       String
  user         User     @relation(fields: [userId], references: [id], onDelete: Cascade)
  provider     String   // 'openai' | 'anthropic' | 'google'
  encryptedKey String   // AES-256 encrypted

  createdAt    DateTime @default(now())
  updatedAt    DateTime @updatedAt

  @@unique([userId, provider])
}
```

### 關鍵設計決策

| 決策 | 原因 |
|------|------|
| Article 獨立存儲 | 同一篇論文可被多人收藏，避免重複儲存 |
| ArticleTag 三方關聯 | 標籤是個人的，A 的「重要」不等於 B 的「重要」 |
| API Key 加密儲存 | 安全性考量，使用 AES-256 加密 |
| SearchHistory 保留 parsedQuery | 讓使用者看到 AI 如何轉換查詢 |

---

## 5. 頁面設計

### 頁面地圖

```
/                     → 首頁（未登入：介紹；已登入：跳轉搜尋）
├── /login            → 登入頁
├── /register         → 註冊頁
├── /search           → 🔍 智慧搜尋（主要功能頁）
├── /library          → 📚 我的文獻庫
│   └── /library/[collectionId]  → 單一資料夾內容
├── /analysis         → 📊 趨勢分析
├── /settings         → ⚙️ 個人設定
│   ├── /settings/profile    → 基本資料
│   └── /settings/api-keys   → LLM API Keys 管理
└── /article/[pmid]   → 單篇文章詳情頁
```

### 核心頁面 Wireframe

#### 搜尋頁 `/search`

```
┌─────────────────────────────────────────────────────────────────┐
│  🔬 PubMed Research Assistant                    [Library] [⚙️] │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│  ┌───────────────────────────────────────────────────────────┐  │
│  │ 🔍 用自然語言描述你要找的論文...                            │  │
│  │                                                           │  │
│  │ "找 2020 年後關於 mRNA 疫苗副作用的臨床試驗"                │  │
│  └───────────────────────────────────────────────────────────┘  │
│                                                    [搜尋]       │
│                                                                 │
│  ┌─ AI 轉換的查詢 ─────────────────────────────────────────┐   │
│  │ ("mRNA vaccine"[tiab]) AND ("adverse"[mesh]) AND ...    │   │
│  │                                            [編輯] [重查] │   │
│  └─────────────────────────────────────────────────────────┘   │
│                                                                 │
│  找到 234 篇結果                    排序: [相關性 ▼]  [篩選器]  │
│                                                                 │
│  ┌─────────────────────────────────────────────────────────┐   │
│  │ □ COVID-19 mRNA Vaccine Safety: A Systematic Review     │   │
│  │   Smith J, et al. • NEJM • 2023-05-12                   │   │
│  │   Background: The rapid deployment of mRNA vaccines...   │   │
│  │                              [收藏 ☆] [摘要 📝] [詳情 →] │   │
│  ├─────────────────────────────────────────────────────────┤   │
│  │ □ Adverse Events Following mRNA Vaccination...          │   │
│  │   ...                                                    │   │
│  └─────────────────────────────────────────────────────────┘   │
│                                                                 │
│  [已選 3 篇]              [批次收藏] [產生綜合摘要]             │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
```

#### 文獻庫頁 `/library`

```
┌─────────────────────────────────────────────────────────────────┐
│  📚 我的文獻庫                                                  │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│  資料夾                         │  全部文獻 (47)                │
│  ─────────────────────          │  ───────────────────────────  │
│  📁 全部文獻          47        │  排序: [日期 ▼] 篩選: [標籤]  │
│  📁 博士論文參考      12        │                               │
│  📁 COVID 專案        23        │  ┌─────────────────────────┐  │
│  📁 方法學參考         8        │  │ Paper Title Here...     │  │
│  ────────────────────           │  │ Authors • Journal • 2024│  │
│  [+ 新增資料夾]                 │  │ #重要 #待讀              │  │
│                                 │  │            [移除] [詳情]│  │
│  標籤                           │  ├─────────────────────────┤  │
│  ─────────────────────          │  │ Another Paper...        │  │
│  🏷️ 重要 (5)                    │  │ ...                     │  │
│  🏷️ 待讀 (12)                   │  └─────────────────────────┘  │
│  🏷️ 方法學 (8)                  │                               │
│                                 │                               │
└─────────────────────────────────────────────────────────────────┘
```

#### 趨勢分析頁 `/analysis`

```
┌─────────────────────────────────────────────────────────────────┐
│  📊 趨勢分析                                                    │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│  分析來源: [● 輸入關鍵字] [○ 從文獻庫選擇]                      │
│                                                                 │
│  ┌─────────────────────────────────────────┐                   │
│  │ mRNA vaccine                            │  [分析]           │
│  └─────────────────────────────────────────┘                   │
│                                                                 │
│  ┌─ 發表趨勢 ──────────────────────────────────────────────┐   │
│  │      📈                                                  │   │
│  │   800│                                    ╭──╮           │   │
│  │   600│                              ╭────╯  │           │   │
│  │   400│                        ╭────╯       │           │   │
│  │   200│  ╭────────────────────╯              │           │   │
│  │      └──────────────────────────────────────────         │   │
│  │        2015  2017  2019  2021  2023  2025               │   │
│  └─────────────────────────────────────────────────────────┘   │
│                                                                 │
│  ┌─ 熱門關鍵字 ────────────┐  ┌─ 主要作者 ─────────────────┐   │
│  │                         │  │ 1. Smith J.      28 papers │   │
│  │   COVID-19   efficacy   │  │ 2. Wang L.       21 papers │   │
│  │      safety   clinical  │  │ 3. Johnson M.    18 papers │   │
│  │   immunogenicity        │  │ ...                        │   │
│  └─────────────────────────┘  └────────────────────────────┘   │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
```

### 使用者流程

```
新使用者:
註冊 → 設定 LLM API Key → 開始搜尋 → 收藏論文 → 產生摘要

日常使用:
登入 → 搜尋/瀏覽文獻庫 → 閱讀/產生摘要 → 分析趨勢
```

---

## 6. 開發計畫

### 開發階段

```
Phase 1 (MVP)                Phase 2                    Phase 3
基礎功能                      完整功能                    優化擴展
─────────────────────────────────────────────────────────────────►

┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│ ✅ 專案初始化    │    │ 📊 趨勢分析      │    │ 🔔 訂閱通知     │
│ ✅ 認證系統      │    │ 🤖 多篇綜合摘要   │    │ 📱 響應式優化   │
│ ✅ 智慧搜尋      │    │ 📤 匯出功能      │    │ 🚀 效能優化     │
│ ✅ 基本文獻庫    │    │    (BibTeX/RIS)  │    │ ☁️ 雲端部署     │
│ ✅ 單篇 AI 摘要  │    │ 🏷️ 標籤系統      │    │                │
│ ✅ LLM 設定     │    │                 │    │                │
└─────────────────┘    └─────────────────┘    └─────────────────┘
```

### Phase 1 (MVP) 詳細任務

| # | 任務 | 說明 |
|---|------|------|
| 1 | 專案初始化 | Next.js 14 + TypeScript + Tailwind + shadcn/ui |
| 2 | 資料庫設置 | Prisma + SQLite schema 建立 |
| 3 | 認證系統 | NextAuth.js：Email/密碼 + Google OAuth |
| 4 | PubMed API 整合 | 封裝 NCBI E-utilities (ESearch, EFetch) |
| 5 | 智慧搜尋頁面 | 自然語言輸入 → LLM 轉換 → 搜尋執行 |
| 6 | 搜尋結果列表 | 顯示標題/作者/摘要，支援分頁 |
| 7 | 文獻庫 - 收藏 | 收藏文章、建立資料夾 |
| 8 | 文獻庫 - 列表 | 瀏覽已收藏文獻 |
| 9 | 單篇 AI 摘要 | 選擇文章 → LLM 產生結構化摘要 |
| 10 | LLM 設定頁 | 使用者輸入/管理 API Keys |

### 技術任務清單

```bash
# 1. 專案初始化
npx create-next-app@latest pubmed-assistant --typescript --tailwind --eslint --app
npx shadcn@latest init

# 2. 安裝相關套件
npm install prisma @prisma/client
npm install next-auth@beta
npm install ai openai @anthropic-ai/sdk
npm install recharts
npm install zod react-hook-form @hookform/resolvers
npm install lucide-react

# 3. 設定 Prisma
npx prisma init --datasource-provider sqlite
# 編輯 schema.prisma
npx prisma db push
```

### 風險與緩解

| 風險 | 影響 | 緩解措施 |
|------|------|----------|
| NCBI API 速率限制 | 搜尋體驗變慢 | 申請 API Key (10 req/s)、結果快取 |
| LLM API 費用 | 使用者成本顧慮 | 使用者自帶 Key、顯示預估 token 數 |
| 查詢轉換品質 | 搜尋結果不準 | 顯示轉換結果、允許手動編輯 |

### 成功指標 (MVP)

- [ ] 使用者可註冊/登入
- [ ] 使用者可用自然語言搜尋並看到結果
- [ ] 使用者可收藏論文到個人文獻庫
- [ ] 使用者可對單篇論文產生 AI 摘要
- [ ] 使用者可設定自己的 LLM API Key

---

## 附錄

### A. 相關資源

- [NCBI E-utilities Documentation](https://www.ncbi.nlm.nih.gov/books/NBK25501/)
- [PubMed MCP Server (cyanheads)](https://github.com/cyanheads/pubmed-mcp-server)
- [Next.js Documentation](https://nextjs.org/docs)
- [Vercel AI SDK](https://sdk.vercel.ai/docs)

### B. 名詞解釋

| 名詞 | 說明 |
|------|------|
| PMID | PubMed 文章的唯一識別碼 |
| MeSH | Medical Subject Headings，醫學主題詞表 |
| E-utilities | NCBI 提供的 API 服務 |
| MCP | Model Context Protocol，AI 模型與工具互動的協定 |
