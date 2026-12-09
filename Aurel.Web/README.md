# AUREL — Premium Electronics & Gadgets (ASP.NET Core Razor Pages)

Implementation of the AUREL UI/UX specification (dark luxury / champagne gold) on **.NET 8 + Razor Pages**.
The project has **no NuGet dependencies** — it uses only the ASP.NET Core shared framework.

## Run

```bash
cd Aurel.Web
dotnet run
```

Open https://localhost:7141 (or http://localhost:5141). Requires the .NET 8 SDK (a newer SDK also works).

Staff sign-in: `/Account/Login` — credentials are in `appsettings.json` (`Admin:Email` / `Admin:Password`).
**Change them before deploying**, e.g. `dotnet user-secrets set "Admin:Password" "<strong password>"`
(or environment variables `Admin__Email` / `Admin__Password`).

## What's included (mapped to the 9 screens)

| Spec screen | Page |
|---|---|
| 01 / 07 Homepage (desktop / mobile) | `Pages/Index.cshtml` |
| 02 / 08 Shop with filters, sort, empty state | `Pages/Shop/Index` (mobile filters open as a bottom sheet) |
| 03 / 09 Product detail, finish/quantity, viewer | `Pages/Shop/Product` (sticky buy bar on mobile) |
| 04 Cart | `Pages/Cart/Index` |
| 05 Checkout (+ confirmation) | `Pages/Checkout/Index`, `Confirmation` |
| 06 Admin dashboard | `Pages/Admin/Dashboard`, plus `Orders` and `Products` (inventory) |

Business rules live in `Services/` (not in page models): `CatalogService`, `CartService`, `PricingService`, `OrderService`, `IPaymentGateway`.

Built in per the spec: server-side totals/stock revalidation, atomic stock reservation, order snapshots (name/SKU/price),
antiforgery on every POST, cookie auth + role policy on `/Admin`, login rate limiting, security headers/CSP,
semantic HTML, skip link, visible focus states, `prefers-reduced-motion`, responsive breakpoints (<=767 / 768-1023 / >=1024).

## Placeholders to replace (as noted in the spec)

* **Data is in memory** — products, stock and orders reset on restart. Next step: EF Core + SQL Server with
  Product, ProductVariant, Order, OrderItem, Payment, etc. Implement the same method surface as `CatalogService`/`OrderService`
  and register them in `Program.cs`; pages don't need to change. Add indexes for slug/SKU/order lookup and a concurrency token on stock.
* **Admin login** is a single configured account. Move to ASP.NET Core Identity (customers + roles) when you add accounts/order history.
* **Payments** use `DemoPaymentGateway` (orders are created as "awaiting payment"). Implement `IPaymentGateway` for your provider,
  use its hosted flow, and treat signature-verified webhooks as the source of truth. Never store card data.
* **3D viewer** is a drag/zoom/keyboard-driven illustration (`wwwroot/js/site.js`). Replace the contents of `[data-viewer-stage]`
  with a Three.js canvas loading the GLB in `data-model`, keeping the illustration as the fallback.
  GSAP can be added for hero/section motion; current reveals are CSS-only and respect reduced motion.
* Product art, brand name, prices, delivery/returns copy and the GST/shipping rules are illustrative until the client approves them.
* Order emails, tax/GST, coupons (hook exists in `PricingService`) and reviews are not implemented yet.

## Product photos & motion

* **Photos:** drop images into `wwwroot/images/products/` named `{slug}-1.jpg`, `{slug}-2.jpg`, ... (see the README.txt there).
  Cards, cart, home page and the product gallery pick them up automatically — the second image crossfades on hover.
  Products without photos keep the built-in vector illustration.
* **Motion:** kinetic hero headline, pointer parallax, marquee strip, hover-preview collection index, staggered reveals,
  scroll progress bar, auto-hiding header, animated accordions. All of it is disabled under `prefers-reduced-motion`.
