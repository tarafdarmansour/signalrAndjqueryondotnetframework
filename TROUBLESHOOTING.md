# راهنمای رفع مشکلات اجرا

## مشکلات رایج و راه حل‌ها

### 1. پروژه اجرا نمی‌شود در Visual Studio 2022

**مشکل:** پروژه بیلد می‌شود اما اجرا نمی‌شود.

**راه حل:**

1. مطمئن شوید که IIS Express نصب است
2. در Visual Studio:
   - راست کلیک روی پروژه → Properties
   - در تب Web:
     - Start Action: "Specific Page" را انتخاب کنید و `Client/index.html` را وارد کنید
     - یا "Don't open a page" را انتخاب کنید
   - Server: "IIS Express" را انتخاب کنید
   - Project Url: یک پورت (مثلاً `http://localhost:8080`) تنظیم کنید

### 2. خطای 404 برای API endpoints

**مشکل:** درخواست‌های `/api/token` یا `/api/getotp` خطای 404 می‌دهند.

**راه حل:**

- مطمئن شوید که `Startup.cs` به درستی لود می‌شود
- بررسی کنید که `Web.config` تنظیمات درستی دارد
- در Output window بررسی کنید که OWIN Startup اجرا شده است

### 3. SignalR Hub متصل نمی‌شود

**مشکل:** کلاینت نمی‌تواند به Hub متصل شود.

**راه حل:**

- مطمئن شوید که فایل `/signalr/hubs` در دسترس است
- در مرورگر به `http://localhost:PORT/signalr/hubs` بروید و بررسی کنید که JavaScript تولید شده است
- در Console مرورگر خطاها را بررسی کنید

### 4. خطای CORS

**مشکل:** خطای CORS در مرورگر

**راه حل:**
اگر از دامنه دیگری استفاده می‌کنید، باید CORS را در `Startup.cs` فعال کنید:

```csharp
app.UseCors(CorsOptions.AllowAll);
```

### 5. خطای Authentication

**مشکل:** OTP کار نمی‌کند یا JWT استخراج نمی‌شود

**راه حل:**

- مطمئن شوید که User-Agent و IP Address در هر دو مرحله (getotp و connection) یکسان است
- بررسی کنید که Cache درست کار می‌کند
- OTP فقط 10 ثانیه معتبر است - سریع اتصال برقرار کنید

## مراحل تست

1. **تست API Token:**

   ```
   POST http://localhost:PORT/api/token
   Content-Type: application/json
   Body: {"username":"test","password":"test"}
   ```

2. **تست API GetOTP:**

   ```
   POST http://localhost:PORT/api/getotp
   Content-Type: application/json
   Body: {"token":"YOUR_JWT_TOKEN"}
   ```

3. **تست SignalR Hub:**
   - باز کردن `http://localhost:PORT/signalr/hubs` در مرورگر
   - باید JavaScript تولید شده را ببینید

## لاگ‌ها

برای دیدن لاگ‌های بیشتر:

- در Visual Studio: Debug → Windows → Output
- در مرورگر: F12 → Console tab

## مشکل خطای `/signalr/hubs`

اگر خطای JavaScript در `/signalr/hubs` می‌بینید:

1. **پاک کردن Cache مرورگر:**

   - Ctrl + Shift + Delete
   - یا Ctrl + F5 برای Hard Refresh

2. **بررسی فایل `/signalr/hubs`:**

   - در مرورگر به `http://localhost:PORT/signalr/hubs` بروید
   - باید JavaScript تولید شده را ببینید
   - اگر خطا می‌بینید، مشکل از تولید فایل است

3. **استفاده از روش دستی (بدون `/signalr/hubs`):**

   - در کد فعلی، از روش دستی استفاده می‌شود
   - فایل `/signalr/hubs` دیگر نیاز نیست
   - اگر هنوز خطا می‌بینید، cache مرورگر را پاک کنید

4. **بررسی Console مرورگر:**
   - F12 → Console tab
   - خطاهای دقیق را بررسی کنید
