---
name: rest-endpoint
description: Use whenever the user asks to create, add, or change an API endpoint / controller action in this project. Builds the endpoint end-to-end (Controller → Service → Repository → DTO → AutoMapper → DI) following REST API conventions and the project's Clean Code rules.
---

# Creating a REST endpoint

Follow every step below. Also apply the **Clean Code** section of `CLAUDE.md`.

## 1. Design the resource first

Before writing code, decide and state briefly:
- **Resource** (plural noun, not a verb): `products`, `orders`, `users/{id}/orders`.
- **HTTP method** and **status codes** (table below).
- **Request DTO** and **Response DTO**.

## 2. REST rules

### URLs
- Nouns, never verbs: `POST api/orders` — not `api/orders/create`, `api/getOrders`.
- Keep `[Route("api/[controller]")]` on the controller; an action route adds only identifiers or a sub-resource: `[HttpGet("{id:int}")]`, `[HttpGet("{id:int}/items")]`.
- Hierarchy for owned resources: `GET api/users/{userId}/orders`.
- Filtering, sorting and paging go in the **query string** (`?minPrice=10&position=1&skip=8`), never in the path or body of a GET.
- Use route constraints for ids (`{id:int}`).
- Action-style routes (`login`, `register`, `passwordStrength`) already exist; don't add new ones unless the operation is genuinely not CRUD on a resource — and say so to the user when you do.

### Methods and status codes

| Operation | Method | Success | Common failures |
|---|---|---|---|
| List / search | `GET api/x` | `200 OK` with list (empty list is still `200`) | `400` invalid query |
| Get one | `GET api/x/{id}` | `200 OK` | `404 Not Found` |
| Create | `POST api/x` | `201 Created` via `CreatedAtAction(nameof(Get), new { id }, dto)` | `400`, `409 Conflict` (duplicate) |
| Full update | `PUT api/x/{id}` | `204 No Content` (or `200` with the updated DTO) | `400`, `404` |
| Partial update | `PATCH api/x/{id}` | `204` / `200` | `400`, `404` |
| Delete | `DELETE api/x/{id}` | `204 No Content` | `404` |

- GET, PUT and DELETE must be idempotent; GET never changes state.
- Never return `200` for an error, and never return `404` for an empty list.
- Error bodies: use `ValidationProblem(ModelState)` / `Problem(...)` / `NotFound()` / `Conflict(...)` (ProblemDetails), not bare strings.

### Payloads
- Accept and return **DTOs only** — never Entities. Never expose passwords or internal fields.
- `[FromBody]` for create/update bodies, `[FromQuery]` for filters, ids from the route.
- `[ApiController]` already returns `400` for invalid models — put validation attributes on the DTO and don't duplicate `ModelState.IsValid` checks.
- The `{id}` in the route is the source of truth for updates; don't trust an id in the body.

### Signatures
- `public async Task<ActionResult<TDto>> Get(int id)` / `Task<ActionResult<IEnumerable<TDto>>>` for lists / `Task<IActionResult>` for 204 responses.
- Add `[ProducesResponseType]` attributes for each status code the action can return, so Swagger documents them.

## 3. Implement through all layers (in this order)

1. **DTOs** — add `record`s inside `Service/DTOs/StoreDTOs.cs`; field names match entity property names so AutoMapper maps by constructor parameter.
2. **Mapping** — add `CreateMap<...>` in `Service/Mapping/MappingProfile.cs` (use `ForCtorParam`/`ForMember` when names differ).
3. **Repository** — method in `I<X>Repository` + `<X>Repository` (EF Core, async, returns `Entity?` when it may be missing; use `Include` for needed navigations).
4. **Service** — method in `I<X>Service` + `<X>Service`: business rules, mapping entity ↔ DTO, returns `TDto?` / `bool` meaning "found/succeeded" — never sentinel values like `-1`.
5. **Controller** — thin: call the service, translate the result into the right status code. No business logic, no `DbContext`.
6. **DI** — if a new service/repository pair was created, register it in `MyFirstApi/Program.cs`.
7. **Clients** — if an existing route or DTO changed, update the callers in `MyFirstApi/wwwroot/**/script.js` and `MyFirstApi/MyApiProject.http`.

## 4. Verify

- `dotnet build MyFirstApi/MyApiProject.slnx` must succeed with no new warnings.
- Add a sample request for the new endpoint to `MyFirstApi/MyApiProject.http`.
- Report to the user: the method + URL, the request/response DTOs, and the status codes it returns.

## Example

```csharp
[HttpGet("{id:int}")]
[ProducesResponseType(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<ActionResult<OrderDTO>> Get(int id)
{
    OrderDTO? order = await _orderService.GetOrder(id);
    return order is null ? NotFound() : Ok(order);
}

[HttpPost]
[ProducesResponseType(StatusCodes.Status201Created)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
public async Task<ActionResult<OrderDTO>> Post([FromBody] CreateOrderDTO newOrder)
{
    OrderDTO createdOrder = await _orderService.CreateOrder(newOrder);
    return CreatedAtAction(nameof(Get), new { id = createdOrder.id }, createdOrder);
}
```
