## MyStore UI (Products & Categories Admin)

Modern Next.js (App Router) + Tailwind CSS interface for managing Products and Product Categories.

### Tech Stack
* Next.js 15 (App Router)
* React 19 (functional components & hooks)
* TypeScript (strict)
* Tailwind CSS 4
* Headless UI + Heroicons
* react-hot-toast (notifications)

### Features Implemented
* Global responsive navigation bar (Products, Categories, Login placeholder)
* Products list on home page (read-only shortcut)
* Full CRUD for Product Categories and Products
* Reusable UI primitives: Button, Input, Select, Modal, ConfirmDialog, DataTable, ToastProvider
* Toast notifications (success/error) & loading states
* Delete confirmation dialog
* Category dropdown on Product create/edit (fetched dynamically)
* Environment-configurable API base URL
* Dark mode friendly styles (inherits user system preference)

### Directory Structure
```
app/                # Route segments (/, /categories, /products, /login placeholder TBD)
components/         # Reusable UI components
lib/                # api.ts (CRUD helpers), config.ts (env handling)
.env.local          # Local environment variables (NOT committed normally)
```

### Environment Variables
Create `.env.local` (already added for dev):
```
NEXT_PUBLIC_API_BASE_URL=https://localhost:2001/api/catalog
```
For other environments (staging/prod) provide an equivalent variable via hosting platform configuration.

### API Expectations
Backend endpoints (relative to base):
* /products  (GET, POST)
* /products/{id} (GET, PUT, DELETE)
* /productCategories (GET, POST)
* /productCategories/{id} (GET, PUT, DELETE)

Responses for list endpoints expected shape:
```
{
	"items": [...],
	"totalCount": <number>
}
```

### Running Locally
```bash
npm install
npm run dev   # starts on port 4500 (set via script)
```
Open http://localhost:4500

Ensure backend API is running with CORS allowing http://localhost:4500 (and HTTPS cert trusted if using https).

### Adding Authentication Later
Placeholder /login link exists. For Auth0 or Microsoft Entra ID integrate a provider (e.g. next-auth) and wrap the RootLayout with session/provider. API helper already isolated to facilitate token injection.

### Extending
* Add pagination: expand DataTable to accept paging props, include query params to API calls
* Add optimistic UI: maintain local caches & optimistic updates before network round trip
* Add error boundary: create `app/error.tsx` & `app/loading.tsx` for global states
* Add skeleton components in place of simple loading row

### Code Style Notes
* All components are functional components with explicit prop typing
* No hard-coded absolute API URLs inside components (single source via env/config)
* UI state colocated with pages; cross-page concerns (toasts) abstracted

### Scripts
* `npm run dev` - Development (Turbopack)
* `npm run build` - Production build
* `npm start` - Start built app
* `npm run lint` - ESLint

### Future Ideas
* Introduce React Query / TanStack Query for caching
* Accessibility audit for keyboard focus trapping in modals (headlessui already handles basics)
* Introduce design tokens via Tailwind config extension

---
Generated and maintained as part of TechConcepts eCommerce UI module.
