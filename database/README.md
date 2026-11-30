# Script cơ sở dữ liệu

| File | Nội dung |
|---|---|
| `AutoPartsManagementDb.sql` | Tạo toàn bộ bảng, khóa, chỉ mục (31 bảng) của SQL Server. Sinh từ các migration EF Core trong `data/Migrations/` |

## Cách dùng

**Cách 1 (khuyên dùng): để web tự tạo.** Web chạy lần đầu sẽ tự áp dụng migration, tạo dữ liệu mẫu (danh mục, hãng, nhà cung cấp, 42 phụ tùng, vị trí kệ) và tài khoản demo. Không cần chạy script.

**Cách 2: chạy script bằng tay.** Mở SQL Server Management Studio (hoặc Azure Data Studio), tạo database trống, mở file `AutoPartsManagementDb.sql` rồi bấm Execute. Script viết dạng *idempotent*: chạy lại nhiều lần không lỗi, bảng nào có rồi thì bỏ qua. Dữ liệu mẫu và tài khoản demo vẫn do web tạo khi khởi động.

## Tạo lại script sau khi thêm migration

```powershell
dotnet ef migrations script --idempotent --project data --startup-project web --output database/AutoPartsManagementDb.sql
```
