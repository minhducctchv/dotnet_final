# Thư mục `scripts/` — Lưu script SQL của đề thi

Khi nhận tài nguyên thi, hãy chép file `.sql` tạo cơ sở dữ liệu vào thư mục này để dễ quản lý.

## Cách chạy nhanh file `.sql` trên SQL Server

### Cách 1: Dùng IntelliJ IDEA / Rider / DataGrip (Tab Database)
1. Mở tab **Database** → kết nối tới `localhost:1433` (`sa` / mật khẩu trong `appsettings.json`, bật `trustServerCertificate=true`).
2. Mở file `.sql` trong thư mục `scripts/` này → nhấn nút **Run (▶)** để tạo Database và các bảng.

### Cách 2: Dùng Docker `sqlcmd` trên Terminal
Thay `<TEN_CONTAINER>` (ví dụ `sqlserver-local`) và `<TEN_FILE.sql>` bằng tên thật:

```bash
docker cp scripts/<TEN_FILE.sql> <TEN_CONTAINER>:/tmp/exam.sql
docker exec -it <TEN_CONTAINER> /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "Cud@123456" -C -i /tmp/exam.sql
```

> Lưu ý: Một số bản SQL Server Docker cũ dùng đường dẫn `/opt/mssql-tools/bin/sqlcmd` thay cho `/opt/mssql-tools18/bin/sqlcmd`.
