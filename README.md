# ReviewManagement System - Project .NET Framework

* Naam: Ruben Moons
* Studentennummer: 0161639-37
* Academiejaar: 24-25
* Klasgroep: INF201B
* Onderwerp: Album Review Critic

## Sprint 1
### UML Diagram

```mermaid
classDiagram
   
    class Album
    class Review
    class Critic

    Album "1" -- "*" Review 
    Review "*" -- "*" Critic 
```

## Sprint 3

### Beide zoekcriteria ingevuld

```sql
SELECT "c"."Id", "c"."Name", "c"."Gender", "c"."Age", "c"."Country", "c"."DateOfBirth"
FROM "Critics" AS "c"
WHERE instr("c"."Name", @__name_0) > 0
  AND "c"."DateOfBirth" = @__dateOfBirth_1
```

### Enkel zoeken op naam

```sql
SELECT "c"."Id", "c"."Name", "c"."Gender", "c"."Age", "c"."Country", "c"."DateOfBirth"
FROM "Critics" AS "c"
WHERE instr("c"."Name", @__name_0) > 0
```

### Enkel zoeken op geboortedatum

```sql
SELECT "c"."Id", "c"."Name", "c"."Gender", "c"."Age", "c"."Country", "c"."DateOfBirth"
FROM "Critics" AS "c"
WHERE "c"."DateOfBirth" = @__dateOfBirth_0
```

### Beide zoekcriteria leeg

```sql
SELECT "c"."Id", "c"."Name", "c"."Gender", "c"."Age", "c"."Country", "c"."DateOfBirth"
FROM "Critics" AS "c"
```

## Sprint 4

```mermaid
classDiagram
  class Album 
  class Critic 
  class Review 
  class ReviewAssignment
  
  Album "1" -- "*" Review
  Critic "1" -- "*" ReviewAssignment
  Review "1" -- "*" ReviewAssignment
```

## Sprint 6

### Nieuwe Publisher

### Request
```http request
POST https://localhost:7034/api/Publishers HTTP/1.1
Content-Type: application/json

{
  "name": "New Publisher",
  "marketValue": 10000000,
  "ceoName": "John Doe",
  "yearFounded": 2023,
  "registeredAddress": "123 New Street, New City, NC 12345, USA",
  "numberOfEmployees": 50,
  "country": "USA"
}
```

### Response
```http request
HTTP/1.1 201 Created
Content-Type: application/json; charset=utf-8
Date: Fri, 15 Aug 2025 14:16:07 GMT
Server: Kestrel
Location: https://localhost:7034/api/Publishers/7
Transfer-Encoding: chunked

{
  "id": 7,
  "name": "New Publisher",
  "marketValue": 10000000,
  "ceoName": "John Doe",
  "yearFounded": 2023,
  "registeredAddress": "123 New Street, New City, NC 12345, USA",
  "numberOfEmployees": 50,
  "country": "USA",
  "reviews": []
}
```