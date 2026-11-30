# Connecting the frontend to the backend

All data comes from the ASP.NET backend. There is no fake data.

```
Pages ──► js/api/*.js (one function per endpoint + a "mapper")
                 │
                 ▼
          js/api/client.js ──► the ASP.NET backend (address in js/config.js)
```

Only the **department** and **office** endpoints are finished so far. Other pages show an error until their endpoints exist.

---

## First-time setup

1. Install the .NET 8 SDK and SQL Server (the connection string uses the default instance, `Server=.`).
2. Create the database (run from the project's root folder):

   ```
   dotnet tool install -g dotnet-ef
   dotnet ef database update --project UniversityAppointmentSystem.infrastructure --startup-project UniversityAppointmentSystem.Api
   ```

3. Trust the local HTTPS certificate (answer **Yes** in the popup):

   ```
   dotnet dev-certs https --trust
   ```

## Every time

1. Start the API with the **https** profile:

   ```
   dotnet run --project UniversityAppointmentSystem.Api --launch-profile https
   ```

   Swagger: <https://localhost:7189/swagger>
2. Open the `frontend` folder in VS Code and start **Live Server** on `index.html` (port 5500).
3. Sign in with the **Admin** demo button and open **Departments**.

---

## Connecting the next API

1. Open Swagger, expand the endpoint, click **Try it out → Execute**, and look at the URL and the JSON.
2. Open the matching file in `js/api/` and make the URL and the mappers match
   (`departments.js` is a finished example).
3. Test the page with **F12 → Network** open.

### Login

- While `AUTH_READY` is `false` in `js/config.js`, sign-in is temporary: the demo buttons work, and any
  email + 6-character password signs in (an email containing `admin` → Admin, `staff` → Staff,
  anything else → Student).
- When `POST /auth/login` is ready, set `AUTH_READY = true`.
- The backend must return `{ token, role, name }`, with `role` exactly `"Student"`, `"Staff"` or `"Administrator"`.

---

## Common errors

| You see | Cause | Fix |
|---|---|---|
| "Can't reach the server…" | API not running, certificate not trusted, or CORS | Run the API; run step 3 of the setup; check `API_BASE_URL` |
| Red **CORS** error in the Console | Live Server uses another port | Use port 5500, or add the address in `Program.cs` |
| "Not available yet: …" | The backend has no such endpoint, or the URL differs | Compare with Swagger |
| "The backend rejected … (401)" | The controller has `[Authorize]` but there is no real login yet | Remove `[Authorize]` while testing |
| Table shows empty cells or `undefined` | JSON property names differ | Fix the mapper (`toX`) in that `js/api` file |
| Save fails with a validation message (400) | What we send doesn't match the DTO | Fix the `fromX` mapper |
| Enum shows `0` instead of `"Pending"` | Backend sends enums as numbers | Add `JsonStringEnumConverter` in `Program.cs` |
