# Permission-System – How To Use

## Überblick

Das System kennt **zwei unabhängige Konzepte**:

| Konzept | Zweck | Tabelle |
|---|---|---|
| `UserPermission` | Direkte Permissions pro User | `UserPermissions` |
| `UserRoleAssignment` + `Role` + `RolePermission` | Rollen-System (noch in DB, aber **nicht mehr im JWT**) | `UserRoleAssignments`, `Roles`, `RolePermissions` |

> **Wichtig:** Der JWT-Token und die Autorisierung laufen **ausschließlich** über `UserPermissions`.  
> Rollen existieren noch in der DB (z.B. für Admin-CRUD), spielen aber **keine Rolle mehr bei der Autorisierung**.

---

## Wie funktioniert es – Schritt für Schritt

### 1. Admin vergibt Permissions an einen User

**Endpoint:**
```
PUT /api/v2/admin/users/{userId}/permissions
```

**Request Body:**
```json
{
  "permissions": ["ViewUsers", "ViewFinance", "CancelOrder"]
}
```

**Was passiert intern:**

```
AdminController
  → MediatR: SetUserPermissionsByAdminCommand
    → SetUserPermissionsByAdminCommandHandler
      → User existiert? (IUserRepositoryQuery.GetByIdAsync)
      → Jeder Permission-String wird gegen das Permission-Enum validiert (Enum.TryParse)
      → IUserPermissionRepositoryCommand.ReplaceUserPermissionsAsync(userId, permissions)
          → Alle alten UserPermissions für diesen User werden gelöscht
          → Neue UserPermission-Zeilen werden eingefügt
      → IUnitOfWork.SaveChangesAsync()
```

**Datenbankresultat (Tabelle `UserPermissions`):**

| UserId | Permission |
|---|---|
| `f85a...` | `ViewUsers` |
| `f85a...` | `ViewFinance` |
| `f85a...` | `CancelOrder` |

---

### 2. User loggt sich ein → JWT wird gebaut

```
LoginCommandHandler
  → JwtService.GenerateAccessToken(user)
    → SELECT Permission FROM UserPermissions WHERE UserId = user.Id
    → Jede Permission wird als Claim hinzugefügt:
        claim("permission", "ViewUsers")
        claim("permission", "ViewFinance")
        claim("permission", "CancelOrder")
```

**Beispiel JWT Payload (dekodiert):**
```json
{
  "sub": "f85adce0-5c63-4bf6-8051-e7993e2d5fa4",
  "email": "max@example.com",
  "given_name": "Max",
  "family_name": "Muster",
  "permission": ["ViewUsers", "ViewFinance", "CancelOrder"],
  "exp": 1720000000
}
```

---

### 3. User macht einen API-Request → Autorisierung

```
Request → [HasPermission(Permission.ViewUsers)]
  → PermissionPolicyProvider.GetPolicyAsync("Permission:ViewUsers")
    → Policy: RequireAuthenticatedUser + RequireClaim("permission", "ViewUsers")
    → JWT-Claim "permission" = "ViewUsers"? → ✅ Zugang erlaubt
```

---

## Datenbankstruktur

### `UserPermissions` (neu – der einzige aktive Auth-Pfad)

```
UserPermissions
├── UserId  (FK → Users.Id, CASCADE DELETE)
└── Permission  (string, z.B. "ViewUsers")

PrimaryKey: (UserId, Permission)
```

### `UserRoleAssignments` (existiert noch, wird aber nicht für Auth genutzt)

```
UserRoleAssignments
├── UserId  (FK → Users.Id)
└── RoleId  (FK → Roles.Id)
```

### `Roles` + `RolePermissions` (existieren noch, für Admin-CRUD)

```
Roles
├── Id
├── Name
├── Description
└── IsSystem

RolePermissions
├── RoleId  (FK → Roles.Id)
└── Permission  (string)
```

---

## Alle verfügbaren Permissions

```csharp
// Orders
ViewOrders, CreateOrder, UpdateOrder, CancelOrder, RefundOrder, ManageOrderStatus

// Products
ViewProducts, CreateProduct, UpdateProduct, DeleteProduct, ManageInventory

// Customers
ViewCustomers, ManageCustomers

// Finance
ViewFinance, ManagePayouts, ViewInvoices

// Shipping
ViewShipments, ManageShipments

// Discounts
ViewDiscounts, CreateDiscount, UpdateDiscount, DeleteDiscount

// Settings
ManageSettings, ManagePaymentMethods, ManageShippingMethods

// User & Roles
ViewUsers, ManageUsers, ManageRoles, AssignRoles

// Analytics
ViewAnalytics
```

Alle Permissions abfragen (GET-Endpoint):
```
GET /api/v2/roles/permissions
```

---

## Permissions eines Users lesen

**Endpoint:**
```
GET /api/v2/admin/users/{userId}/permissions
```

**Response:**
```json
["ViewUsers", "ViewFinance", "CancelOrder"]
```

**Was passiert intern:**
```
AdminController
  → MediatR: GetUserPermissionsQuery(userId)
    → GetUserPermissionsQueryHandler
      → User existiert? (IUserRepositoryQuery.GetByIdAsync)
      → IUserPermissionRepositoryQuery.GetPermissionsByUserIdAsync(userId)
          → SELECT Permission FROM UserPermissions WHERE UserId = userId
      → return List<string>
```

---

## Endpoint mit Permission absichern

```csharp
// Im Controller:
[HasPermission(Permission.ViewFinance)]
[HttpGet("finance/report")]
public async Task<IActionResult> GetReport()
{
    // Nur erreichbar wenn JWT-Claim "permission" = "ViewFinance" enthält
}
```

---

## Frage: Hat ein User eine Rolle?

**Technisch ja** – `User.UserRoles` (Navigation zu `UserRoleAssignment`) und das alte Enum `User.Role` (Legacy) existieren noch.

**Für die Autorisierung: Nein.**

Der JWT enthält **keine Rollen-Claims** mehr. Die Autorisierung prüft **nur** den `"permission"`-Claim.

```
❌ Früher:  User → Rolle → RolePermissions → JWT-Claim
✅ Jetzt:   User → UserPermissions → JWT-Claim
```

---

## Frage: Gibt es eine Beziehung zwischen Role und Permission?

**Ja, in der DB** – `RolePermission` verbindet `Role` und `Permission`.  
Diese Beziehung wird **nur noch für die Rollen-Verwaltung** (Admin CRUD unter `/api/v2/roles`) verwendet.

```
Admin erstellt Rolle "Lagerist" mit Permissions: [ViewProducts, ManageInventory]
  → Role-Zeile wird in DB gespeichert
  → RolePermission-Zeilen werden gespeichert

Aber: Diese Rolle hat KEINEN Einfluss auf die Autorisierung eines Users,
      solange der Admin dem User nicht explizit die Permissions setzt.
```

---

## Typischer Workflow für einen neuen Mitarbeiter

```
1. Admin erstellt User via POST /api/v2/admin/users
2. Admin setzt Permissions via PUT /api/v2/admin/users/{id}/permissions
   Body: { "permissions": ["ViewOrders", "ViewProducts", "ManageInventory"] }
3. User loggt sich ein → JWT enthält diese 3 Permissions als Claims
4. User kann nur Endpoints aufrufen, die mit diesen Permissions geschützt sind
```

---

## Migration (einmalig nach dem Update)

```powershell
dotnet ef migrations add AddUserPermissions --project Infrastructure --startup-project Api
dotnet ef database update --project Infrastructure --startup-project Api
```
