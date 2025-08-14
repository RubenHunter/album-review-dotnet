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
