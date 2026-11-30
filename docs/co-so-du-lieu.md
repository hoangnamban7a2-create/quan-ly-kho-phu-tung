# Cơ sở dữ liệu

- Hệ quản trị: SQL Server LocalDB, tên CSDL `AutoPartsManagementDb` (chuỗi kết nối trong `web/appsettings.json`).
- ORM: Entity Framework Core 10, code-first.
- Khi web khởi động, `DbSeeder.SeedAsync` tạo dữ liệu mẫu và `IdentitySeeder.SeedAsync` tạo vai trò + tài khoản mẫu.

## Các bảng nghiệp vụ

```mermaid
erDiagram
    Category ||--o{ Product : "có"
    Brand ||--o{ Product : "có"
    Supplier ||--o{ Import : "cung cấp"
    Import ||--o{ ImportDetail : "gồm"
    Product ||--o{ ImportDetail : "được nhập"
    WarehouseLocation ||--o{ Product : "chứa"
    StockExport ||--o{ StockExportDetail : "gồm"
    Product ||--o{ StockExportDetail : "được xuất"
    Product ||--o{ StockMovement : "thẻ kho"
    Customer ||--o{ Order : "đặt"
    Order ||--o{ OrderDetail : "gồm"
    Product ||--o{ OrderDetail : "được bán"
    UserVehicle ||--o{ MaintenanceRecord : "bảo dưỡng"
    ChatConversation ||--o{ ConversationMessage : "gồm"
```

| Nhóm | Bảng |
|---|---|
| Hàng hoá | `Categories`, `Brands`, `Products` |
| Nhập hàng | `Suppliers`, `Imports`, `ImportDetails` |
| Kho | `WarehouseLocations` (vị trí kệ, mã Khu-Kệ-Tầng), `StockExports` + `StockExportDetails` (phiếu xuất kho), `StockMovements` (thẻ kho: mỗi lần tồn kho thay đổi là một dòng, lưu số tăng/giảm và tồn sau thay đổi) |
| Bán hàng | `Customers`, `Orders`, `OrderDetails` |
| Bảo dưỡng xe | `UserVehicles`, `MaintenanceRecords` |
| Thông báo | `Notifications` |
| Chatbot | `BotSettings`, `Faqs`, `ChatConversations`, `ConversationMessages` |
| Tài khoản | các bảng `AspNet*` của ASP.NET Identity |

Chi tiết cột xem trong `data/Models/`.

## Lịch sử migration

| Migration | Nội dung |
|---|---|
| `InitialCreate` | Tạo các bảng ban đầu |
| `AddCustomerUserId` | Liên kết khách hàng với tài khoản đăng nhập |
| `AddVehicleMaintenance` | Xe của khách và lịch bảo dưỡng |
| `RestockProducts` | Bổ sung tồn kho sản phẩm |
| `AddProductOrigin` | Thêm xuất xứ sản phẩm |
| `AddNotifications` | Bảng thông báo |
| `AddBotSettings` | Cấu hình chatbot |
| `AddChatbot` | Lưu hội thoại chatbot |
| `AddZaloChannel`, `AddZaloBotConnection`, `AddZaloChatLink` | Bot Zalo: kênh hội thoại, kết nối bot, link "Chat qua Zalo" |
| `AddBusinessHours` | Giờ làm việc của nhân viên |
| `RenameShopToHAuto` | Đổi tên cửa hàng thành H AUTO |
| `AddZaloCare` | Liên kết Zalo với tài khoản, lịch sử nhắc bảo dưỡng |
| `AddWarehouseLocationsExports` | Vị trí kệ kho, phiếu xuất kho, thẻ kho |
