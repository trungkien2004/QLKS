# Hệ thống Quản lý Khách sạn (QLKS)
C# WinForms + SQL Server | ADO.NET

## Mô tả
Ứng dụng quản lý khách sạn được xây dựng bằng C# WinForms, 
kết nối SQL Server qua ADO.NET.

## Chức năng chính
- Quản lý phòng và khách hàng
- Tìm kiếm thông tin theo mã phòng và tên khách hàng
- Thanh toán tự động: tính tiền theo ngày lưu trú
- In hóa đơn thanh toán qua Crystal Reports
- Bảo mật: parameterized query chống SQL Injection

## Công nghệ sử dụng
- C# WinForms
- SQL Server
- ADO.NET
- Crystal Reports

## Cơ sở dữ liệu
- Bảng PHONG: mã phòng, đơn giá, số giường , tình trạng phòng
- Bảng KHACHHANG: mã khách, họ tên, số CMND, ngày đến, mã phòng, số ngày lưu trú, thành tiền
