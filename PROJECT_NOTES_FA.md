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

---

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


---

## روز ۶ (تاریخ: 2026/11/12)
### کارهای انجام شده:
- پیاده‌سازی سمت Query در CQRS (ساخت `GetCatalogItemsQuery` و `Handler`).
- استفاده از `DTO` برای جدا کردن مدل خواندن از موجودیت‌های دامنه.
- افزودن Endpoint `GET /api/Catalog` به کنترلر و تست موفق دریافت لیست محصولات از دیتابیس.

### یادگیری‌ها:
- در CQRS، برای خواندن داده‌ها نیازی به رعایت محدودیت‌های Aggregate نیست و می‌توان مستقیماً از `DTO` استفاده کرد.
- `CancellationToken` در Queryها برای لغو عملیات در صورت قطع شدن درخواست کاربر و جلوگیری از هدر رفتن منابع استفاده می‌شود.

---

## روز ۷ (تاریخ: 2026/11/12)
### کارهای انجام شده:
- پیاده‌سازی `GlobalExceptionHandler` با استفاده از `IExceptionHandler`.
- مدیریت خطاهای `CatalogDomainException` (کد 400) و خطاهای عمومی (کد 500).
- تست موفق خطای قیمت منفی با دریافت پاسخ استاندارد `ProblemDetails` (کد 400 به جای 500).

### یادگیری‌ها:
- استفاده از `IExceptionHandler` در .NET 8 جایگزین روش‌های قدیمی `try-catch` در Middleware شده است.
- `ProblemDetails` یک استاندارد برای برگرداندن خطاها در APIهاست که خوانایی را برای فرانت‌اند بیشتر می‌کند.
- برگرداندن `true` از متد `TryHandleAsync` به ASP.NET Core می‌گوید که "من خطا را مدیریت کردم، خودت کاری نکن".

---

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

---

## روز ۹ (تاریخ: 2026/11/12)
### کارهای انجام شده:
- نصب پکیج‌های `Dapper` و `Microsoft.Data.SqlClient`.
- تنظیم `IDbConnection` در `Program.cs` برای اتصال Dapper به دیتابیس.
- بازنویسی `GetCatalogItemsQueryHandler` با استفاده از Dapper (کوئری مستقیم SQL) به جای EF Core.

### یادگیری‌ها:
- Dapper یک Micro-ORM است که سرعت بسیار بالایی در خواندن داده‌ها (Read) دارد.
- در معماری CQRS، برای بخش خواندن (Query) معمولاً از Dapper و برای بخش نوشتن (Command) از EF Core استفاده می‌شود.
- `QueryAsync<T>` در Dapper نتایج کوئری SQL را مستقیماً به DTOها نگاشت (Map) می‌کند.

---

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

---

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

---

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

---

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

---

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

---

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

---

## روز ۱۶ (تاریخ: 2026/12/09)
### کارهای انجام شده:
- حل مشکل ساخت جدول `Discounts` با استفاده از `DatabaseInitializer`.
- حل مشکل عدم بالا آمدن کانتینرها (اجرای مجدد `docker compose up -d`).
- تست موفق ثبت تخفیف و دریافت آن در Catalog از طریق Swagger.

### یادگیری‌ها:
- همیشه با `docker ps` چک کن که همه کانتینرها (با پیشوند `shop-`) در حال اجرا هستند.
- ساخت جدول در کد (با `DatabaseInitializer`) راه‌حل مطمئن‌تری نسبت به `init.sql` است.

---

## روز ۱۷ (تاریخ: 2026/12/09)
### کارهای انجام شده:
- پیاده‌سازی احراز هویت با API Key.
- حل مشکل اتصال به دیتابیس SQL Server و ساخت `CatalogDb`.
- اجرای خودکار Migrationها با `dbContext.Database.Migrate()`.
- تست موفق `GET /api/Catalog` با API Key (دریافت 200 OK و لیست خالی).

### یادگیری‌ها:
- API Key روش ساده‌تری برای احراز هویت بین سرویس‌هاست.
- `dbContext.Database.Migrate()` از اجرای دستی `dotnet ef` جلوگیری می‌کند.

---
## روز ۱۸ (تاریخ: 2026/12/18)
### کارهای انجام شده:
- ساخت پروژه `Order.API` با ASP.NET Core Web API (.NET 8).
- نصب و تنظیم پکیج‌های NuGet مورد نیاز (MediatR، EF Core SQL Server، gRPC Client/Factory/Tools، Google.Protobuf، FluentValidation).
- ساخت ساختار پوشه‌های Clean Architecture (`Application`، `Controllers`، `Domain`، `Infrastructure`، `Sagas`).
- پیاده‌سازی کلاس‌های پایه لایه Domain (`Entity`، `AggregateRoot`، `IDomainEvent`).
- پیاده‌سازی ریشه Aggregate به نام `Order` همراه با قوانین کسب‌وکار و انتقال وضعیت‌ها.
- ساخت `OrderItem`، `OrderStatus` و `OrderDomainException`.
- طراحی مدل‌های وضعیت Saga (`OrderSagaState`، `SagaStatus`) با فلگ‌های صریح برای منطق Compensation.
- ساخت `OrderContext` با DbSetهای `Orders`، `OrderItems` و `SagaStates` (با alias برای جلوگیری از تداخل namespace).
- تنظیم اولیه `Program.cs` و `appsettings.json` (Connection String برای داکر در آینده).

### یادگیری‌ها:
- نام کلاس `Order` با namespace پروژه (`Order.API`) تداخل دارد؛ استفاده از type alias (`OrderEntity`) این مشکل را در `OrderContext` حل می‌کند.
- در EF Core از `OwnsMany` برای نگاشت `OrderItem` به‌عنوان بخشی از Aggregate `Order` استفاده می‌شود، بدون نیاز به DbSet جداگانه.
- مدل‌های Saga باید فلگ‌های بولی صریح (`InventoryReserved`، `DiscountApplied`، `PaymentProcessed`) داشته باشند تا منطق Compensation دقیق‌تر باشد.
- در DDD، تغییر وضعیت موجودیت باید از طریق متدهای دامنه انجام شود، نه تغییر مستقیم Property.

### مشکلات و راه‌حل‌ها:
- مشکل: خطای `'Order' is a namespace but is used like a type` در `OrderContext`.
  راه‌حل: افزودن alias با `using OrderEntity = Order.API.Domain.AggregatesModel.OrderAggregate.Order;`.
- مشکل: خطای `Cannot convert lambda expression to type 'string'` در `OwnsMany`.
  راه‌حل: افزودن `using Microsoft.EntityFrameworkCore.Metadata;` و هماهنگ کردن نسخه پکیج‌های EF Core (8.0.34).
- مشکل: پکیج `Npgsql 8.0.2` دارای آسیب‌پذیری با شدت بالا (CVE-2024-32655) بود.
  راه‌حل: به‌روزرسانی Npgsql به نسخه `8.0.3` در `.csproj` مربوطه.

  ---

  ## روز ۱۹ (تاریخ: 2026/12/18)
### کارهای انجام شده:
- ساخت اینترفیس‌های Application (`IInventoryService`، `IDiscountService`، `IPaymentService`).
- پیاده‌سازی کلاینت‌های gRPC (`InventoryGrpcClient`، `DiscountGrpcClient`) با رفتار شبیه‌سازی‌شده.
- پیاده‌سازی `PaymentSimulator` (شبیه‌سازی شکست پرداخت برای مبالغ بالای ۱۰۰۰).
- پیاده‌سازی `OrderSagaOrchestrator` با منطق Compensation مبتنی بر فلگ‌های صریح.
- ثبت همه سرویس‌ها در `Program.cs`.

### یادگیری‌ها:
- جدا کردن قراردادهای سرویس (اینترفیس‌ها) از پیاده‌سازی باعث Mock کردن راحت در تست‌ها می‌شود.
- Orchestrator باید Compensation را به ترتیب معکوس اجرا کند (Payment → Discount → Inventory).
- فلگ‌های بولی صریح در وضعیت Saga (`InventoryReserved`، `DiscountApplied`، `PaymentProcessed`) برای تصمیم‌گیری Compensation قابل‌اعتمادتر از Enum هستند.
- `Task.Delay` در کلاینت‌های شبیه‌سازی‌شده، تأخیر شبکه واقعی را برای تست جریان‌های async شبیه‌سازی می‌کند.

### مشکلات و راه‌حل‌ها:
- (مشکلی برای روز ۱۹ وجود نداشت)

---

## روز ۲۰ (تاریخ: 2026/12/18)
### کارهای انجام شده:
- کپی کردن `discount.proto` از Discount.API به Order.API (با GrpcServices=Client).
- ساخت `catalog.proto` برای قرارداد رزرو/آزادسازی موجودی.
- پیاده‌سازی کلاینت‌های واقعی gRPC (`InventoryGrpcClient`، `DiscountGrpcClient`).
- پیاده‌سازی MediatR Command (`CreateOrderCommand`، `Validator`، `Handler`).
- ساخت `OrdersController` با Endpoint `POST /api/Orders`.
- ثبت MediatR و کلاینت‌های gRPC در `Program.cs`.

### یادگیری‌ها:
- کلاینت‌های gRPC در Order با `AddGrpcClient<T>` و آدرس سرویس‌ها ثبت می‌شوند.
- Handler در MediatR می‌تواند پس از ذخیره Order، اجرای Saga را هماهنگ کند.
- `RuleForEach` و `ChildRules` در FluentValidation برای اعتبارسنجی آیتم‌های تودرتو عالی هستند.
- `CancellationToken` باید در کل زنجیره (Controller → Handler → Saga → gRPC) منتقل شود.
- namespace داخل `discount.proto` برابر `Discount.Grpc` است و کلاس سرویس `DiscountService` نام دارد (نه `DiscountGrpc`).

### مشکلات و راه‌حل‌ها:
- مشکل: خطای پیدا نشدن `DiscountGrpc` در Order.API.
  راه‌حل: هماهنگ کردن `using` با `option csharp_namespace = "Discount.Grpc"` و استفاده از `DiscountService.DiscountServiceClient`.

  ---

  ## روز ۲۱ (تاریخ: 2026/12/18)
### کارهای انجام شده:
- افزودن موجودیت `StockReservation` به دامنه Catalog برای رهگیری موجودی رزروشده به ازای هر سفارش.
- به‌روزرسانی `CatalogContext` با DbSet `StockReservations` و تنظیمات مدل.
- پیاده‌سازی کامل `CatalogGrpcService` (ReserveInventory + ReleaseInventory با ذخیره‌سازی واقعی).
- افزودن Migration برای جدول `StockReservations`.
- بررسی منطق Compensation در `OrderSagaOrchestrator` (ترتیب معکوس: Payment → Discount → Inventory).

### یادگیری‌ها:
- برای Release واقعی موجودی، باید رزروها را ذخیره کنیم (نه فقط کاهش موجودی).
- `StockReservation` به‌عنوان دفتر کل بین سفارش و محصول عمل می‌کند و Release را idempotent می‌کند.
- Migrationها باید ساخته شوند ولی فقط در محیط Docker اجرا شوند (روز ۲۷).
- Compensation باید به ترتیب معکوس مراحل Saga اجرا شود تا یکپارچگی حفظ شود.

### مشکلات و راه‌حل‌ها:
- (مشکلی برای روز ۲۱ وجود نداشت)

---

## روز ۲۲ (تاریخ: 2026/12/18)
### کارهای انجام شده:
- ساخت پروژه `Order.API.Tests` (xUnit) و ارجاع به `Order.API`.
- نصب پکیج‌های Moq و EF Core InMemory.
- ساخت Helper به نام `InMemoryContextFactory` برای تست‌های ایزوله دیتابیس.
- نوشتن ۳ تست واحد برای `OrderSagaOrchestrator`:
  - مسیر موفق (همه مراحل موفق → Completed).
  - شکست پرداخت (Compensation اجرا می‌شه → Failed).
  - شکست موجودی (بدون Compensation → Failed).
- اجرای موفق همه تست‌ها (۳ تست Order + ۴ تست Catalog = ۷ سبز).

### یادگیری‌ها:
- `Setup(...).ReturnsAsync(...)` در Moq اجازه می‌دهد اینترفیس‌های gRPC را تمیز Mock کنیم.
- `UseInMemoryDatabase` با نام یکتا برای هر تست، ایزوله بودن را تضمین می‌کند.
- `Times.Once` / `Times.Never` در `Verify` تأیید می‌کند که Compensation صدا زده شده (یا نشده).
- تست کردن هر دو مسیر موفق و شکست برای صحت Saga ضروری است.
- `NullLogger<T>.Instance` جایگزین تمیزتری برای Mock کردن `ILogger<T>` با Moq است.
- پراپرتی‌های محاسباتی (مثل `OrderItem.Total => UnitPrice * Quantity`) نباید در `OwnsMany` نگاشت شوند چون setter/backing field ندارند.

### مشکلات و راه‌حل‌ها:
- مشکل: خطای `No backing field could be found for property 'OrderItem.Total'`.
  راه‌حل: حذف `ib.Property(i => i.Total);` از `OwnsMany`. مقدار `Total` موقع خواندن محاسبه می‌شود و ذخیره نمی‌شود.
- مشکل: `OrderItem.Id` در Owned Type باعث تداخل tracking در InMemory می‌شد.
  راه‌حل: افزودن `ib.Property(i => i.Id).ValueGeneratedNever();` داخل `OwnsMany`.

  ---

  ## روز ۲۳ (تاریخ: 2026/12/18)
### کارهای انجام شده:
- نصب پکیج‌های Polly و Microsoft.Extensions.Http.Polly در Order.API.
- ساخت کلاس `ResiliencePolicies` با سیاست‌های Retry (Exponential Backoff) و CircuitBreaker.
- اعمال سیاست‌ها روی هر دو کلاینت gRPC (Catalog و Discount) با `AddPolicyHandler`.
- تأیید رفتار Fallback در کلاینت‌های gRPC (برگرداندن false / 0m در صورت خطا).
- افزودن یک تست Resilience برای اطمینان از Fail شدن Graceful در صورت پرتاب `RpcException`.

### یادگیری‌ها:
- خطاهای gRPC به‌صورت `Grpc.Core.RpcException` پرتاب می‌شوند، نه `HttpRequestException`؛ سیاست‌های Polly باید این نوع را مدیریت کنند.
- `AddPolicyHandler` سیاست‌ها را روی `HttpClient` مورد استفاده کانال gRPC زنجیر می‌کند.
- ترکیب Retry + CircuitBreaker از شکست‌های زنجیره‌ای در میکروسرویس‌ها جلوگیری می‌کند.
- Fallback (try-catch با برگرداندن مقدار پیش‌فرض) داخل کلاینت باعث می‌شود Saga به‌جای استثنا، boolean/صفر دریافت کند.

### مشکلات و راه‌حل‌ها:
- (مشکلی برای روز ۲۳ وجود نداشت)

---

## روز ۲۴ (تاریخ: 2026/12/18)
### کارهای انجام شده:
- افزودن احراز هویت با API Key از طریق `ApiKeyMiddleware` سفارشی (بررسی هدر `X-Api-Key`).
- مستثنی کردن مسیر `/swagger` از نیاز به API Key.
- پیاده‌سازی `GlobalExceptionHandler` با استفاده از `IExceptionHandler` (مثل روز ۷ Catalog).
- نگاشت `OrderDomainException` به 400 ProblemDetails و سایر خطاها به 500.
- به‌روزرسانی `Program.cs` برای ثبت Exception Handler و Middleware.

### یادگیری‌ها:
- `IExceptionHandler` در .NET 8 جایگزین مدرن try-catch در Middleware سفارشی است.
- `ProblemDetails` پاسخ‌های خطا را در سراسر میکروسرویس‌ها استاندارد می‌کند (هماهنگ با Catalog).
- Middleware مربوط به API Key باید بعد از `UseAuthorization()` و قبل از `MapControllers()` اجرا شود.
- مسیر Swagger باید از بررسی API Key مستثنی شود تا تست محلی ممکن باشد.

### مشکلات و راه‌حل‌ها:
- (مشکلی برای روز ۲۴ وجود نداشت)


---

## روز ۲۵ (تاریخ: 2026/12/18)
### کارهای انجام شده:
- ساخت `Dockerfile` برای Order.API (Multi-stage build، مثل Catalog).
- افزودن سرویس `order-api` به `docker-compose.yml` (پورت 8082، اشتراکی با `sqldata`).
- بررسی `appsettings.json` (ConnectionString، Services، ApiKey).
- تأیید عدم نیاز به تغییر `init.sql` (EF Core Migrate خودش دیتابیس را می‌سازد).
- **Docker اجرا نشد** (موکول به روز ۲۷).

### یادگیری‌ها:
- یک نمونه SQL Server می‌تواند چند دیتابیس (`CatalogDb`، `ShopOrderDb`) داشته باشد — نیازی به کانتینر جدا نیست.
- متغیرهای محیطی در `docker-compose.yml` روی `appsettings.json` اولویت دارند (مثل `Services__Catalog`).
- Dockerfile چندمرحله‌ای حجم Image نهایی را با جدا کردن build از runtime کم می‌کند.
- `db.Database.Migrate()` در Program.cs نیاز به `init.sql` دستی برای Order را حذف می‌کند.

### مشکلات و راه‌حل‌ها:
- (مشکلی برای روز ۲۵ وجود نداشت)

---

## روز ۲۶ (تاریخ: 2026/12/18)
### کارهای انجام شده:
- به‌روزرسانی `README.md` با معماری سه‌سرویسی و مستندسازی Saga.
- به‌روزرسانی `PROJECT-NOTES.md` و `PROJECT_NOTES_FA.md` (معماری کلی، ساختار پوشه‌ها، روزهای ۱۸ تا ۲۶).

### یادگیری‌ها:
- مستندسازی شفاف منطق Compensation برای ویترین رزومه حیاتی است.
- همگام نگه داشتن یادداشت‌های انگلیسی و فارسی به یکدستی کمک می‌کند.

### مشکلات و راه‌حل‌ها:
- (مشکلی برای روز ۲۶ وجود نداشت)

---

## روز ۲۷ (تاریخ: 2026/12/18)
### کارهای انجام شده:
- کد همه سرویس‌ها (Catalog، Discount، Order) کامل است.
- هر ۷ تست واحد پاس می‌شوند.
- فایل‌های Migration برای همه سرویس‌ها ساخته شده‌اند.
- پیکربندی Docker Compose آماده است (۳ API + SQL Server + PostgreSQL + RabbitMQ).
- README و PROJECT-NOTES تا روز ۲۶ به‌روز شده‌اند.

### در انتظار (منتقل به روز ۲۸):
- تأیید end-to-end داکر به دلیل ناپایداری آینه MCR
  (`docker-mcr-mirror.kargadan.ir` خطای `unexpected EOF` می‌دهد) مسدود شده است.
- به محض پایدار شدن آینه/شبکه دوباره تلاش می‌شود.

---

## روز ۲۸ (تاریخ: 2026/12/19)
### کارهای انجام شده:
- ساخت `OrderDto` و `OrderItemDto` برای جداسازی مدل خواندن.
- پیاده‌سازی `GetOrderByIdQuery` + Handler (با `Include` برای Items).
- پیاده‌سازی `GetOrdersQuery` + Handler (مرتب‌شده بر اساس CreatedAt نزولی).
- به‌روزرسانی `OrdersController` با `GET /api/Orders/{id}` و `GET /api/Orders`.
- افزودن تست واحد برای `GetOrderByIdQueryHandler` (پیدا شد / پیدا نشد).
- **Docker اجرا نشد** (طبق برنامه: اول کد، آخر Docker).

### یادگیری‌ها:
- در CQRS، سمت Query از DTO استفاده می‌کند (نه Domain Entity).
- `Include(o => o.Items)` با Owned Type (`OwnsMany`) کار می‌کند.
- پراپرتی‌های محاسباتی مثل `Total` ممکن است در `Select` EF Core قابل ترجمه نباشند؛ در این صورت دستی محاسبه شوند.

### مشکلات و راه‌حل‌ها:
- (مشکلی برای روز ۲۸ وجود نداشت)

---

## روز ۲۹ (تاریخ: 2026/12/24)
### کارهای انجام شده:
- پیاده‌سازی Outbox Pattern (`OutboxMessage`، `IOutboxWriter`، `OutboxPublisherService`).
- افزودن `OrderCompletedEvent` / `OrderFailedEvent`.
- یکپارچه‌سازی Outbox در `OrderSagaOrchestrator`.

### یادگیری‌ها:
- Outbox تضمین می‌کند Eventها در صورت خرابی RabbitMQ از دست نروند.

## روز ۳۰ (تاریخ: 2026/12/24)
### کارهای انجام شده:
- افزودن Idempotency Key (`IdempotencyRecord`، `IIdempotencyService`).
- به‌روزرسانی `OrdersController` برای بررسی هدر `Idempotency-Key`.

## روز ۳۱ (تاریخ: 2026/12/24)
### کارهای انجام شده:
- ساخت `Basket.API` با Redis.
- پیاده‌سازی `CustomerBasket`، `BasketItem`، `IBasketRepository`، `RedisBasketRepository`.
- افزودن کلاینت gRPC به Catalog برای دریافت قیمت محصول.
- ساخت `BasketController` با Endpointهای GET/POST/DELETE.

## روز ۳۲ (تاریخ: 2026/12/24)
### کارهای انجام شده:
- ساخت `ApiGateway` با Ocelot.
- تنظیم `ocelot.json` برای مسیریابی به Catalog، Order، Basket.

## روز ۳۳ (تاریخ: 2026/12/24)
### کارهای انجام شده:
- افزودن Health Checks (`/health`، `/health/ready`، `/health/live`) به همه سرویس‌ها.
- `AddDbContextCheck` (Catalog، Order)، `AddNpgSql` (Discount)، `AddRedis` (Basket).

## روز ۳۴ (تاریخ: 2026/12/24)
### کارهای انجام شده:
- افزودن Serilog به همه سرویس‌ها (Console + File sinks).
- تنظیم لاگ ساختاریافته با `Enrich.WithMachineName()`.

## روز ۳۵ (تاریخ: 2026/12/24)
### کارهای انجام شده:
- افزودن OpenTelemetry (Distributed Tracing) به همه سرویس‌ها.
- تنظیم Console Exporter + AspNetCore/HttpClient/gRPC instrumentation.

## روز ۳۶ (تاریخ: 2026/12/24)
### کارهای انجام شده:
- پیاده‌سازی `OrderCreatedEvent` که از طریق Outbox publish می‌شود.
- ساخت `OrderCreatedConsumer` در `Basket.API` برای خالی کردن سبد بعد از سفارش.

## روز ۳۷ (تاریخ: 2026/12/24)
### کارهای انجام شده:
- افزودن Integration Tests با `WebApplicationFactory`.
- ساخت `CustomWebApplicationFactory` با InMemory DB و MassTransit InMemory.
- نوشتن ۳ تست Integration برای `OrdersController`.
- هر ۱۷ تست سبز (۱۱ Order + ۴ Catalog + ۲ Basket).

## روز ۳۸ (تاریخ: 2026/12/24)
### کارهای انجام شده:
- افزودن Rate Limiting به Order، Catalog، Discount و Basket.
- تنظیم Fixed Window، Sliding Window و Token Bucket.

## روز ۳۹ (تاریخ: 2026/12/24)
### کارهای انجام شده:
- ساخت GitHub Actions CI Pipeline (`.github/workflows/ci.yml`).
- Pipeline روی push/PR اجرا می‌شود: Restore → Build → Test.
- تأیید موفقیت CI روی GitHub.

## روز ۴۰ (تاریخ: 2026/12/24)
### کارهای انجام شده:
- مستندسازی روزهای ۲۸ تا ۳۹ در PROJECT-NOTES و PROJECT_NOTES_FA.
- بررسی نهایی همه سرویس‌ها و تنظیمات.
- آماده برای تأیید end-to-end داکر.

### یادگیری‌ها:
- مستندسازی جامع برای پروژه‌های رزومه‌ای حیاتی است.
- Pipeline CI/CD کیفیت کد را در هر push تضمین می‌کند.