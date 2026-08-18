# MiniProjectMVC — MultiShop + Corona Admin

ASP.NET Core 8 MVC layihəsi. Front-end **MultiShop**, admin panel **Corona** template-i ilə qurulub.

---

## 1. Layihəni işə salmaq

### 1.1 Faylları yerləşdir
Bu qovluqdakı bütün faylları öz boş `MiniProjectMVC` layihənin kök qovluğuna kopyala (`Program.cs`, `appsettings.json` üzərinə yaz).

**Vacib:** layihənin namespace-i `MiniProjectMVC` olmalıdır. Əgər layihənin adı fərqlidirsə, bütün `.cs` fayllarda `MiniProjectMVC` sözünü öz adınla əvəzlə (Visual Studio-da `Ctrl+Shift+H` → Replace in Files).

### 1.2 Connection String
`appsettings.json`-da `Server=` hissəsini öz SQL Server adınla dəyiş:

```json
"Default": "Server=SƏNİN-SERVERİN\\SQLEXPRESS;Database=MiniProjectMVCDB;Trusted_Connection=true;integrated security=true;trustservercertificate=true;"
```

### 1.3 NuGet paketləri
`.csproj`-da artıq var, sadəcə restore et:
- Microsoft.EntityFrameworkCore (8.0.29)
- Microsoft.EntityFrameworkCore.SqlServer
- Microsoft.EntityFrameworkCore.Tools
- Microsoft.AspNetCore.Identity.EntityFrameworkCore

### 1.4 Migration
Package Manager Console-da:

```
Add-Migration Initial
Update-Database
```

### 1.5 İşə sal
`F5`. Proyekt açılanda **rollar (Admin, Moderator, Member)** və **default admin** avtomatik yaradılır:

| Username | Password  |
|----------|-----------|
| admin    | Admin123  |

Admin panel: `/Admin/Home/Index` (header-dəki **Admin Panel** linki ilə də açılır).

---

## 2. İlk addımlar (data əlavə etmək)

1. `admin` ilə login ol
2. Admin panel → **Categories** → Create (bir neçə kateqoriya yarat)
3. Admin panel → **Products** → Create (şəkil yüklə)
4. Ana səhifəyə qayıt — məhsullar və kateqoriyalar dinamik görünəcək

Şəkillər `wwwroot/uploads/products/` qovluğuna yüklənir.

---

## 3. Struktur

```
MiniProjectMVC/
├── Program.cs                  → DbContext, Identity, ILayoutService, route, rol seed
├── appsettings.json            → ConnectionString
├── DAL/
│   └── AppDBContext.cs         → IdentityDbContext<AppUser>
├── Models/
│   ├── Base/BaseEntity.cs      → Id, CreatedAt, IsDeleted
│   ├── AppUser.cs              → IdentityUser + Name, Surname
│   ├── Category.cs
│   └── Product.cs              → 1 şəkil (Image string)
├── Utilities/
│   ├── Enums/                  → FileSize, FileType, UserRole
│   └── Extensions/
│       └── FileValidator.cs    → ValidateSize, ValidateType, CreateFileAsync, DeleteFile
├── Services/
│   ├── ILayoutService.cs       → header-dəki dinamik datalar
│   └── LayoutService.cs
├── ViewModels/
│   ├── Accounts/               → LoginVM, RegisterVM
│   ├── Products/               → ProductItemVM, CreateProductVM, UpdateProductVM, AdminProductItemVM
│   ├── Categories/             → CreateCategoryVM, UpdateCategoryVM, CategoryItemVM
│   ├── Users/                  → UserItemVM
│   ├── HomeVM.cs, DetailVM.cs, ShopVM.cs
├── Controllers/
│   ├── HomeController.cs       → Featured + Recent products, Categories
│   ├── ProductController.cs    → Shop (filter/search/pagination) + Details + Related
│   └── AccountController.cs    → Register, Login (returnUrl), LogOut, AccessDenied, CreateRoles
├── Areas/Admin/
│   ├── Controllers/            → Home, Product (CRUD), Category (CRUD), User (rollar)
│   └── Views/
│       ├── Shared/_AdminLayout.cshtml   → Corona
│       ├── Home/Index.cshtml            → dashboard
│       ├── Product/                     → Index, Create, Update, Details
│       ├── Category/                    → Index, Create, Update
│       └── User/Index.cshtml            → rol assign/remove
├── Views/
│   ├── Shared/
│   │   ├── _Layout.cshtml               → MultiShop header + footer (dinamik)
│   │   ├── _ProductCardPartial.cshtml   → təkrar istifadə olunan məhsul kartı
│   │   └── _ValidationScriptsPartial.cshtml
│   ├── Home/Index.cshtml
│   ├── Product/Index.cshtml (shop), Details.cshtml (shop detail)
│   └── Account/Login.cshtml, Register.cshtml, AccessDenied.cshtml
└── wwwroot/
    ├── css, js, lib, img       → MultiShop assets
    ├── admin/assets/           → Corona assets
    └── uploads/products/       → yüklənən məhsul şəkilləri
```

---

## 4. Tapşırıq üzrə nə edilib

| № | Tapşırıq | Vəziyyət |
|---|----------|----------|
| 1 | Home front-to-back (Product dinamik) | Featured + Recent + Categories DB-dən `foreach` ilə |
| 2 | Details front-to-back (Product + RelatedProduct dinamik) | `DetailVM` → Product + eyni kateqoriyadan RelatedProducts |
| 3 | Admin panel (Corona) | `/Admin` area, `_AdminLayout` |
| 4 | Product CRUD + FileUpload (1 şəkil) | Index, Create, Update, Delete, Details + `FileValidator` |
| 5 | Identity (Login, Register, LogOut) | `returnUrl`, lockout, ValidateAntiForgeryToken |
| + | Role Management | Rol seed + `/Admin/User/Index` (assign/remove) |
| + | ILayoutService | Header-də kateqoriyalar və məhsul sayı |
| + | Shop səhifəsi | Kateqoriya filtri, axtarış, pagination |
| + | Category CRUD | Admin paneldə |

**Static qalanlar (tapşırıqda göstərildiyi kimi):** Size, Color filtrləri, carousel şəkilləri, offer bannerləri, vendor carousel, review bölməsi.

---

## 5. Validation

Bütün formalarda ViewModel + DataAnnotation:
- **Register:** Required, MinLength(4) username, EmailAddress, MinLength(8) parol, Compare(ConfirmPassword)
- **Login:** Required, MaxLength(256), MinLength(8)
- **Product Create/Update:** Required, MaxLength(100), Range (Price > 0), unikal SKU, mövcud Category yoxlaması
- **File:** `ValidateType("image/")` + `ValidateSize(FileSize.MB, 2)`

Client-side validation üçün hər formada `_ValidationScriptsPartial` çağırılır.

---

## 6. Rol icazələri

| Səhifə | İcazə |
|--------|-------|
| Admin Dashboard, Product Index/Create/Update/Details, Category Index/Create/Update | Admin, Moderator |
| Product Delete, Category Delete | Admin |
| Users & Roles | Admin |

İcazəsi olmayan istifadəçi `/Account/AccessDenied`-ə yönlənir, login olmayan isə `returnUrl` ilə `/Account/Login`-ə.

---

## 7. Tez-tez rast gəlinən problemlər

**"Cannot open database"** → SQL Server adını `appsettings.json`-da yoxla.

**Şəkillər görünmür** → `wwwroot/uploads/products` qovluğunun mövcudluğunu yoxla.

**Namespace xətası** → Layihə adın `MiniProjectMVC` deyilsə, Replace in Files et.

**Admin panelə girə bilmirəm** → `admin` / `Admin123` ilə login ol, ya da `/Account/CreateRoles`-ə keç.
