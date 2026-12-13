# Görev 1 — SQL Server Kullanıcı (Login) Açma Rehberi

> Bu rehber yalnızca **Görev 1 (SQL Server'da `ogr_` ile başlayan login oluşturma)** adımlarını içerir.

---

## 1. Sunucuya Bağlanma (SSMS)
1. **SQL Server Management Studio (SSMS)** programını aç.
2. **Server name:** Tahtada yazan sunucu IP adresini gir.
3. **Authentication:** **SQL Server Authentication** seç.
4. Hocanın verdiği yönetici kullanıcı adı ve şifresiyle bağlan *(gerekirse **Trust Server Certificate** kutusunu işaretle)*.

---

## 2. Yeni Login Oluşturma (Arayüz / SSMS ile)
1. Sol taraftaki **Object Explorer** menüsünde **Security → Logins** klasörüne sağ tıkla → **New Login...** seç.
2. **General** sekmesi:
   - **Login name:** Mutlaka **`ogr_`** ile başlasın *(örnek: `ogr_okulnumaran`)*.
   - **SQL Server authentication** seçeneğini işaretle.
   - **Password** ve **Confirm password** alanına kendi belirleyeceğin şifreyi yaz ve **bir yere not et**.
   - Basit şifre uyarısı almamak için **Enforce password policy** işaretini kaldırabilirsin.
3. **User Mapping** sekmesi *(sana atanan veritabanında işlem yapabilmek için)*:
   - Üst listeden **yalnızca sana atanan veritabanının** kutusunu işaretle.
   - Alttaki **Database role membership** bölümünden **`db_datareader`** ve **`db_datawriter`** rollerini *(veya yetki gerekirse `db_owner`)* işaretle.
4. **OK** butonuna bas.

---

## 3. Alternatif: T-SQL Kodu ile Kullanıcı Açma
*(New Query açıp kendi bilgilerinle düzenleyerek çalıştırabilirsin)*

```sql
CREATE LOGIN [ogr_okulnumaran] WITH PASSWORD = N'BelirlediginSifre123', CHECK_POLICY = OFF;
GO

USE [AtananVeritabani];
GO

CREATE USER [ogr_okulnumaran] FOR LOGIN [ogr_okulnumaran];
ALTER ROLE [db_datareader] ADD MEMBER [ogr_okulnumaran];
ALTER ROLE [db_datawriter] ADD MEMBER [ogr_okulnumaran];
GO
```

---

## 4. Hızlı Doğrulama
1. SSMS'te **Connect → Database Engine** diyerek yeni bir bağlantı aç.
2. Oluşturduğun **`ogr_...`** kullanıcı adı ve şifrenle giriş yapmayı dene.
3. Giriş başarılıysa ve sol menüde sana atanan veritabanının tablolarını görebiliyorsan **Görev 1 tamamlanmıştır**.
