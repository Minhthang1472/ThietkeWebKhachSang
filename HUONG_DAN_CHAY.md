# Hướng dẫn chạy dự án Quản lý khách sạn

Dự án này là một hệ thống quản lý khách sạn bao gồm:
- **Backend**: ASP.NET Core Web API, sử dụng SQL Server.
- **Frontend**: React (Vite) sử dụng Ant Design.

---

## 1. Yêu cầu hệ thống
- **.NET SDK** (phiên bản 8.0 trở lên).
- **Node.js** (phiên bản 18 trở lên).
- **SQL Server** (Khuyên dùng SQL Server Express).

---

## 2. Cài đặt Backend
Di chuyển vào thư mục `backend`:
```powershell
cd backend
```

### Bước 1: Cấu hình Database
Mở file `appsettings.json` và kiểm tra chuỗi kết nối:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=HotelManagementDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```
*Lưu ý: Nếu bạn dùng SQL Server instance khác, hãy đổi `.\\SQLEXPRESS` thành tên server của bạn.*

### Bước 2: Cập nhật Database (Migrations)
Chạy lệnh sau để tạo database và các bảng:
```powershell
dotnet ef database update
```
*(Nếu chưa cài công cụ EF Core, hãy chạy: `dotnet tool install --global dotnet-ef`)*

### Bước 3: Chạy Backend
```powershell
dotnet run
```
Backend sẽ mặc định chạy tại: `https://localhost:5001` hoặc `http://localhost:5000` (Kiểm tra log console). Bạn có thể truy cập `/swagger` để xem tài liệu API.

---

## 3. Cài đặt Frontend
Mở một terminal mới và di chuyển vào thư mục `frontend`:
```powershell
cd frontend
```

### Bước 1: Cài đặt thư viện
```powershell
npm install
```

### Bước 2: Chạy Frontend
```powershell
npm run dev
```
Frontend sẽ chạy tại: `http://localhost:5173` (hoặc cổng khác nếu 5173 đã bị chiếm).

---

## 4. Các lưu ý quan trọng
1. **Dữ liệu mẫu**: Bạn có file `mock_vouchers.sql` ở thư mục gốc. Sau khi database được tạo, bạn có thể chạy script này trong SQL Server Management Studio (SSMS) để thêm dữ liệu mẫu.
2. **JWT**: Hệ thống có sử dụng JWT Authentication. Key bí mật đã được cấu hình sẵn trong `appsettings.json`.
3. **CORS**: Backend đã được mở CORS để cho phép Frontend truy cập.

---

## Cấu trúc thư mục chính
- `backend/Controllers`: Xử lý logic API.
- `backend/Models`: Định nghĩa thực thể database.
- `frontend/src/pages`: Giao diện các chức năng.
- `frontend/src/api`: Các hàm gọi API tới Backend.
