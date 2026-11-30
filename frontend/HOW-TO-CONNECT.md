# Connecting the frontend to the real backend

Everything about fake vs. real data is controlled from **one file: `js/config.js`**.
No page ever needs editing to switch.

```
Pages ──► js/api/*.js (one function per endpoint + a "mapper")
                 │
                 ▼
          js/api/client.js  ── checks config.js for each request
                 ├── fake ──► js/mock/data.js   (all fake data, one file)
                 └── real ──► the ASP.NET backend
```

---

## The 3 settings in `js/config.js`

```js
export const API_BASE_URL = "https://localhost:7001/api";  // your teammate's API address
export const USE_MOCK = true;                               // master switch
export const REAL_ENDPOINTS = [                             // which APIs are already real
  // "/auth",
  // "/departments",
  // "/offices",
];
```

| What you want | `USE_MOCK` | `REAL_ENDPOINTS` |
|---|---|---|
| Everything fake (no backend needed) | `true` | `[]` |
| Some APIs real, the rest fake | `true` | list the real ones |
| Everything real (final) | `false` | (ignored) |

Each entry is a **prefix**: `"/departments"` covers `/departments`, `/departments/5`, ….
`"/appointments"` covers `/appointments/my`, `/appointments/staff`, `/appointments/5/cancel`.

---

## Turning ONE api on (do this every time your teammate finishes one)

**1. Start his backend** (Visual Studio → run the Api project). Note the `https://localhost:XXXX`
address in the browser and put it in `API_BASE_URL`, ending with `/api`.

**2. Look at what his API really returns.** Open `https://localhost:XXXX/swagger`, expand the GET
endpoint, click **Try it out → Execute**, and look at the JSON.

**3. Fix the mapper if the names differ.** Open the matching file in `js/api/`, e.g. `departments.js`:

```js
export const toDepartment = (d) => ({
  id: d.id,
  name: d.deptName ?? d.name,   // ← left side = what the pages use (never change)
  code: d.code,                 //   right side = his JSON name (change to match Swagger)
  ...
});

const fromDepartment = (v) => ({ // what we SEND on create/edit: must match his DTO
  deptName: v.name,
  ...
});
```

Also check the URL in that file matches his route (`/departments` vs `/department` etc.).

**4. Switch it on** in `js/config.js`:

```js
export const REAL_ENDPOINTS = ["/departments"];
```

**5. Test.** Open the page (e.g. Admin → Departments), press **F12 → Network** tab, and check:
- the request goes to `https://localhost:XXXX/api/departments` and gets **200**
- the table shows the rows from your database
- add / edit / delete work and the database changes

**6. Turn it off again** (if something's wrong and you want to keep working): delete or comment out
the line in `REAL_ENDPOINTS`. The page goes back to fake data instantly.

---

## Common errors

| You see | Cause | Fix |
|---|---|---|
| "Can't reach the server…" | Backend not running, wrong port, or CORS | Run the API; check `API_BASE_URL`; add CORS (below) |
| Red **CORS** error in the Console | Backend doesn't allow Live Server's address | Add the CORS code below to his `Program.cs` |
| "The backend rejected … (401)" | You're using the fake login but his controller has `[Authorize]` | While testing, remove `[Authorize]`, or make `/auth` real |
| "Not found: GET /…" (404) | URL in `js/api/*.js` doesn't match his route | Compare with Swagger and fix the URL |
| Table shows empty cells or `undefined` | His JSON property names differ | Fix the mapper (`toX`) in that `js/api` file |
| Save fails with a validation message (400) | What we send doesn't match his DTO | Fix the `fromX` mapper in that `js/api` file |
| Enum shows `0` instead of `"Pending"` | Backend sends enums as numbers | Add `JsonStringEnumConverter` (below) |

### Backend settings your teammate needs (in `Program.cs`)

```csharp
// Allow the frontend (VS Code Live Server) to call the API
builder.Services.AddCors(o => o.AddPolicy("Frontend", p =>
    p.WithOrigins("http://127.0.0.1:5500", "http://localhost:5500")
     .AllowAnyHeader().AllowAnyMethod()));

// Enums as text ("Pending") instead of numbers
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// ... after var app = builder.Build();
app.UseCors("Frontend");
```

---

## Login

- While `/auth` is **not** in `REAL_ENDPOINTS`, login is fake: the demo buttons on the login page work,
  and any email + 6-character password logs in (role picked from the email: contains `admin` → Admin,
  `staff` → Staff, anything else → Student).
- When his `POST /auth/login` is ready, add `"/auth"` to `REAL_ENDPOINTS`. The demo buttons disappear
  automatically and only real accounts from the database can log in.
- The backend must return `{ token, role, name }`, with `role` exactly `"Student"`, `"Staff"` or `"Administrator"`.

---

## Fake data tips

- **All fake data is in `js/mock/data.js`.** Each key is an endpoint URL. Edit it freely.
- Dates there are written as `day(2, "10:00")` = "in 2 days at 10:00", so they never go out of date.
- Adding / editing / deleting on the fake data is remembered until you close the browser tab.
  To start fresh: press **F12 → Console** and type `resetMockData()`, then refresh.

## Finishing (everything is connected)

1. In `js/config.js` set `USE_MOCK = false`.
2. Delete `js/mock/data.js`.
3. In `js/api/client.js` delete the line `import { MOCK } from "../mock/data.js";`
   and the "Fake backend" section at the bottom of the file.
4. In `index.html` delete the "or try a demo account" block.
