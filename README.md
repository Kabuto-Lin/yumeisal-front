# 玉美商行前台系統 (YumeiSal Front-End)

玉美商行前台電商平台，採用 ASP.NET Core 5.0 架構開發的 B2B 電商解決方案。

## 📋 專案描述

本系統為玉美商行開發的前台電商平台，提供商店會員註冊、商品採購、訂單管理、會員管理等功能。系統支援多分店架構、多種配送方式及付款機制。

## 站台資訊
 - **網址**：https://yumeisal.ksi.com.tw/
 - **帳號**：czliao01
 - **密碼**：a12345678

## 🚀 技術架構

### 框架版本
- **.NET 5.0** - 主要框架
- **ASP.NET Core MVC** - Web 框架
- **Entity Framework Core** - ORM
- **SQL Server** - 資料庫

### 主要套件
- **Bootstrap 3.4.1** - 前端 UI 框架
- **Hangfire** - 背景任務排程
- **FastReport** - 報表產生
- **EPPlus** - Excel 處理
- **log4net** - 日誌記錄
- **Newtonsoft.Json** - JSON 處理

## 🏗️ 系統架構

### Areas 模組化設計
```
├── HOMEWEB/     # 首頁與會員註冊
├── SHOP/        # 商店功能模組
├── BAS/         # 基礎設定模組
├── SYS/         # 系統管理模組
└── DEMO/        # 展示模組
```

### 核心功能模組

#### 🏠 HOMEWEB (首頁模組)
- 會員註冊申請
- 基本資料填寫
- 聯絡資料維護
- 登入驗證

#### 🛍️ SHOP (商店模組)
- **會員管理**：會員中心、資料維護、分店建立
- **商品採購**：商品瀏覽、購物車、多重採購
- **訂單管理**：訂單列表、訂單查詢、驗收確認
- **結帳功能**：單一/多重結帳、付款處理
- **通知服務**：Line Notify 整合

#### 📊 BAS (基礎設定)
- 出貨分類設定 (BAS01)
- 商品分類設定 (BAS02)

#### ⚙️ SYS (系統管理)
- 系統參數設定
- 權限管理
- 程式管理 (SYSBPT010)

## 🔧 安裝與設定

### 環境需求
- **.NET 5.0 SDK**
- **SQL Server 2016** 以上版本
- **IIS 10** 或 **Kestrel** 伺服器

### 資料庫設定
1. 修改 `appsettings.json` 中的連線字串
```json
{
  "ConnectionStrings": {
    "CString1": "您的資料庫連線字串",
    "DataLogDB": "日誌資料庫連線字串"
  }
}
```

### 執行專案
```bash
# 還原套件
dotnet restore

# 編譯專案
dotnet build

# 執行專案
dotnet run
```

## 📁 主要目錄結構

```
yumeisal/
├── Areas/               # 區域模組
├── Controllers/         # 主控制器
├── Views/              # 視圖檔案
├── wwwroot/            # 靜態資源
├── App_Libs/           # 共用函式庫
├── Models/             # 資料模型
├── Services/           # 服務層
├── Resources/          # 多語系資源
├── Reports/            # 報表檔案
└── Libraries/          # 第三方函式庫
```

## 🔑 核心功能

### 會員系統
- 多層級商店架構 (總店/分店)
- 會員資料管理
- 分店申請與管理
- 出貨地點維護

### 商品採購
- 商品分類瀏覽
- 購物車功能
- 多重選擇採購
- 價格顯示控制

### 訂單處理
- 訂單建立與確認
- 配送方式選擇
- 付款方式整合
- 訂單狀態追蹤

### 系統整合
- Line Notify 通知服務
- Hangfire 背景任務
- FastReport 報表產生
- 多語系支援 (繁中/簡中)

## 🌐 Git 儲存庫

```bash
git remote add origin https://gitlab.ksi.com.tw/ksi-v7/yumei/yumeisal-front.git
```

### Git Flow 開發流程

本專案採用 Git Flow 開發模式，請遵循以下流程進行開發：

#### 分支策略
- **main** - 主分支，穩定版本
- **develop** - 開發分支，整合各功能分支
- **feature/** - 功能分支，從 develop 建立

#### 開發流程

1. **建立功能分支**
```bash
# 從 develop 分支建立新的功能分支
git checkout develop
git pull origin develop
git checkout -b feature/功能名稱
```

2. **開發與提交**
```bash
# 進行功能開發
# 提交變更
git add .
git commit -m "feat: 新增功能說明"
git push origin feature/功能名稱
```

3. **合併至 develop**
```bash
# 功能開發完成後，合併至 develop
git checkout develop
git pull origin develop
git merge feature/功能名稱
git push origin develop
```

4. **合併至 main 的策略**

   **單人維護模式：**
   ```bash
   # 直接合併至 main
   git checkout main
   git pull origin main
   git merge develop
   git push origin main
   ```

   **多人協作模式：**
   - 建立 Pull Request 從 develop 到 main
   - 通知主負責人進行測試審核
   - 主負責人測試完成後才可合併至 main

#### 提交訊息規範
- `feat:` 新增功能
- `fix:` 修復問題
- `docs:` 文件更新
- `style:` 程式碼格式調整
- `refactor:` 重構程式碼
- `test:` 測試相關
- `chore:` 其他雜項

## 部署

### Visual Studio 部署 (推薦)

#### 1. Web Deploy 部署 (一鍵部署)

**設定發佈設定檔：**

1. 在 Visual Studio 中右鍵點擊專案 → 選擇「發佈」
2. 選擇「Web 伺服器 (IIS)」→ 「Web Deploy」
3. 輸入伺服器資訊：
   ```
   伺服器: 20.89.65.164
   網站名稱: YumeiSal
   使用者名稱: 您的部署帳號
   密碼: 您的部署密碼
   目的地 URL: https://yumeisal.ksi.com.tw/
   ```
4. 點擊「驗證連線」確認設定正確
5. 點擊「儲存」建立發佈設定檔

**執行部署：**
1. 選擇發佈設定檔
2. 確認組態為「Release」
3. 點擊「發佈」按鈕
4. Visual Studio 會自動建置並部署到目標伺服器

#### IIS 部署
1. 發佈專案：`dotnet publish -c Release`
2. 將發佈檔案複製到 IIS 網站目錄
3. 設定應用程式集區使用 .NET 5.0
4. 確保 `web.config` 正確設定

### 部署前檢查清單

#### Visual Studio 部署前確認：
- [ ] 確認 `appsettings.Production.json` 設定正確
- [ ] 檢查資料庫連線字串
- [ ] 確認郵件伺服器設定
- [ ] 檢查 SSL 憑證設定
- [ ] 確認檔案上傳路徑權限

#### 部署後驗證：
- [ ] 確認網站可正常訪問
- [ ] 測試登入功能
- [ ] 檢查 Hangfire Dashboard (`/hangfire`)
- [ ] 驗證郵件發送功能
- [ ] 檢查應用程式日誌

## 👥 開發團隊

**KSI 開發團隊**
- 系統架構設計
- 功能開發與維護

## 📄 授權

本專案為 KSI 公司內部專案，請遵循公司相關使用規範。

