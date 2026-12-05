# Connecting the frontend to the backend

All data comes from the ASP.NET backend. There is no fake data.

```
Pages ──► js/api/*.js (one function per endpoint + a "mapper")
                 │
                 ▼
          js/api/client.js ──► the ASP.NET backend (address in js/config.js)
```

**Login**, **departments**, **offices** and **courses** are connected so far. Other pages show an error until they are.

---

## First-time setup

1. Install the .NET 8 SDK and SQL Server (the connection string uses the default instance, `Server=.`).
2. The database is created automatically the first time the API starts, together with the starting data in
   `UniversityAppointmentSystem.Api/SeedData/`. If you have a `UniversityDb` from before the login was added,
   rename or delete it first: the new tables can't be applied on top of it.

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
3. Sign in as the admin (`admin@university.edu`, password `P@ssw0rd!`) and open **Departments**.

---

## Connecting the next API

1. Open Swagger, expand the endpoint, click **Try it out → Execute**, and look at the URL and the JSON.
2. Open the matching file in `js/api/` and make the URL and the mappers match
   (`departments.js` is a finished example).
3. Test the page with **F12 → Network** open.

### Login

- The website signs in with `POST /Authentication/login` (`js/api/auth.js`). The token lasts 30 minutes,
  then you are sent back to the sign-in page.
- Accounts come from `administrators.json`, `staff.json` and `students.json` in
  `UniversityAppointmentSystem.Api/SeedData/`. Each file is only loaded while its table is empty.
  Every item needs an `Id` and an `Email`. All seeded accounts get the password `P@ssw0rd!`.
- Example accounts: `admin@university.edu`, `mohamed.ali@university.edu` (staff),
  `mariam.mostafa@student.university.edu` (student).
- An `Id` must be unique across all three files, and a staff member's `OfficeId` must be an existing office.

---

## Common errors

| You see | Cause | Fix |
|---|---|---|
| "Can't reach the server…" | API not running, certificate not trusted, or CORS | Run the API; run step 3 of the setup; check `API_BASE_URL` |
| Red **CORS** error in the Console | Live Server uses another port | Use port 5500, or add the address in `Program.cs` |
| "Not available yet: …" | The backend has no such endpoint, or the URL differs | Compare with Swagger |
| "Your session has ended" | The 30-minute token expired | Sign in again |
| "You don't have permission to do that." | Only admins can add, edit and delete | Sign in as an admin |
| Table shows empty cells or `undefined` | JSON property names differ | Fix the mapper (`toX`) in that `js/api` file |
| Save fails with a validation message (400) | What we send doesn't match the DTO | Fix the `fromX` mapper |
| Enum shows `0` instead of `"Pending"` | Backend sends enums as numbers | Add `JsonStringEnumConverter` in `Program.cs` |
