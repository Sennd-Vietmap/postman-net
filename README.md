# PROJECT PLAN: WINFORMS API CLIENT (POSTMAN ALTERNATIVE)
**Role:** Business Analyst (BA)  
**Platform:** .NET Core WinForms (Native AOT)  
**Core Value:** Siêu nhẹ, Tương thích Script Postman, Chuyên dụng cho Automation.

---

## I. MỤC TIÊU DỰ ÁN (PROJECT OBJECTIVES)
1.  **Performance:** Khởi động dưới 1 giây, tiêu thụ RAM < 100MB (Tận dụng **Native AOT**).
2.  **Compatibility:** Cho phép Import 100% dữ liệu từ Postman (Collections, Environments).
3.  **Automation:** Cung cấp giải pháp chạy Test tự động qua cả GUI và CLI.
4.  **Extensibility:** Hỗ trợ hệ thống biến (Variables) và Scripting tương đồng với Postman để giảm chi phí học tập.

---

## II. PHÂN HỆ CHỨC NĂNG (FUNCTIONAL MODULES)

### 1. Request Engine & UI
* **Method Support:** GET, POST, PUT, DELETE, PATCH, v.v.
* **Body Editor:** Hỗ trợ JSON, Form-data, x-www-form-urlencoded, và Binary.
* **Response Viewer:** * Render JSON/XML có syntax highlighting.
    * Hiển thị thông tin Metadata: Status Code, Response Time, Payload Size.
* **Tab Management:** Cho phép mở nhiều request cùng lúc như một trình duyệt.

### 2. Variable & Environment System
Hệ thống quản lý biến đa tầng (Variable Scopes):
* **Global Variables:** Biến dùng chung cho toàn bộ ứng dụng.
* **Environment Variables:** Các bộ biến theo môi trường (Dev, Staging, Production).
* **Collection Variables:** Biến cục bộ trong một nhóm API.
* **Dynamic Variables:** Hỗ trợ tự động tạo dữ liệu (`{{$guid}}`, `{{$timestamp}}`, `{{$randomInt}}`).

### 3. Scripting Engine (Postman Migration)
Đây là tính năng cốt lõi để thu hút người dùng từ Postman:
* **Sandbox JavaScript:** Tích hợp engine **Jint** hoặc **ClearScript** (V8) để chạy logic JS ngay trong app C#.
* **Postman API Compatibility:** Tái tạo lại object `pm.*`:
    * `pm.environment.set/get()`
    * `pm.test("Name", function() { ... })`
    * `pm.expect(actual).to.be.visual(expected)`
* **Pre-request Scripts:** Xử lý dữ liệu, tạo chữ ký (Signature) trước khi gửi request.
* **Tests Scripts:** Kiểm tra kết quả sau khi nhận response và cập nhật trạng thái biến.

### 4. Automation & Testing
* **Collection Runner:** Giao diện chạy tuần tự một tập hợp các Request.
* **Test Reporter:** Xuất báo cáo kết quả (Pass/Fail) dưới dạng Dashboard trực quan.
* **CLI Runner:** Một file `.exe` độc lập (Console App) để chạy test trong pipeline CI/CD (giống Newman).

---

## III. CHIẾN LƯỢC DI TRÚ (MIGRATION STRATEGY)

| Tính năng | Giải pháp thực hiện |
| :--- | :--- |
| **Import Postman** | Đọc file JSON chuẩn Schema V2.1 của Postman. |
| **Script Conversion** | Giữ nguyên cú pháp Javascript, map các hàm `pm.*` sang các hàm tương ứng trong C# Sandbox. |
| **Data Storage** | Sử dụng **SQLite** hoặc **LiteDB** để lưu trữ local tương ứng với cấu trúc Collection của Postman. |

---

## IV. CẤU TRÚC CÔNG NGHỆ (TECH STACK)

* **UI Framework:** WinForms (.NET 8/9).
* **Compiler:** **Native AOT** (Publish ra một file `.exe` duy nhất, không cần cài .NET Runtime).
* **Script Engine:** **Jint** (Nhẹ, tương thích tốt với AOT) hoặc **ClearScript**.
* **Code Editor Component:** **WebView2** nhúng **Monaco Editor** (nhân của VS Code).
* **Networking:** `IHttpClientFactory` với tùy biến Handler để can thiệp sâu vào Header/Cookie.

---

## V. LỘ TRÌNH PHÁT TRIỂN (ROADMAP)

### Giai đoạn 1: Foundation (Tháng 1)
* Xây dựng UI Layout cơ bản (Sidebar, Request/Response Panel).
* Hoàn thiện Request Engine xử lý GET/POST và hiển thị JSON.
* Cấu hình Native AOT để đảm bảo project luôn ở trạng thái "Siêu nhẹ".

### Giai đoạn 2: Scripting & Variables (Tháng 2)
* Tích hợp JS Engine và xây dựng Sandbox cho object `pm`.
* Hoàn thiện trình quản lý Environments.
* Phát triển Module Import từ Postman.

### Giai đoạn 3: Automation & CLI (Tháng 3)
* Xây dựng Collection Runner (GUI).
* Đóng gói CLI Tool phục vụ Automation Test.
* Viết tài liệu hướng dẫn chuyển đổi từ Postman sang.

---

## VI. ĐÁNH GIÁ RỦI RO

> [!CAUTION]
> **Rủi ro kỹ thuật:** Việc hỗ trợ 100% các thư viện Javascript mà Postman đang dùng (như `crypto-js`, `ajv`) trong sandbox có thể gây khó khăn.  
> **Giải pháp:** Tích hợp sẵn các thư viện JS phổ biến này vào thẳng bộ cài của ứng dụng.