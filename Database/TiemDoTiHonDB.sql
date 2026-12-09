/* 
       Email   : admin@tiemdotihon.vn
       Mật khẩu: Admin@123
 */

IF DB_ID(N'TiemDoTiHonDB') IS NULL
    CREATE DATABASE TiemDoTiHonDB;
GO

USE TiemDoTiHonDB;
GO

/* Xóa các bảng bán hàng cũ (theo thứ tự khóa ngoại) */
IF OBJECT_ID(N'dbo.ChiTietDonHang', N'U') IS NOT NULL DROP TABLE dbo.ChiTietDonHang;
IF OBJECT_ID(N'dbo.DonHang',        N'U') IS NOT NULL DROP TABLE dbo.DonHang;
IF OBJECT_ID(N'dbo.SanPham',        N'U') IS NOT NULL DROP TABLE dbo.SanPham;
IF OBJECT_ID(N'dbo.DanhMuc',        N'U') IS NOT NULL DROP TABLE dbo.DanhMuc;
GO

/* Bảng Người dùng (giữ dữ liệu cũ)*/
IF OBJECT_ID(N'dbo.NguoiDung', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.NguoiDung (
        MaNguoiDung  INT IDENTITY(1,1) CONSTRAINT PK_NguoiDung PRIMARY KEY,
        HoTen        NVARCHAR(100) NOT NULL,
        Email        NVARCHAR(150) NOT NULL CONSTRAINT UQ_NguoiDung_Email UNIQUE,
        MatKhauHash  NVARCHAR(255) NOT NULL,
        VaiTro       NVARCHAR(20)  NOT NULL CONSTRAINT DF_NguoiDung_VaiTro DEFAULT N'KhachHang'
                     CONSTRAINT CK_NguoiDung_VaiTro CHECK (VaiTro IN (N'Admin', N'KhachHang')),
        NgayTao      DATETIME2     NOT NULL CONSTRAINT DF_NguoiDung_NgayTao DEFAULT SYSDATETIME()
    );
END
GO
IF COL_LENGTH(N'dbo.NguoiDung', N'SoDienThoai') IS NULL
    ALTER TABLE dbo.NguoiDung ADD SoDienThoai NVARCHAR(15) NULL;
IF COL_LENGTH(N'dbo.NguoiDung', N'DiaChi') IS NULL
    ALTER TABLE dbo.NguoiDung ADD DiaChi NVARCHAR(300) NULL;
GO

/* ---------- Bảng Danh mục ---------- */
CREATE TABLE dbo.DanhMuc (
    MaDanhMuc   INT IDENTITY(1,1) CONSTRAINT PK_DanhMuc PRIMARY KEY,
    TenDanhMuc  NVARCHAR(100) NOT NULL CONSTRAINT UQ_DanhMuc_Ten UNIQUE,
    MoTa        NVARCHAR(200) NULL,
    ThuTu       INT NOT NULL CONSTRAINT DF_DanhMuc_ThuTu DEFAULT 0
);
GO

/* ---------- Bảng Sản phẩm ---------- */
CREATE TABLE dbo.SanPham (
    MaSanPham   INT IDENTITY(1,1) CONSTRAINT PK_SanPham PRIMARY KEY,
    TenSanPham  NVARCHAR(150) NOT NULL,
    MoTa        NVARCHAR(2000) NULL,
    GiaBan      DECIMAL(18,0) NOT NULL CONSTRAINT CK_SanPham_GiaBan CHECK (GiaBan >= 0),
    GiaGoc      DECIMAL(18,0) NULL,          -- có giá gốc > giá bán => đang giảm giá
    SoLuongTon  INT           NOT NULL CONSTRAINT DF_SanPham_SoLuongTon DEFAULT 0
                CONSTRAINT CK_SanPham_SoLuongTon CHECK (SoLuongTon >= 0),
    DaBan       INT           NOT NULL CONSTRAINT DF_SanPham_DaBan DEFAULT 0,
    MauSac      NVARCHAR(50)  NULL,
    KichCo      NVARCHAR(100) NULL,          -- danh sách size, cách nhau dấu phẩy: S,M,L,XL
    ChatLieu    NVARCHAR(100) NULL,
    HinhAnh     NVARCHAR(300) NULL,
    NoiBat      BIT           NOT NULL CONSTRAINT DF_SanPham_NoiBat DEFAULT 0,
    MaDanhMuc   INT           NOT NULL
                CONSTRAINT FK_SanPham_DanhMuc REFERENCES dbo.DanhMuc(MaDanhMuc),
    NgayTao     DATETIME2     NOT NULL CONSTRAINT DF_SanPham_NgayTao DEFAULT SYSDATETIME(),
    CONSTRAINT CK_SanPham_GiaGoc CHECK (GiaGoc IS NULL OR GiaGoc >= GiaBan)
);
GO

/* ---------- Bảng Đơn hàng ---------- */
CREATE TABLE dbo.DonHang (
    MaDonHang     INT IDENTITY(1000,1) CONSTRAINT PK_DonHang PRIMARY KEY,
    MaNguoiDung   INT NULL CONSTRAINT FK_DonHang_NguoiDung REFERENCES dbo.NguoiDung(MaNguoiDung) ON DELETE SET NULL,
    HoTenNhan     NVARCHAR(100) NOT NULL,
    SoDienThoai   NVARCHAR(15)  NOT NULL,
    DiaChiGiao    NVARCHAR(300) NOT NULL,
    GhiChu        NVARCHAR(500) NULL,
    TamTinh       DECIMAL(18,0) NOT NULL,
    PhiVanChuyen  DECIMAL(18,0) NOT NULL,
    TongTien      DECIMAL(18,0) NOT NULL,
    PhuongThucThanhToan NVARCHAR(20) NOT NULL CONSTRAINT DF_DonHang_PTTT DEFAULT N'COD',
    TrangThai     NVARCHAR(20)  NOT NULL CONSTRAINT DF_DonHang_TrangThai DEFAULT N'ChoXacNhan'
                  CONSTRAINT CK_DonHang_TrangThai CHECK (TrangThai IN (N'ChoXacNhan', N'DangGiao', N'DaGiao', N'DaHuy')),
    NgayDat       DATETIME2     NOT NULL CONSTRAINT DF_DonHang_NgayDat DEFAULT SYSDATETIME()
);
GO

/* Bảng Chi tiết đơn hàng */
CREATE TABLE dbo.ChiTietDonHang (
    MaChiTiet   INT IDENTITY(1,1) CONSTRAINT PK_ChiTietDonHang PRIMARY KEY,
    MaDonHang   INT NOT NULL CONSTRAINT FK_ChiTiet_DonHang REFERENCES dbo.DonHang(MaDonHang) ON DELETE CASCADE,
    MaSanPham   INT NULL     CONSTRAINT FK_ChiTiet_SanPham REFERENCES dbo.SanPham(MaSanPham) ON DELETE SET NULL,
    TenSanPham  NVARCHAR(150) NOT NULL,   -- lưu lại tên/ảnh lúc mua, phòng khi sản phẩm bị sửa/xóa
    HinhAnh     NVARCHAR(300) NULL,
    KichCo      NVARCHAR(20)  NULL,
    DonGia      DECIMAL(18,0) NOT NULL,
    SoLuong     INT NOT NULL CONSTRAINT CK_ChiTiet_SoLuong CHECK (SoLuong > 0)
);
GO

/*Dữ liệu mẫu: Danh mục */
SET IDENTITY_INSERT dbo.DanhMuc ON;
INSERT INTO dbo.DanhMuc (MaDanhMuc, TenDanhMuc, MoTa, ThuTu) VALUES
    (1, N'Áo kiểu', N'Corset, áo hai dây, áo trễ vai điệu đà', 1),
    (2, N'Đầm', N'Đầm mini, babydoll, đầm dự tiệc', 2),
    (3, N'Chân váy & Quần', N'Chân váy bèo, quần ống rộng', 3),
    (4, N'Áo khoác', N'Cardigan len, áo khoác nhẹ', 4),
    (5, N'Set đồ', N'Phối sẵn cả bộ, mặc là đẹp', 5),
    (6, N'Phụ kiện', N'Tất, vớ và đồ đi kèm', 6);
SET IDENTITY_INSERT dbo.DanhMuc OFF;
GO

/* Dữ liệu mẫu: Sản phẩm (ảnh thật trong wwwroot/images/products)*/
INSERT INTO dbo.SanPham (TenSanPham, MoTa, GiaBan, GiaGoc, SoLuongTon, DaBan, MauSac, KichCo, ChatLieu, HinhAnh, NoiBat, MaDanhMuc, NgayTao) VALUES
 (N'Áo corset hai dây kẻ sọc Xanh Nhạt',
  N'Áo corset hai dây dáng ôm eo, phần ngực kẻ sọc xanh trắng, dây rút nơ trước ngực. Mặc riêng hoặc phối cùng quần ống rộng.',
  329000, 389000, 40, 156, N'Xanh nhạt kẻ sọc', N'XS,S,M,L', N'Cotton pha', N'/images/products/ao-corset-soc-xanh.webp', 1, 1, DATEADD(DAY,-3,SYSDATETIME())),
 (N'Đầm babydoll dây buộc nơ Đen',
  N'Đầm mini cúp ngực, dây vai buộc nơ, chân váy xòe phồng giữ form. Thanh lịch cho đi chơi, dự tiệc.',
  459000, NULL, 30, 210, N'Đen', N'XS,S,M,L', N'Tuyết mưa đứng form', N'/images/products/dam-babydoll-den-no.webp', 1, 2, DATEADD(DAY,-12,SYSDATETIME())),
 (N'Áo corset chấm bi viền ren Kem',
  N'Áo corset hai dây nền kem chấm bi đen, viền ren bèo ở ngực, hàng móc cài phía trước.',
  299000, 359000, 35, 128, N'Kem chấm bi đen', N'XS,S,M,L', N'Cotton lụa, ren', N'/images/products/ao-corset-cham-bi.webp', 0, 1, DATEADD(DAY,-6,SYSDATETIME())),
 (N'Đầm yếm bèo nhún Xanh Mint',
  N'Đầm cổ yếm, tay bồng trễ vai, thân dưới bèo nhún nhiều tầng bay bổng. Màu xanh mint dịu mắt.',
  549000, NULL, 20, 74, N'Xanh mint', N'XS,S,M', N'Voan lụa', N'/images/products/dam-yem-beo-mint.webp', 1, 2, DATEADD(DAY,-1,SYSDATETIME())),
 (N'Đầm mini hai dây khoét ngực Đen',
  N'Đầm mini hai dây, chi tiết khoét giọt nước và nút trang trí ở ngực, chân váy xòe nhẹ.',
  389000, 459000, 45, 260, N'Đen', N'XS,S,M,L', N'Tuyết mưa co giãn', N'/images/products/dam-mini-den-khoet.webp', 0, 2, DATEADD(DAY,-20,SYSDATETIME())),
 (N'Đầm ôm chân váy bèo tầng Trắng',
  N'Đầm ba lỗ ôm dáng, chân váy bèo xếp tầng phồng nhẹ. Phối boots cao cổ rất cá tính.',
  489000, NULL, 25, 95, N'Trắng', N'XS,S,M,L', N'Thun gân, voan', N'/images/products/dam-trang-beo-tang.webp', 0, 2, DATEADD(DAY,-4,SYSDATETIME())),
 (N'Đầm corset bèo xếp tầng dáng dài Xanh Mint',
  N'Đầm cổ yếm thân corset, chân váy bèo xếp tầng dáng dài xẻ trước. Dành cho tiệc và chụp ảnh.',
  890000, 990000, 12, 38, N'Xanh mint', N'XS,S,M', N'Voan lụa, xương corset', N'/images/products/dam-corset-mint-dai.webp', 1, 2, DATEADD(DAY,-2,SYSDATETIME())),
 (N'Chân váy bèo tầng voan Đen',
  N'Chân váy mini ba tầng voan bèo, cạp chun co giãn, có lớp lót quần bên trong.',
  259000, NULL, 50, 185, N'Đen', N'S,M,L', N'Voan lưới', N'/images/products/chan-vay-beo-den.webp', 0, 3, DATEADD(DAY,-9,SYSDATETIME())),
 (N'Set corset ren tay lưới và chân váy bèo Đen',
  N'Set gồm áo corset đan dây tay lưới ren và chân váy bèo tầng. Phong cách gothic ngọt ngào.',
  690000, 790000, 0, 64, N'Đen', N'XS,S,M', N'Ren, lưới, voan', N'/images/products/set-corset-ren-den.webp', 0, 5, DATEADD(DAY,-15,SYSDATETIME())),
 (N'Áo trễ vai ren bèo nhún Trắng',
  N'Áo trễ vai viền ren, thân bèo nhún dây buộc phía trước, tà bèo dài bất đối xứng.',
  349000, NULL, 30, 112, N'Trắng', N'XS,S,M,L', N'Ren cotton', N'/images/products/ao-tre-vai-ren-trang.webp', 0, 1, DATEADD(DAY,-7,SYSDATETIME())),
 (N'Tất cổ ngắn màu pastel (set 3 đôi)',
  N'Set 3 đôi tất cổ ngắn màu be, trắng, hồng. Sợi cotton êm chân, thấm hút mồ hôi.',
  99000, 129000, 150, 420, N'Be, trắng, hồng', N'Free size', N'Cotton', N'/images/products/tat-co-ngan-pastel.webp', 0, 6, DATEADD(DAY,-25,SYSDATETIME())),
 (N'Tất cổ ngắn sọc màu (set 3 đôi) Trắng',
  N'Set 3 đôi tất trắng cổ ngắn phối sọc xanh lá, cam, vàng. Hợp giày thể thao.',
  89000, NULL, 120, 380, N'Trắng sọc màu', N'Free size', N'Cotton', N'/images/products/tat-co-ngan-soc-mau.webp', 0, 6, DATEADD(DAY,-18,SYSDATETIME())),
 (N'Áo cardigan len kẻ caro Hồng',
  N'Cardigan len dệt kim họa tiết caro hồng kem, cổ tròn, hàng nút vàng. Khoác nhẹ ngày se lạnh.',
  429000, 499000, 28, 143, N'Hồng kem', N'S,M,L', N'Len dệt kim', N'/images/products/cardigan-caro-hong.webp', 1, 4, DATEADD(DAY,-10,SYSDATETIME())),
 (N'Đầm xòe mini cổ vuông Đen',
  N'Đầm xòe mini cổ vuông, dây vai nơ nhỏ, chân váy phồng tròn dáng búp. Dễ phối boots hoặc giày búp bê.',
  429000, NULL, 35, 170, N'Đen', N'XS,S,M,L', N'Tuyết mưa', N'/images/products/dam-xoe-den-co-vuong.webp', 0, 2, DATEADD(DAY,-14,SYSDATETIME())),
 (N'Quần ống rộng nỉ Xanh Loang',
  N'Quần nỉ ống rộng màu xanh loang wash, cạp chun dây rút, mặc thoải mái cả ngày.',
  359000, NULL, 40, 132, N'Xanh loang', N'S,M,L,XL', N'Nỉ da cá wash', N'/images/products/quan-ong-rong-xanh-loang.webp', 0, 3, DATEADD(DAY,-8,SYSDATETIME())),
 (N'Set áo hai dây và quần ống rộng Xanh Loang',
  N'Set áo hai dây nơ ngực và quần nỉ ống rộng cùng tông xanh loang. Năng động mà vẫn nữ tính.',
  599000, 699000, 22, 88, N'Xanh loang', N'S,M,L', N'Nỉ da cá wash, cotton', N'/images/products/set-hai-day-quan-xanh.webp', 1, 5, DATEADD(DAY,-5,SYSDATETIME()));
GO


/* Tài khoản quản trị viên (chỉ tạo nếu chưa có) */
IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE Email = N'admin@tiemdotihon.vn')
    INSERT INTO dbo.NguoiDung (HoTen, Email, MatKhauHash, VaiTro) VALUES
        (N'Quản trị Tiệm Đồ Tí Hon',
         N'admin@tiemdotihon.vn',
         N'PBKDF2$100000$ZCB2XhpMEPfqhR3Gj0SWAA==$/Es+WIpEJdEB4kD8ZwrENtV2PIyc/JejrAziBu+J6OQ=',
         N'Admin');
GO

SELECT N'Đã tạo xong TiemDoTiHonDB' AS KetQua,
       (SELECT COUNT(*) FROM dbo.DanhMuc)   AS SoDanhMuc,
       (SELECT COUNT(*) FROM dbo.SanPham)   AS SoSanPham,
       (SELECT COUNT(*) FROM dbo.NguoiDung) AS SoNguoiDung;
GO
