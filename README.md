# AIoT Dashboard — C#/.NET + Vue 版

這是 [esp32_1](https://github.com/Bonny-sun/esp32_1)（AIoT 溫溼度智慧監測與預警系統）的技術棧展示專案：**同一份即時感測資料，改用 ASP.NET Core 8 + Vue 3 重做一次查詢顯示**。esp32_1 本體（ESP32 韌體、MQTT、Python worker/dashboard、異常偵測、AI 問答）完全不受影響——這裡只用唯讀權限連進同一個 Supabase 資料庫，純粹多一種技術棧的讀取方式。

## 為什麼做這個

求職準備用：驗證「熟悉 C#」不只是履歷上的一句話，而是真的能用 ASP.NET Core（MVC 風格的 Controller-based Web API）+ Vue 3 做出一個能查詢真實資料的小系統。刻意維持小範圍（3 個端點），不重做 esp32_1 的異常偵測、AI Agent/RAG、機器學習預測等功能——那些已經在 Python 版本證明過了，這裡要證明的是另一套技術棧的基礎能力。

## 架構

```
backend/AiotDashboard.Api/     ASP.NET Core 8 Web API（Controller → Service → DbContext 分層）
  Controllers/                 路由 + HTTP 狀態碼，不直接碰資料庫
  Services/                    商業邏輯（含輸入夾限、404 判斷）
  Models/                      對應 esp32_1 既有資料表的 EF Core 實體
  DTOs/                        API 實際回傳的格式，跟資料庫欄位脫鉤
  Data/AppDbContext.cs         唯讀資料庫連線

frontend/                      Vue 3 + Vite + vue-router + ECharts
  src/api.js                   唯一知道後端網址/路由的地方
  src/views/DashboardView.vue  主頁面
  src/components/              裝置選單、即時讀值卡片、歷史趨勢圖
```

### 擴充性

- Controller/Service/DbContext 分層：之後要加新查詢（例如異常清單以外的其他端點），只是多一組 Service/Controller，不動既有程式
- API 路由版本化（`/api/v1/...`）
- DTO 跟 EF Entity 分開：資料庫欄位怎麼變，API 合約可以不變
- 前端已用 Vue Router（即使目前只有一頁），之後加頁面不用重新搭骨架

### 資安

- **最小權限**：資料庫連線用 esp32_1 既有的 `powerbi_reader` 角色（`sql/14_powerbi_reporting_role.sql`）——只是 `anon` 的成員，沒有任何自己的權限，跟公開 dashboard 的匿名金鑰能看到的資料完全一樣，這個 API 的任何程式錯誤都不可能寫壞或讀到不該讀的資料
- **參數化查詢**：EF Core 預設防 SQL Injection，程式裡沒有任何字串拼接 SQL
- **CORS 白名單**：只允許設定好的前端網域，不開放給任何網站呼叫（`ALLOWED_ORIGINS` 環境變數）
- **輸入驗證**：查詢時數（`hours`）會被夾限在 1~720 小時之間，不管呼叫端傳什麼
- **速率限制**：每個 IP 每分鐘最多 60 次請求（`AddRateLimiter`），避免被打爆
- **錯誤處理**：正式環境只回傳通用錯誤訊息，不洩漏內部例外/堆疊/SQL 細節
- **沒有任何密鑰寫進程式碼或提交進 repo**：連線字串、CORS 來源都只能用環境變數設定，程式啟動時找不到連線字串會直接拒絕啟動（fail fast），不會悄悄用假值跑起來

## 本機開發

### 後端
```bash
cd backend/AiotDashboard.Api
export ConnectionStrings__Default="Host=...;Database=...;Username=powerbi_reader;Password=..."
export ALLOWED_ORIGINS="http://localhost:5173"
dotnet run
```
- Swagger 文件：`http://localhost:5048/swagger`
- 連線字串用 esp32_1 Supabase 專案裡 `powerbi_reader` 角色的密碼（參見 esp32_1 `sql/14_powerbi_reporting_role.sql` 的說明；如果這個角色還沒設密碼，要先在 Supabase SQL Editor 跑 `alter role powerbi_reader with password '...'`）

### 前端
```bash
cd frontend
cp .env.example .env.local   # 填入後端網址
npm install
npm run dev
```

## 部署

`Dockerfile`（repo 根目錄）用多階段 build：先編譯 Vue 前端成靜態檔，再把它複製進 ASP.NET Core 後端的 `wwwroot`，最後產出單一可部署的 image（後端同時提供 API 和前端靜態檔，`Program.cs` 用 `MapFallbackToFile` 讓 Vue Router 的前端路由也能正常運作）。

部署到 Render（Web Service，Runtime 選 Docker）：

- Repository：`Bonny-sun/aiot-dotnet-dashboard`，Dockerfile Path：`Dockerfile`
- 環境變數（在 Render 的 Dashboard 設定，絕不進 repo）：
  - `ConnectionStrings__Default`：連到 Supabase 的 Postgres 連線字串，用 `powerbi_reader` 這個唯讀角色（見 `esp32_1/sql/14_powerbi_reporting_role.sql`）
  - `ALLOWED_ORIGINS`：允許的前端來源（同一個 container 服務前後端時通常不需要額外設定，CORS 主要是給本機開發用的）
  - `ASPNETCORE_ENVIRONMENT`：`Production`
