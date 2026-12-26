IF DB_ID(N'evently_db') IS NOT NULL
BEGIN
    ALTER DATABASE evently_db SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE evently_db;
END;
GO

CREATE DATABASE evently_db;
GO

USE evently_db;
GO

CREATE TABLE musteriler (
    musteri_id INT IDENTITY(1,1) PRIMARY KEY,
    ad_soyad NVARCHAR(100) NOT NULL,
    eposta NVARCHAR(150) NOT NULL UNIQUE
);
GO

CREATE TABLE etkinlikler (
    etkinlik_id INT IDENTITY(1,1) PRIMARY KEY,
    ad NVARCHAR(150) NOT NULL,
    kategori NVARCHAR(50) NOT NULL,
    etkinlik_tarihi DATETIME2 NOT NULL,
    mekan NVARCHAR(100) NOT NULL,
    salon NVARCHAR(100) NOT NULL,
    temel_fiyat DECIMAL(10,2) NOT NULL,
    sahne_konumu NVARCHAR(10) NOT NULL,
    harita_genisligi INT NOT NULL,
    harita_yuksekligi INT NOT NULL,
    CONSTRAINT kst_etkinlikler_sahne_konumu CHECK (sahne_konumu IN ('Ust', 'Alt')),
    CONSTRAINT kst_etkinlikler_temel_fiyat CHECK (temel_fiyat > 0),
    CONSTRAINT kst_etkinlikler_harita_genisligi CHECK (harita_genisligi > 0),
    CONSTRAINT kst_etkinlikler_harita_yuksekligi CHECK (harita_yuksekligi > 0)
);
GO

CREATE TABLE koltuklar (
    koltuk_id INT IDENTITY(1,1) PRIMARY KEY,
    etkinlik_id INT NOT NULL,
    koltuk_numarasi NVARCHAR(10) NOT NULL,
    blok_adi NVARCHAR(10) NOT NULL,
    sira_numarasi INT NOT NULL,
    bilet_turu NVARCHAR(10) NOT NULL,
    konum_x INT NOT NULL,
    konum_y INT NOT NULL,
    donus_acisi REAL NOT NULL DEFAULT 0,
    CONSTRAINT tekil_koltuklar_etkinlik_koltuk UNIQUE (etkinlik_id, koltuk_numarasi),
    CONSTRAINT yk_koltuklar_etkinlik FOREIGN KEY (etkinlik_id) REFERENCES etkinlikler(etkinlik_id) ON DELETE CASCADE,
    CONSTRAINT kst_koltuklar_bilet_turu CHECK (bilet_turu IN ('Normal', 'VIP')),
    CONSTRAINT kst_koltuklar_sira_numarasi CHECK (sira_numarasi > 0),
    CONSTRAINT kst_koltuklar_konum_x CHECK (konum_x >= 0),
    CONSTRAINT kst_koltuklar_konum_y CHECK (konum_y >= 0)
);
GO

CREATE TABLE biletler (
    bilet_id INT IDENTITY(1,1) PRIMARY KEY,
    musteri_id INT NOT NULL,
    koltuk_id INT NOT NULL UNIQUE,
    nihai_fiyat DECIMAL(10,2) NOT NULL,
    satin_alma_tarihi DATETIME2 NOT NULL,
    CONSTRAINT yk_biletler_musteri FOREIGN KEY (musteri_id) REFERENCES musteriler(musteri_id),
    CONSTRAINT yk_biletler_koltuk FOREIGN KEY (koltuk_id) REFERENCES koltuklar(koltuk_id),
    CONSTRAINT kst_biletler_nihai_fiyat CHECK (nihai_fiyat > 0)
);
GO
