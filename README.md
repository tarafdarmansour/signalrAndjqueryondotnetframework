# پروژه SignalR با احراز هویت JWT و OTP

این پروژه یک نمونه پیاده‌سازی اتصال SignalR با استفاده از jQuery.SignalR 2.4.1 و احراز هویت چندمرحله‌ای با JWT و OTP است.

## ویژگی‌ها

- احراز هویت با JWT Token
- تولید OTP (One-Time Password) با GUID
- استفاده از Hash برای امنیت بیشتر
- ذخیره‌سازی موقت در Cache با زمان انقضای 10 ثانیه
- اتصال به SignalR Hub با استفاده از OTP در Query String

## ساختار پروژه

```
SignalRProject/
├── Client/
│   └── index.html          # صفحه کلاینت با jQuery
├── Controllers/
│   ├── TokenController.cs  # کنترلر دریافت JWT
│   └── GetOtpController.cs # کنترلر دریافت OTP
├── Hubs/
│   └── ChatHub.cs         # SignalR Hub
├── Properties/
│   └── AssemblyInfo.cs
├── Startup.cs              # پیکربندی OWIN
├── OAuthBearerAuthenticationProvider.cs # تامین‌کننده احراز هویت
├── Web.config
├── packages.config
└── SignalRProject.csproj
```

## فرایند احراز هویت

### مرحله 1: دریافت JWT Token
کلاینت با ارسال نام کاربری و رمز عبور "test" به `/api/token` یک JWT Token دریافت می‌کند.

### مرحله 2: دریافت OTP
کلاینت JWT را به `/api/getotp` ارسال می‌کند و یک OTP (GUID) دریافت می‌کند. سرور:
- یک GUID تولید می‌کند
- با استفاده از GUID و اطلاعات درخواست (User-Agent, Accept-Language, Accept-Encoding, IP) یک Hash ایجاد می‌کند
- JWT را در Cache با کلید Hash ذخیره می‌کند (10 ثانیه)
- GUID را به کلاینت برمی‌گرداند

### مرحله 3: اتصال به Hub
کلاینت OTP را در Query String به Hub ارسال می‌کند. سرور:
- OTP را از Query String استخراج می‌کند
- با استفاده از OTP و همان اطلاعات درخواست، Hash را دوباره محاسبه می‌کند
- JWT را از Cache استخراج می‌کند
- JWT را در `context.Token` قرار می‌دهد
- JWT را از Cache حذف می‌کند

## نصب و راه‌اندازی

### پیش‌نیازها

این پروژه برای **.NET Framework 4.7** نوشته شده است و نیاز به نصب موارد زیر دارد:

#### 1. .NET Framework 4.7 یا بالاتر
- **دانلود .NET Framework 4.7.2** (پیشنهاد می‌شود):
  - [دانلود مستقیم از مایکروسافت](https://dotnet.microsoft.com/download/dotnet-framework/net472)
  - یا از [صفحه اصلی .NET Framework](https://dotnet.microsoft.com/download/dotnet-framework)

#### 2. Visual Studio (برای توسعه)
- **Visual Studio 2017 یا بالاتر** با پشتیبانی از .NET Framework
- [دانلود Visual Studio Community (رایگان)](https://visualstudio.microsoft.com/downloads/)
- در زمان نصب، حتماً **ASP.NET and web development** workload را انتخاب کنید

#### 3. IIS Express (معمولاً با Visual Studio نصب می‌شود)
- برای اجرای پروژه در محیط توسعه

### مراحل نصب

1. **نصب .NET Framework 4.7.2** (اگر نصب نیست)

2. **نصب Visual Studio** (اگر نصب نیست)

3. **بازگردانی NuGet Packages**:
   - در Visual Studio: راست کلیک روی Solution → Restore NuGet Packages
   - یا از Command Line:
   ```bash
   nuget restore
   ```

4. **ساخت پروژه** در Visual Studio (F6 یا Build → Build Solution)

5. **اجرای پروژه** (F5) و باز کردن `Client/index.html` در مرورگر

### توجه مهم
⚠️ این پروژه با **.NET Core** سازگار نیست. اگر فقط .NET Core دارید، باید:
- یا .NET Framework 4.7 را نصب کنید
- یا پروژه را به .NET Core/ASP.NET Core تبدیل کنید (نیاز به تغییرات زیادی دارد)

## پکیج‌های مورد نیاز

- Microsoft.AspNet.SignalR (2.4.1)
- Microsoft.Owin (4.2.2)
- Microsoft.Owin.Security.Jwt (4.2.2)
- System.IdentityModel.Tokens.Jwt (6.32.3)
- Microsoft.AspNet.WebApi (5.2.7)

## تنظیمات

در `Web.config` می‌توانید کلید JWT را تغییر دهید:
```xml
<add key="JwtSecret" value="YourSecretKeyForJWTTokenGeneration123456789" />
```

## استفاده

1. روی دکمه "دریافت Token" کلیک کنید
2. روی دکمه "دریافت OTP" کلیک کنید
3. روی دکمه "اتصال به Hub" کلیک کنید
4. پیام‌های خود را ارسال کنید

## نکات امنیتی

- OTP فقط 10 ثانیه معتبر است
- Hash با استفاده از SHA256 محاسبه می‌شود
- JWT پس از استفاده از Cache حذف می‌شود
- استفاده از User-Agent و IP برای جلوگیری از Replay Attack

