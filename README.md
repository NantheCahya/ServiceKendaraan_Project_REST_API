# 🚗 Service Kendaraan REST API

---

## a) Deskripsi Project

Project ini merupakan REST API untuk mengelola data servis kendaraan. API ini digunakan untuk mencatat data pelanggan, kendaraan, serta riwayat servis secara terstruktur dan terintegrasi.

Domain yang dipilih adalah service kendaraan, karena relevan dengan kehidupan sehari-hari dan banyak digunakan pada bengkel yang masih melakukan pencatatan manual. Dengan sistem ini, pengelolaan data menjadi lebih efisien dan terorganisir.

---

## b) Teknologi yang Digunakan

* Bahasa: C#
* Framework: ASP.NET Core Web API
* Database: PostgreSQL
* ORM: Entity Framework Core
* Tools: Visual Studio, Swagger

---

## c) Langkah Instalasi & Menjalankan Project

1. Clone repository:

   ```bash
   git clone https://github.com/username/ServiceKendaraan_Project_REST_API.git
   ```

2. Buka project di Visual Studio

3. Pastikan PostgreSQL sudah berjalan

4. Sesuaikan connection string pada file:

   ```text
   appsettings.json
   ```

5. Jalankan project dengan menekan tombol F5

6. Buka Swagger melalui browser:

   ```text
   https://localhost:xxxx/swagger
   ```

---

## d) Cara Import Database

1. Buka PostgreSQL (pgAdmin)
2. Buat database baru dengan nama:

   ```text
   service_kendaraan
   ```
3. Jalankan file:

   ```text
   database.sql
   ```
4. Semua tabel dan data akan otomatis dibuat

---

## e) Daftar Endpoint API

### Customers

* GET /api/customers → Mengambil semua data customer
* GET /api/customers/{id} → Mengambil data berdasarkan ID
* POST /api/customers → Menambahkan data customer
* PUT /api/customers/{id} → Mengupdate data customer
* DELETE /api/customers/{id} → Menghapus data customer

### Vehicles

* GET /api/vehicles → Mengambil semua data kendaraan
* GET /api/vehicles/{id} → Mengambil data berdasarkan ID
* POST /api/vehicles → Menambahkan data kendaraan
* PUT /api/vehicles/{id} → Mengupdate data kendaraan
* DELETE /api/vehicles/{id} → Menghapus data kendaraan

### Services

* GET /api/services → Mengambil semua data servis
* GET /api/services/{id} → Mengambil data berdasarkan ID
* POST /api/services → Menambahkan data servis
* PUT /api/services/{id} → Mengupdate data servis
* DELETE /api/services/{id} → Menghapus data servis

---

## f) Link Video Presentasi

Link video presentasi:
https://youtu.be/mv5IlJH0-MM


---
