-- drop database QLHocPhi;
CREATE DATABASE IF NOT EXISTS QLHocPhi
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;
USE QLHocPhi;
-- 1. TAI_KHOAN
CREATE TABLE IF NOT EXISTS TAI_KHOAN (
    MaTaiKhoan INT AUTO_INCREMENT PRIMARY KEY,
    TenDangNhap VARCHAR(50) NOT NULL UNIQUE,
    MatKhau VARCHAR(255) NOT NULL,
    VaiTro VARCHAR(30) NOT NULL,
    TrangThai TINYINT(1) NOT NULL DEFAULT 1
);
-- 2. LOP_HOC
CREATE TABLE IF NOT EXISTS LOP_HOC (
    MaLop VARCHAR(20) PRIMARY KEY,
    TenLop VARCHAR(100) NOT NULL,
    Khoa VARCHAR(100) NOT NULL,
    NienKhoa VARCHAR(20) NOT NULL
);
-- 3. MIEN_GIAM
CREATE TABLE IF NOT EXISTS MIEN_GIAM (
    MaMienGiam VARCHAR(20) PRIMARY KEY,
    TenDoiTuong VARCHAR(150) NOT NULL,
    TyLeGiam DECIMAL(5,2) NOT NULL,
    CHECK (TyLeGiam >= 0 AND TyLeGiam <= 100)
);
-- 4. SINH_VIEN
CREATE TABLE IF NOT EXISTS SINH_VIEN (
    MaSinhVien VARCHAR(20) PRIMARY KEY,
    HoTen VARCHAR(100) NOT NULL,
    NgaySinh DATE NOT NULL,
    GioiTinh VARCHAR(10) NOT NULL,
    Email VARCHAR(100),
    SoDienThoai VARCHAR(15),
    MaTaiKhoan INT,
    MaLop VARCHAR(20) NOT NULL,
    MaMienGiam VARCHAR(20),
    UNIQUE (MaTaiKhoan),
    FOREIGN KEY (MaTaiKhoan) REFERENCES TAI_KHOAN(MaTaiKhoan) ON DELETE SET NULL ON UPDATE CASCADE,
    FOREIGN KEY (MaLop) REFERENCES LOP_HOC(MaLop) ON UPDATE CASCADE,
    FOREIGN KEY (MaMienGiam) REFERENCES MIEN_GIAM(MaMienGiam) ON DELETE SET NULL ON UPDATE CASCADE
);

-- 5. HOC_PHI
CREATE TABLE IF NOT EXISTS HOC_PHI (
    MaHocPhi INT AUTO_INCREMENT PRIMARY KEY,
    MaSinhVien VARCHAR(20) NOT NULL,
    HocKy INT NOT NULL,
    NamHoc VARCHAR(20) NOT NULL,
    SoTinChi INT NOT NULL,
    DonGiaTinChi DECIMAL(12,0) NOT NULL,
    ThucPhaiDong DECIMAL(15,0) NOT NULL,
    TrangThaiDong VARCHAR(50) NOT NULL,
    CHECK (SoTinChi > 0),
    UNIQUE (MaSinhVien, HocKy, NamHoc),
    FOREIGN KEY (MaSinhVien) REFERENCES SINH_VIEN(MaSinhVien) ON DELETE CASCADE ON UPDATE CASCADE
);
-- 6. PHIEU_THU
CREATE TABLE IF NOT EXISTS PHIEU_THU (
    MaPhieuThu INT AUTO_INCREMENT PRIMARY KEY,
    MaHocPhi INT NOT NULL,
    NgayThu DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    SoTienThu DECIMAL(15,0) NOT NULL,
    HinhThucThanhToan VARCHAR(50) NOT NULL,
    NguoiThu VARCHAR(100) NOT NULL,
    GhiChu TEXT,
    CHECK (SoTienThu > 0),
    FOREIGN KEY (MaHocPhi) REFERENCES HOC_PHI(MaHocPhi) ON DELETE CASCADE ON UPDATE CASCADE
);

SET FOREIGN_KEY_CHECKS = 0;

TRUNCATE TABLE PHIEU_THU;
TRUNCATE TABLE HOC_PHI;
TRUNCATE TABLE SINH_VIEN;
TRUNCATE TABLE MIEN_GIAM;
TRUNCATE TABLE LOP_HOC;
TRUNCATE TABLE TAI_KHOAN;

SET FOREIGN_KEY_CHECKS = 1;

INSERT INTO TAI_KHOAN
(TenDangNhap, MatKhau, VaiTro, TrangThai)
VALUES
('admin', '123456', 'Admin', 1),
('ketoan1', '123456', 'KeToan', 1),

('2321050094', '123456', 'SinhVien', 1),
('2221050348', '123456', 'SinhVien', 1),
('2221050477', '123456', 'SinhVien', 1),
('2321050035', '123456', 'SinhVien', 1),
('2321050010', '123456', 'SinhVien', 1),
('2321050045', '123456', 'SinhVien', 1),
('2321050052', '123456', 'SinhVien', 1),
('2321050068', '123456', 'SinhVien', 1),
('2321050093', '123456', 'SinhVien', 1),
('2321050007', '123456', 'SinhVien', 1),
('2321050118', '123456', 'SinhVien', 1),
('2321050088', '123456', 'SinhVien', 1),
('2221050831', '123456', 'SinhVien', 1),
('2121051526', '123456', 'SinhVien', 1),
('2221050722', '123456', 'SinhVien', 1),
('2321050018', '123456', 'SinhVien', 1),
('2321050095', '123456', 'SinhVien', 1),
('2321050005', '123456', 'SinhVien', 1);

INSERT INTO LOP_HOC
(MaLop, TenLop, Khoa, NienKhoa)
VALUES
('DCCTCT68_09', 'Đại học Hệ thống thông tin K68', 'Công nghệ thông tin', '2023-2027'),

('DCCTCT67_09A', 'Đại học Hệ thống thông tin K67A', 'Công nghệ thông tin', '2022-2026'),

('DCCTCT67_09B', 'Đại học Hệ thống thông tin K67B', 'Công nghệ thông tin', '2022-2026'),

('DCCTCT67_09C', 'Đại học Hệ thống thông tin K67C', 'Công nghệ thông tin', '2022-2026'),

('DCCTCT66_09B', 'Đại học Hệ thống thông tin K66B', 'Công nghệ thông tin', '2021-2025');

INSERT INTO MIEN_GIAM
(MaMienGiam, TenDoiTuong, TyLeGiam)
VALUES
('MG00', 'Không miễn giảm', 0),

('MG25', 'Con thương binh', 25),

('MG50', 'Hộ cận nghèo', 50),

('MG70', 'Hộ nghèo', 70),

('MG100', 'Con liệt sĩ', 100);

INSERT INTO SINH_VIEN
(MaSinhVien, HoTen, NgaySinh, GioiTinh, Email,
SoDienThoai, MaTaiKhoan, MaLop, MaMienGiam)
VALUES

('2321050094','Đặng Minh Khôi','2005-02-14','Nam',
'khoi.dm230094@sv.demo.edu.vn',
'0912345101',3,'DCCTCT68_09','MG00'),

('2221050348','Bùi Đức Thành','2004-11-22','Nam',
'thanh.bd220348@sv.demo.edu.vn',
'0912345102',4,'DCCTCT67_09C','MG25'),

('2221050477','Ngô Gia Bảo','2004-06-18','Nam',
'bao.ng220477@sv.demo.edu.vn',
'0912345103',5,'DCCTCT67_09C','MG00'),

('2321050035','Võ Hoàng Nam','2005-09-03','Nam',
'nam.vh230035@sv.demo.edu.vn',
'0912345104',6,'DCCTCT68_09','MG00'),

('2321050010','Đỗ Mai Phương','2005-01-27','Nữ',
'phuong.dm230010@sv.demo.edu.vn',
'0912345105',7,'DCCTCT68_09','MG50'),

('2321050045','Lý Quốc Khánh','2005-10-11','Nam',
'khanh.lq230045@sv.demo.edu.vn',
'0912345106',8,'DCCTCT68_09','MG00'),

('2321050052','Trịnh Ngọc Lan','2005-03-19','Nữ',
'lan.tn230052@sv.demo.edu.vn',
'0912345107',9,'DCCTCT68_09','MG25'),

('2321050068','Hồ Anh Dũng','2005-07-25','Nam',
'dung.ha230068@sv.demo.edu.vn',
'0912345108',10,'DCCTCT68_09','MG00'),

('2321050093','Phan Thanh Thảo','2005-12-08','Nữ',
'thao.pt230093@sv.demo.edu.vn',
'0912345109',11,'DCCTCT68_09','MG00'),

('2321050007','Dương Quỳnh Anh','2005-04-30','Nữ',
'anh.dq230007@sv.demo.edu.vn',
'0912345110',12,'DCCTCT68_09','MG00'),

('2321050118','Tô Minh Quân','2005-08-16','Nam',
'quan.tm230118@sv.demo.edu.vn',
'0912345111',13,'DCCTCT68_09','MG00'),

('2321050088','Chu Khánh Linh','2005-05-09','Nữ',
'linh.ck230088@sv.demo.edu.vn',
'0912345112',14,'DCCTCT68_09','MG70'),

('2221050831','Mai Nhật Minh','2004-08-12','Nam',
'minh.mn220831@sv.demo.edu.vn',
'0912345113',15,'DCCTCT67_09A','MG00'),

('2121051526','Lâm Tuấn Kiệt','2003-10-04','Nam',
'kiet.lt211526@sv.demo.edu.vn',
'0912345114',16,'DCCTCT66_09B','MG00'),

('2221050722','Hoàng Thảo Vy','2004-12-20','Nữ',
'vy.ht220722@sv.demo.edu.vn',
'0912345115',17,'DCCTCT67_09B','MG25'),

('2321050018','Đinh Gia Huy','2005-06-02','Nam',
'huy.dg230018@sv.demo.edu.vn',
'0912345116',18,'DCCTCT68_09','MG00'),

('2321050095','Vũ Bảo Ngọc','2005-11-15','Nữ',
'ngoc.vb230095@sv.demo.edu.vn',
'0912345117',19,'DCCTCT68_09','MG00'),

('2321050005','Trương Mỹ Duyên','2005-02-28','Nữ',
'duyen.tm230005@sv.demo.edu.vn',
'0912345118',20,'DCCTCT68_09','MG50');

INSERT INTO HOC_PHI
(
    MaSinhVien,
    HocKy,
    NamHoc,
    SoTinChi,
    DonGiaTinChi,
    ThucPhaiDong,
    TrangThaiDong
)
SELECT
    sv.MaSinhVien,
    y.HocKy,
    y.NamHoc,
    y.SoTinChi,
    y.DonGiaTinChi,

    ROUND(
        y.SoTinChi * y.DonGiaTinChi
        * (100 - IFNULL(mg.TyLeGiam,0))/100
    ,0),

    CASE
        WHEN ROUND(y.SoTinChi * y.DonGiaTinChi * (100 - IFNULL(mg.TyLeGiam, 0)) / 100, 0) = 0
            THEN 'Đã đóng'

        WHEN MOD(CRC32(CONCAT(sv.MaSinhVien, y.NamHoc, y.HocKy)), 100) < 15
            THEN 'Chưa đóng'

        WHEN MOD(CRC32(CONCAT(sv.MaSinhVien, y.NamHoc, y.HocKy)), 100) < 30
            THEN 'Đóng một phần'

        ELSE 'Đã đóng'
    END
FROM SINH_VIEN sv
LEFT JOIN MIEN_GIAM mg
    ON mg.MaMienGiam = sv.MaMienGiam
JOIN
(
    SELECT 1 HocKy,'2023-2024' NamHoc,18 SoTinChi,411000 DonGiaTinChi
    UNION ALL SELECT 2,'2023-2024',16,411000

    UNION ALL SELECT 1,'2024-2025',22,501000
    UNION ALL SELECT 2,'2024-2025',19,501000

    UNION ALL SELECT 1,'2025-2026',24,578000
    UNION ALL SELECT 2,'2025-2026',20,578000

    UNION ALL SELECT 1,'2026-2027',26,635000
    UNION ALL SELECT 2,'2026-2027',21,635000
) y
WHERE
(
    sv.MaLop='DCCTCT66_09B'
    AND y.NamHoc IN ('2023-2024','2024-2025')
)
OR
(
    sv.MaLop IN
    (
        'DCCTCT67_09A',
        'DCCTCT67_09B',
        'DCCTCT67_09C'
    )
    AND y.NamHoc IN
    (
        '2023-2024',
        '2024-2025',
        '2025-2026'
    )
)
OR
(
    sv.MaLop='DCCTCT68_09'
    AND y.NamHoc IN
    (
        '2024-2025',
        '2025-2026',
        '2026-2027'
    )
);

-- Phiếu thu cho các khoản Đã đóng
INSERT INTO PHIEU_THU
(
    MaHocPhi,
    NgayThu,
    SoTienThu,
    HinhThucThanhToan,
    NguoiThu,
    GhiChu
)
SELECT
    MaHocPhi,
    CASE 
        WHEN HocKy = 1 THEN DATE_ADD(CONCAT(LEFT(NamHoc, 4), '-09-01'), INTERVAL MOD(MaHocPhi * 7, 45) DAY)
        ELSE DATE_ADD(CONCAT(RIGHT(NamHoc, 4), '-02-01'), INTERVAL MOD(MaHocPhi * 7, 45) DAY)
    END,
    ThucPhaiDong,
    CASE
        WHEN MOD(MaHocPhi, 2) = 0 THEN 'Chuyển khoản'
        ELSE 'Tiền mặt'
    END,
    'Nguyễn Văn A',
    NULL
FROM HOC_PHI
WHERE TrangThaiDong = 'Đã đóng' AND ThucPhaiDong > 0;

-- Phiếu thu đợt 1 cho các khoản Đóng một phần
INSERT INTO PHIEU_THU
(
    MaHocPhi,
    NgayThu,
    SoTienThu,
    HinhThucThanhToan,
    NguoiThu,
    GhiChu
)
SELECT
    MaHocPhi,
    CASE 
        WHEN HocKy = 1 THEN DATE_ADD(CONCAT(LEFT(NamHoc, 4), '-09-05'), INTERVAL MOD(MaHocPhi * 11, 45) DAY)
        ELSE DATE_ADD(CONCAT(RIGHT(NamHoc, 4), '-02-05'), INTERVAL MOD(MaHocPhi * 11, 45) DAY)
    END,
    ROUND(ThucPhaiDong * 0.6, 0),
    'Chuyển khoản',
    'Nguyễn Văn B',
    'Đợt 1'
FROM HOC_PHI
WHERE TrangThaiDong = 'Đóng một phần' AND ThucPhaiDong > 0;
SET SQL_SAFE_UPDATES = 0;
UPDATE HOC_PHI hp
LEFT JOIN
(
    SELECT
        MaHocPhi,
        SUM(SoTienThu) TongThu
    FROM PHIEU_THU
    GROUP BY MaHocPhi
) pt
ON hp.MaHocPhi = pt.MaHocPhi
SET hp.TrangThaiDong =
CASE
    WHEN hp.ThucPhaiDong = 0
        THEN 'Đã đóng'
    WHEN IFNULL(pt.TongThu,0) = 0
        THEN 'Chưa đóng'
    WHEN pt.TongThu < hp.ThucPhaiDong
        THEN 'Đóng một phần'
    ELSE 'Đã đóng'
END;
SET SQL_SAFE_UPDATES = 1;