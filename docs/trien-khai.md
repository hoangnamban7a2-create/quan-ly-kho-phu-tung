# Triển khai lên Internet (Azure)

Đưa web lên **Azure App Service** và database lên **Azure SQL Database**. Sinh viên đăng ký **Azure for Students** bằng email trường để được tín dụng miễn phí, không cần thẻ tín dụng.

Sau khi làm xong, mỗi lần `git push` lên nhánh `main`, GitHub Actions tự build và cập nhật web.

---

## Bước 1. Đăng ký Azure for Students

1. Vào https://azure.microsoft.com/free/students → **Start free**.
2. Đăng nhập bằng email sinh viên (`@hutech.edu.vn`) và xác minh.
3. Xong sẽ vào được **Azure Portal**: https://portal.azure.com

## Bước 2. Tạo database (Azure SQL)

1. Portal → ô tìm kiếm gõ **SQL databases** → **Create**.
2. Điền:
   - **Resource group:** tạo mới `hauto-rg`
   - **Database name:** `AutoPartsManagementDb`
   - **Server:** *Create new*, đặt tên (vd `hauto-sql-<tên-bạn>`), Location **Southeast Asia**
   - **Authentication:** *Use SQL authentication*, đặt **tài khoản admin và mật khẩu** (ghi lại, không đưa vào code)
   - Nếu có lựa chọn **"Apply offer" (Free offer)** thì chọn để dùng database miễn phí.
3. Tab **Networking:** *Public endpoint*, bật **Allow Azure services and resources to access this server** = **Yes**.
4. **Review + create** → **Create**.
5. Mở database vừa tạo → **Connection strings** → tab **ADO.NET** → chép chuỗi kết nối, thay `{your_password}` bằng mật khẩu ở bước 2.

## Bước 3. Tạo web (App Service)

1. Portal → tìm **App Services** → **Create** → **Web App**.
2. Điền:
   - **Resource group:** `hauto-rg`
   - **Name:** vd `hauto-<tên-bạn>` (sẽ thành `https://hauto-<tên-bạn>.azurewebsites.net`)
   - **Publish:** Code
   - **Runtime stack:** **.NET 10**
   - **Operating System:** Windows
   - **Region:** Southeast Asia
   - **Pricing plan:** **Basic B1** (chạy ổn định, trừ vào tín dụng sinh viên). Gói **Free F1** cũng chạy được nhưng chậm và giới hạn 60 phút CPU mỗi ngày.
3. **Review + create** → **Create**.

## Bước 4. Khai báo cấu hình (không đưa mật khẩu vào code)

Mở Web App → **Settings** → **Environment variables**:

| Tab | Tên | Giá trị |
|---|---|---|
| **Connection strings** | `DefaultConnection` (Type: **SQLAzure**) | chuỗi kết nối ở Bước 2.5 |
| App settings | `Anthropic__ApiKey` | *(tùy chọn)* khóa Claude nếu muốn bật AI |

Bấm **Apply** để lưu.

## Bước 5. Nối GitHub để tự deploy

1. Web App → **Deployment Center**.
2. **Source:** GitHub → đăng nhập GitHub → chọn:
   - Organization: `hoangnamban7a2-create`
   - Repository: `quan-ly-kho-phu-tung`
   - Branch: `main`
3. **Save**. Azure tự thêm file workflow vào thư mục `.github/workflows/` của repo và chạy build lần đầu.
4. Theo dõi ở tab **Actions** trên GitHub. Khi có dấu ✅ là xong.
5. Workflow tự tạo nhắm vào `.csproj` đầu tiên tìm thấy. Nếu build sai project, sửa bước `dotnet publish` trong file workflow thành:
   ```
   dotnet publish web/AutoPartsManagement.Web.csproj -c Release -o ${{env.DOTNET_ROOT}}/myapp
   ```

## Bước 6. Kiểm tra

1. Mở `https://<tên-web>.azurewebsites.net`. Lần đầu mất khoảng 30 giây do web tự tạo bảng và dữ liệu mẫu.
2. Đăng nhập `admin` / `Admin@123` và `user` / `User@123`, thử: tìm phụ tùng, đặt hàng, xử lý đơn, nhập kho, xuất kho, vị trí kệ, thẻ kho.
3. Ghi link vào mục **Demo online** trong `README.md`.

## Bước 7 (tùy chọn). Bot Zalo không cần ngrok

Web đã có địa chỉ https cố định, nên vào **Admin → Zalo**, dán Bot Token và địa chỉ `https://<tên-web>.azurewebsites.net` rồi bấm **Kết nối**.

---

## Xử lý sự cố

| Hiện tượng | Cách xử lý |
|---|---|
| Trang báo lỗi 500.30 hoặc không mở được | Web App → **Log stream** xem lỗi. Hay gặp nhất: sai chuỗi kết nối hoặc database chưa cho phép Azure truy cập (Bước 2.3) |
| Không đăng nhập được, báo lỗi database | Kiểm tra mật khẩu trong chuỗi kết nối; SQL Server → **Networking** đã bật "Allow Azure services" |
| Upload ảnh báo lỗi | Web App → Environment variables, thêm `WEBSITE_RUN_FROM_PACKAGE` = `0`, rồi deploy lại |
| Lần đầu mở rất chậm | Bình thường với gói Free; gói B1 bật **Always on** (Configuration → General settings) |

**Lưu ý:** ảnh do Admin upload sau khi deploy nằm trên máy chủ Azure; lần deploy sau có thể bị ghi đè. Ảnh mẫu (42 ảnh) nằm trong git nên luôn có.
