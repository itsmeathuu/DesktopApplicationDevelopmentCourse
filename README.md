# 🛍️ Sales Management System — WinForms Desktop App

<div align="center">

![CSharp](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![WinForms](https://img.shields.io/badge/WinForms-.NET_4.7.2-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual_Studio-2022-5C2D91?style=for-the-badge&logo=visualstudio&logoColor=white)
![Architecture](https://img.shields.io/badge/Architecture-3--Layer-blue?style=for-the-badge)
![License](https://img.shields.io/badge/License-MIT-yellow?style=for-the-badge)

A desktop application built with **WinForms + SQL Server** to support sales management, inventory tracking, and customer management for a fashion retail store — following a clean **3-layer architecture**.

</div>

---

## 📌 Table of Contents

- [Overview](#overview)
- [Features](#features)
- [System Architecture](#system-architecture)
- [Project Structure](#project-structure)
- [Data Description](#data-description)
- [Getting Started](#getting-started)
- [Screenshots](#screenshots)

---

## Overview

The system helps staff and administrators manage the entire sales workflow from a centralized interface, including:

- ✅ Full **CRUD** operations for all core business entities
- ✅ Transparent **sales** and **inventory** management processes
- ✅ **User-friendly** interface designed for internal users
- ✅ **Role-based access control** — Admin / User

---

## Features

### 🔐 Authentication & Authorization
- `admin` account — full access to all features
- `user` account — limited to core business operations

### 📦 Product Category & Product Management
- Add, edit, delete, and search products
- Input validation and error handling

### 🏭 Inventory Management (Import / Export)
- Create import receipts and import details
- Create export notes and export details
- Track total value per receipt

### 🧾 Invoice Management
- Create invoices, add products, apply promotions
- **Print invoices** directly from the application

### 👥 Customer, Staff & Account Management
- Update customer and employee information
- Manage login accounts and role assignments

### 🔄 Return & Exchange Management
- Record return slips with reasons and requests
- Retrieve return history and **print return slips**

---

## System Architecture

| Layer | Role |
|---|---|
| **UI / WinForms** | User interface and form interactions |
| **BLL** | Business logic, validation, and rule enforcement |
| **DAL** | Database queries and operations with SQL Server |
| **DTO** | Data transfer objects passed between layers |

---

## Project Structure

```
DESKTOP_N1/
├── DoAnCuoiKy_DESKTOP/     # WinForms UI layer
├── BLL/                    # Business Logic Layer
├── DAL/                    # Data Access Layer
├── DTO/                    # Data Transfer Objects
└── SQLN1/                  # Database setup scripts
```

---

## Data Description

### Core Entities

| Entity | Description | Key Fields |
|---|---|---|
| **LoaiSanPham** | Product category | `MaLoai`, `TenLoai` |
| **SanPham** | Product information | `MaSP`, `TenSP`, `DVTinh`, `MauSac`, `Size`, `GiaBan`, `SoLuong`, `MaLoai` |
| **NhanVien** | Employee information | `MaNV`, `TenNV`, `NgSinhNV`, `GioiTinh`, `CMND`, `DiaChi`, `SDT`, `MaChucVu` |
| **KhachHang** | Customer information | `MaKH`, `TenKH`, `NgaySinhKH`, `GioiTinh`, `DiaChi`, `SDT` |
| **HoaDon** | Sales invoice | `MaHD`, `NgayTaoHD`, `TriGia`, `KhuyenMai`, `TongTien`, `GhiChu`, `MaKH`, `MaNV` |
| **PhieuNhap** | Import receipt | `MaNhap`, `NhaCungCap`, `NgayNhap`, `TongGiaTriNhap` |
| **PhieuXuat** | Export note | `MaXuat`, `NgayXuat`, `TongGiaTriXuat` |
| **PhieuDoiTra** | Return slip | `MaPDT`, `NgLap`, `SoLuongDoi`, `TongTien`, `MaSP`, `MaHD`, `MaNV`, `LyDoDoiTra`, `YeuCauDoiTra` |
| **TaiKhoan** | Login account | `MaNV`, `TaiKhoan`, `MatKhau`, `PhanQuyen` |

### Key Relationships

- `LoaiSanPham` 1 — N `SanPham`
- `SanPham` 1 — N `ChiTietPhieuNhap`
- `SanPham` 1 — N `ChiTietPhieuXuat`
- `SanPham` 1 — N `ChiTietHoaDon`
- `HoaDon` 1 — N `ChiTietHoaDon`
- `HoaDon` 1 — N `PhieuDoiTra`
- `NhanVien` 1 — N `HoaDon`
- `NhanVien` 1 — N `TaiKhoan`
- `KhachHang` 1 — N `HoaDon`

---

## Getting Started

### Prerequisites

| Tool | Version |
|---|---|
| Visual Studio | 2019 or 2022 |
| .NET Framework | 4.7.2 |
| SQL Server | Any |

### Steps

**1. Open the solution**
```
DESKTOP_N1/FINAL/DoAnCuoiKy_DESKTOP.sln
```

**2. Set up the database** — run the following script in SQL Server Management Studio:
```
SQLN1/SQLN1.sql
```

**3. Update the connection string** in `DAL/DataProvider.cs` if your server name or database name differs:
```csharp
string connectionString = "Server=YOUR_SERVER;Database=QLBH_NHOM1;Trusted_Connection=True;";
```

> ⚠️ **Note:** `SQLN1.sql` creates a database named `QLBHN1`, while `DataProvider.cs` points to `QLBH_NHOM1`. Make sure to sync the database name before running.

**4. Build & Run** the application (`F5` in Visual Studio)

---

## Screenshots

### 🏗️ Architecture & Design

<table>
  <tr>
    <td align="center" width="50%">
      <img src="docs/ArchitectureStoreDiagram.jpg" width="100%" alt="Store Architecture Diagram"/>
      <br/><sub><b>Store Architecture Diagram</b></sub>
    </td>
    <td align="center" width="50%">
      <img src="docs/ArchitectureLinkScreen .jpg" width="100%" alt="Screen Navigation Diagram"/>
      <br/><sub><b>Screen Navigation Diagram</b></sub>
    </td>
  </tr>
  <tr>
    <td align="center" colspan="2">
      <img src="docs/DescribeData.jpg" width="80%" alt="Data Description"/>
      <br/><sub><b>Data Description</b></sub>
    </td>
  </tr>
</table>

---

### 🔐 Login & Dashboard

<table>
  <tr>
    <td align="center" width="50%">
      <img src="docs/FormLogin.jpg" width="100%" alt="Login Form"/>
      <br/><sub><b>Login Form</b></sub>
    </td>
    <td align="center" width="50%">
      <img src="docs/FormDashboard.jpg" width="100%" alt="Dashboard"/>
      <br/><sub><b>Main Dashboard</b></sub>
    </td>
  </tr>
</table>

---

### 📦 Product & Inventory Management

<table>
  <tr>
    <td align="center" width="50%">
      <img src="docs/FormCategory.jpg" width="100%" alt="Category Management"/>
      <br/><sub><b>Product Category Management</b></sub>
    </td>
    <td align="center" width="50%">
      <img src="docs/FormProduct.jpg" width="100%" alt="Product Management"/>
      <br/><sub><b>Product Management</b></sub>
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <img src="docs/FormReceipt.jpg" width="100%" alt="Import Receipt"/>
      <br/><sub><b>Import Receipt Management</b></sub>
    </td>
    <td align="center" width="50%">
      <img src="docs/FormDeliveryNote.jpg" width="100%" alt="Export Note"/>
      <br/><sub><b>Export Note Management</b></sub>
    </td>
  </tr>
</table>

---

### 🧾 Invoice & Returns

<table>
  <tr>
    <td align="center" width="50%">
      <img src="docs/FormInvoice.jpg" width="100%" alt="Invoice Management"/>
      <br/><sub><b>Invoice Management</b></sub>
    </td>
    <td align="center" width="50%">
      <img src="docs/FormReturn.jpg" width="100%" alt="Return Management"/>
      <br/><sub><b>Return & Exchange Management</b></sub>
    </td>
  </tr>
</table>

---

### 👥 Staff & Account Management

<table>
  <tr>
    <td align="center" width="33%">
      <img src="docs/FormCustomer.jpg" width="100%" alt="Customer Management"/>
      <br/><sub><b>Customer Management</b></sub>
    </td>
    <td align="center" width="33%">
      <img src="docs/FormStaff.jpg" width="100%" alt="Staff Management"/>
      <br/><sub><b>Staff Management</b></sub>
    </td>
    <td align="center" width="33%">
      <img src="docs/FormAccount.jpg" width="100%" alt="Account Management"/>
      <br/><sub><b>Account Management</b></sub>
    </td>
  </tr>
</table>

---

## 📝 Development Notes

The project currently focuses on **sales operations** and **inventory management**. Planned future enhancements:

- 📊 Revenue & inventory reports
- 📈 Visual statistics dashboard
- 🖨️ Advanced print integration
- 💳 Electronic payment integration