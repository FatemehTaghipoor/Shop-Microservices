# یادداشت‌های پروژه eShop-devsharp

## معماری کلی
- الگوی معماری: میکروسرویس (Microservices)
- زبان: C# / .NET 8
- دیتابیس‌ها: SQL Server (برای Catalog)، PostgreSQL (برای Discount)، Redis (برای Basket)
- ارتباطات: gRPC (همزمان)، RabbitMQ (غیرهمزمان)

## ساختار پوشه‌ها
- `src/BuildingBlocks`: کدهای مشترک بین سرویس‌ها
- `src/Services/Catalog`: سرویس محصولات (پیاده‌سازی با DDD + CQRS)

---

## روز ۱ (تاریخ: 2026/11/06)
### کارهای انجام شده:
- ساخت Solution و پروژه `Catalog.API`.
- پیاده‌سازی `Program.cs` مدرن (تنظیم CORS، Swagger، Controllers).
- تست موفق اجرا و مشاهده صفحه Swagger.

### یادگیری‌ها:
- در .NET 6 به بعد، فایل `Startup.cs` حذف شده و همه تنظیمات در `Program.cs` انجام می‌شود.
- خط `UseHttpsRedirection` در محیط لوکال باعث دردسر می‌شود، بنابراین آن را حذف کردم.
- CORS باید هم در `builder.Services` ثبت (Register) شود و هم با `app.UseCors` فعال (Use) شود.

---

## روز ۲ (تاریخ: 2026/11/07)
### کارهای انجام شده:
- مرتب‌سازی ساختار Solution (ساخت پوشه‌های `src` و `Services`).
- نصب پکیج‌های Entity Framework Core (نسخه 8.0.0).
- ساخت `CatalogContext.cs` و اتصال به دیتابیس.
- تنظیم Connection String در فایل `appsettings.Development.json`.
- ساخت اولین Migration با نام `InitialCreate`.
- اجرای موفق `Update-Database` و ساخت دیتابیس `CatalogDb`.

### یادگیری‌ها:
- برای اجرای دستورات `Add-Migration`، حتماً باید پکیج `Microsoft.EntityFrameworkCore.Tools` نصب باشد.
- بعد از نصب پکیج Tools، باید ویژوال استودیو را ری‌استارت کرد تا Package Manager Console دستورات را شناسایی کند.
- Migration یک پل ارتباطی بین مدل کد و دیتابیس واقعی است.

### مشکلات و راه‌حل‌ها:
- مشکل: دستور `Add-Migration` شناخته نمی‌شد. راه‌حل: پکیج `Microsoft.EntityFrameworkCore.Tools` را نصب کردم و ویژوال استودیو را ری‌استارت کردم.

---

## روز ۳ (تاریخ: 2026/11/08)
### کارهای انجام شده:
- ساخت ساختار لایه Domain (پوشه‌های `SeedWork`، `AggregatesModel` و `Exceptions`).
- پیاده‌سازی کلاس‌های پایه `Entity` و اینترفیس `IAggregateRoot`.
- ساخت `CatalogDomainException` برای مدیریت خطاهای مربوط به قوانین کسب‌وکار.
- پیاده‌سازی ریشه Aggregate (کلاس `CatalogItem`) همراه با قوانین کسب‌وکار کپسوله‌شده (Invariants).
- اتصال `CatalogContext` به جدول `CatalogItem` و اجرای موفق Migration دوم (`AddCatalogItemTable`) برای ساخت جدول در دیتابیس.

### یادگیری‌ها:
- در DDD، قوانین کسب‌وکار (مثل منفی نشدن موجودی) باید داخل خود موجودیت دامنه (Domain Entity) باشند، نه در لایه Application.
- پراپرتی‌ها باید `private set` باشند تا از تغییر مستقیم آن‌ها از بیرون جلوگیری شود.
- `IAggregateRoot` یک اینترفیس نشانه‌گذار (Marker) برای شناسایی ریشه یک Aggregate است.

### مشکلات و راه‌حل‌ها:
- (مشکلی برای روز ۳ وجود نداشت)

## روز ۴ و ۵ (تاریخ: 2026/11/10)
### کارهای انجام شده:
- نصب و راه‌اندازی پکیج‌های `MediatR` و `FluentValidation.AspNetCore`.
- پیاده‌سازی CQRS با استفاده از `MediatR` (ساخت `CreateCatalogCommand`، `Handler` و `Validator`).
- پیاده‌سازی `TransactionBehavior` برای مدیریت خودکار تراکنش‌های دیتابیس.
- ساخت `CatalogController` و تست موفق ثبت اولین محصول (Product) از طریق Swagger.
- تست اتصال کامل: درخواست HTTP -> MediatR -> Handler -> دیتابیس.

### یادگیری‌ها:
- `MediatR` یک پیاده‌سازی از الگوی Mediator است که لایه Presentation (کنترلر) را از منطق تجاری (Handler) جدا می‌کند و برای CQRS عالی است.
- `AbstractValidator` در FluentValidation اجازه می‌دهد قوانین را از DTO جدا کنیم.
- `TransactionBehavior` باعث می‌شود بدون تکرار کد `BeginTransaction` در هر Handler، همه Commandها به صورت خودکار در یک تراکنش اجرا شوند.

### مشکلات و راه‌حل‌ها:
- مشکل: خطای `The attribute "Include" in element <PackageReference> is unrecognized`. راه‌حل: ساختار فایل `.csproj` به هم ریخته بود (پکیج‌ها داخل تگ اشتباهی بودند). فایل را بازنویسی کردم.

## روز ۶ (تاریخ: 2026/11/12)
### کارهای انجام شده:
- پیاده‌سازی سمت Query در CQRS (ساخت `GetCatalogItemsQuery` و `Handler`).
- استفاده از `DTO` برای جدا کردن مدل خواندن از موجودیت‌های دامنه.
- افزودن Endpoint `GET /api/Catalog` به کنترلر و تست موفق دریافت لیست محصولات از دیتابیس.

### یادگیری‌ها:
- در CQRS، برای خواندن داده‌ها نیازی به رعایت محدودیت‌های Aggregate نیست و می‌توان مستقیماً از `DTO` استفاده کرد.
- `CancellationToken` در Queryها برای لغو عملیات در صورت قطع شدن درخواست کاربر و جلوگیری از هدر رفتن منابع استفاده می‌شود.

## روز ۷ (تاریخ: 2026/11/12)
### کارهای انجام شده:
- پیاده‌سازی `GlobalExceptionHandler` با استفاده از `IExceptionHandler`.
- مدیریت خطاهای `CatalogDomainException` (کد 400) و خطاهای عمومی (کد 500).
- تست موفق خطای قیمت منفی با دریافت پاسخ استاندارد `ProblemDetails` (کد 400 به جای 500).

### یادگیری‌ها:
- استفاده از `IExceptionHandler` در .NET 8 جایگزین روش‌های قدیمی `try-catch` در Middleware شده است.
- `ProblemDetails` یک استاندارد برای برگرداندن خطاها در APIهاست که خوانایی را برای فرانت‌اند بیشتر می‌کند.
- برگرداندن `true` از متد `TryHandleAsync` به ASP.NET Core می‌گوید که "من خطا را مدیریت کردم، خودت کاری نکن".

## روز ۸ (تاریخ: 2026/11/12)
### کارهای انجام شده:
- ساخت پروژه تست `Catalog.API.Tests` با xUnit.
- نوشتن تست برای `CatalogItem` (قیمت منفی و موجودی منفی).
- نوشتن تست برای `CreateCatalogCommandHandler` با استفاده از `UseInMemoryDatabase`.
- اجرای موفقیت‌آمیز همه تست‌ها.

### یادگیری‌ها:
- `[Fact]` برای تعریف متد تست در xUnit.
- `Assert.Throws` بررسی می‌کند که آیا خطای مورد انتظار پرتاب می‌شود یا نه.
- `UseInMemoryDatabase` به ما اجازه می‌دهد بدون نیاز به SQL Server، کدهای EF Core را تست کنیم.
- تست واحد از خراب شدن قابلیت‌های قبلی در صورت تغییر کد جلوگیری می‌کند (Regression).

## روز ۹ (تاریخ: 2026/11/12)
### کارهای انجام شده:
- نصب پکیج‌های `Dapper` و `Microsoft.Data.SqlClient`.
- تنظیم `IDbConnection` در `Program.cs` برای اتصال Dapper به دیتابیس.
- بازنویسی `GetCatalogItemsQueryHandler` با استفاده از Dapper (کوئری مستقیم SQL) به جای EF Core.

### یادگیری‌ها:
- Dapper یک Micro-ORM است که سرعت بسیار بالایی در خواندن داده‌ها (Read) دارد.
- در معماری CQRS، برای بخش خواندن (Query) معمولاً از Dapper و برای بخش نوشتن (Command) از EF Core استفاده می‌شود.
- `QueryAsync<T>` در Dapper نتایج کوئری SQL را مستقیماً به DTOها نگاشت (Map) می‌کند.

## روز ۱۰ (تاریخ: 2026/11/12)
### کارهای انجام شده:
- افزودن متد `UpdatePrice` به `CatalogItem` برای رعایت قوانین دامنه.
- پیاده‌سازی `UpdateCatalogCommand` و `Handler` برای ویرایش قیمت و موجودی.
- پیاده‌سازی `DeleteCatalogCommand` و `Handler` برای حذف محصول.
- افزودن Endpointهای `PUT` و `DELETE` به `CatalogController` و تست موفق با Swagger.

### یادگیری‌ها:
- در DDD، برای تغییر هر ویژگی، باید از متدهای موجودیت (مثل `UpdatePrice`) استفاده کنیم، نه اینکه مستقیماً Property را تغییر دهیم.
- `PUT` برای به‌روزرسانی کامل و `DELETE` برای حذف منابع در REST API استفاده می‌شود.
- خطای `Id mismatch` زمانی رخ می‌دهد که Id در URL با Id در Body درخواست فرق داشته باشد.

## روز ۱۱ (تاریخ: 2026/11/19)
### کارهای انجام شده:
- نوشتن `Dockerfile` با تکنیک Multi-stage Build برای `Catalog.API`.
- نوشتن فایل `docker-compose.yml` برای راه‌اندازی همزمان API و SQL Server.
- حل مشکل دانلود ایمیج SQL Server با استفاده از آینه (Mirror) داخلی.
- حل مشکل تداخل پورت ۱۴۳۳ (تغییر به ۱۴۳۴ در سمت ویندوز).
- حل مشکل رمز عبور SQL Server (استفاده از رمز قوی‌تر `ShopProject!123`).
- اجرای موفق پروژه با دستور `docker compose up --build -d` و تست Swagger در پورت 8080.
- اجرای موفق Migration روی دیتابیس داکر.

### یادگیری‌ها:
- Multi-stage Build باعث کاهش حجم Image نهایی می‌شود.
- `docker-compose` شبکه داخلی ایجاد می‌کند که سرویس‌ها با نام سرویس (مثل `sqldata`) به هم وصل می‌شوند.
- برای حل تحریم، می‌توان از آینه‌های داخلی (مثل `kargadan.ir` یا `mcr-mirror.liara.ir`) برای دانلود ایمیج‌ها استفاده کرد.
- اگر پورت ۱۴۳۳ روی ویندوز اشغال باشد، می‌توان آن را به ۱۴۳۴ تغییر داد.
- SQL Server رمزهای ساده (مثل `ShopProject`) را قبول نمی‌کند و به رمز قوی‌تر (حداقل ۸ کاراکتر با حروف بزرگ، کوچک، عدد و نماد) نیاز دارد.

## روز ۱۲ (تاریخ: 2026/11/20)
### کارهای انجام شده:
- ساخت پروژه `Discount.API` با دیتابیس PostgreSQL (برای تخفیف‌ها).
- تعریف فایل `discount.proto` (قرارداد ارتباط).
- پیاده‌سازی سرور gRPC در Discount (`DiscountGrpcService`).
- تنظیم کلاینت gRPC در Catalog (`AddGrpcClient`).
- رفع خطای `AddGrpcClient` با نصب پکیج `Grpc.Net.ClientFactory`.
- رفع خطای ساخت کلاینت gRPC با حذف تگ تکراری `Protobuf` در فایل `.csproj`.

### یادگیری‌ها:
- gRPC یک قرارداد (Contract) مبتنی بر فایل `.proto` است که هم برای سرور و هم برای کلاینت باید کپی و تنظیم شود.
- `GrpcServices="Server"` برای پروژه‌ای است که سرویس را ارائه می‌دهد و `GrpcServices="Client"` برای پروژه‌ای که از آن سرویس استفاده می‌کند.
- پکیج `Grpc.Net.ClientFactory` برای استفاده از `AddGrpcClient` در DI لازم است.

## روز ۱۳ (تاریخ: 2026/11/20)
### کارهای انجام شده:
- اضافه کردن سرویس `Discount.API` و دیتابیس PostgreSQL به `docker-compose.yml`.
- ساخت جدول `Discounts` و داده‌های تستی با فایل `init.sql`.
- تغییر `GetCatalogItemsQueryHandler` برای دریافت تخفیف هر محصول از طریق gRPC.
- تست موفق لیست محصولات با تخفیف (فیلد `DiscountAmount`) در Swagger.

### یادگیری‌ها:
- برای ارتباط بین میکروسرویس‌ها در محیط داکر، باید از نام سرویس (مثل `discount-api`) استفاده کرد، نه `localhost`.
- استفاده از فایل `init.sql` برای ساخت جداول و داده‌های اولیه در PostgreSQL.
- در Queryها می‌توانیم به سرویس‌های دیگر وصل شویم و اطلاعات را تجمیع کنیم (الگوی Aggregator).

## روز ۱۴ (تاریخ: 2026/12/04)
### کارهای انجام شده:
- نصب و راه‌اندازی `MassTransit` و `RabbitMQ` در سرویس‌های Catalog و Discount.
- پیاده‌سازی Publisher در `Discount.API` (ارسال `DiscountCreatedEvent` هنگام ثبت تخفیف).
- پیاده‌سازی Consumer در `Catalog.API` (دریافت Event و لاگ کردن آن).
- ساخت `DiscountController` برای ثبت تخفیف از طریق Swagger.
- تست موفق ارتباط غیرهمزمان (ثبت تخفیف در Discount، مشاهده صف در RabbitMQ و دریافت لاگ در Catalog).

### یادگیری‌ها:
- `MassTransit` لایه ارتباطی بین کد و RabbitMQ را ساده می‌کند.
- `IPublishEndpoint` برای ارسال پیام و `IConsumer<T>` برای دریافت پیام استفاده می‌شود.
- RabbitMQ Management UI (پورت 15672) برای مانیتور کردن صف‌ها بسیار کاربردی است.

## روز ۱۵ (تاریخ: 2026/12/04)
### کارهای انجام شده:
- نصب و راه‌اندازی کتابخانه `Polly` در سرویس Catalog.
- پیاده‌سازی سیاست `Retry` (تلاش مجدد) برای ارتباط gRPC با سرویس Discount.
- پیاده‌سازی سیاست `Circuit Breaker` برای جلوگیری از ارسال درخواست‌های بی‌فایده در صورت قطعی سرویس.
- تست موفق سناریوی قطعی سرویس Discount (دریافت لیست محصولات با تخفیف صفر به جای کرش کردن).

### یادگیری‌ها:
- Polly یکی از ابزارهای اصلی برای پیاده‌سازی الگوهای Resilience در میکروسرویس‌هاست.
- `WaitAndRetryAsync` برای تلاش مجدد با فاصله زمانی (Exponential Backoff) استفاده می‌شود.
- `CircuitBreakerAsync` مدار را بعد از تعداد مشخصی خطا قطع می‌کند تا سرویس فرصت بازیابی داشته باشد.
- همیشه باید یک Fallback (مثل `try-catch`) داشته باشیم تا در صورت شکست نهایی، برنامه از کار نیفتد.

## روز ۱۶ (تاریخ: 2026/12/09)
### کارهای انجام شده:
- حل مشکل ساخت جدول `Discounts` با استفاده از `DatabaseInitializer`.
- حل مشکل عدم بالا آمدن کانتینرها (اجرای مجدد `docker compose up -d`).
- تست موفق ثبت تخفیف و دریافت آن در Catalog از طریق Swagger.

### یادگیری‌ها:
- همیشه با `docker ps` چک کن که همه کانتینرها (با پیشوند `shop-`) در حال اجرا هستند.
- ساخت جدول در کد (با `DatabaseInitializer`) راه‌حل مطمئن‌تری نسبت به `init.sql` است.

## روز ۱۷ (تاریخ: 2026/12/09)
### کارهای انجام شده:
- پیاده‌سازی احراز هویت با API Key.
- حل مشکل اتصال به دیتابیس SQL Server و ساخت `CatalogDb`.
- اجرای خودکار Migrationها با `dbContext.Database.Migrate()`.
- تست موفق `GET /api/Catalog` با API Key (دریافت 200 OK و لیست خالی).

### یادگیری‌ها:
- API Key روش ساده‌تری برای احراز هویت بین سرویس‌هاست.
- `dbContext.Database.Migrate()` از اجرای دستی `dotnet ef` جلوگیری می‌کند.