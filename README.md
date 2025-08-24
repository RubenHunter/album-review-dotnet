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


## Sprint 7

### Gebruikers

- **admin**
    - Email: `x@kdg.be`
    - Wachtwoord: `Xadmin1!`
    - Rol: `Admin`

- **user1**
    - Email: `user1@kdg.be`
    - Wachtwoord: `Password1!`
    - Rol: `User`

- **user2**
  - Email: `user2@kdg.be`
  - Wachtwoord: `Password1!`
  - Rol: `User`

- **user3**
  - Email: `user3@kdg.be`
  - Wachtwoord: `Password1!`
  - Rol: `User`

- **user4**
  - Email: `user4@kdg.be`
  - Wachtwoord: `Password1!`
  - Rol: `User`

- **user5**
  - Email: `user5@kdg.be`
  - Wachtwoord: `Password1!`
  - Rol: `User`

## API Requests en Responses

### Eerste API Request (zonder authenticatie)
```http request
POST https://localhost:7034/api/Publishers
Content-Type: application/json
Content-Length: 217
User-Agent: IntelliJ HTTP Client/JetBrains Rider 2024.2.4
Accept-Encoding: br, deflate, gzip, x-gzip
Accept: */*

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
```http
POST https://localhost:7034/api/Publishers

HTTP/1.1 401 Unauthorized
Content-Length: 0
Date: Sat, 23 Aug 2025 14:05:55 GMT
Server: Kestrel
Location: https://localhost:7034/Identity/Account/Login?ReturnUrl=%2Fapi%2FPublishers

<Response body is empty>

Response code: 401 (Unauthorized); Time: 431ms (431 ms); Content length: 0 bytes (0 B)
```

### Tweede API Request (met authenticatie)
```http request
POST https://localhost:7034/api/Publishers
Content-Type: application/json
Content-Length: 217
User-Agent: IntelliJ HTTP Client/JetBrains Rider 2024.2.4
Accept-Encoding: br, deflate, gzip, x-gzip
Accept: */*
Cookie: .AspNetCore.Antiforgery.AnCMMAJvsT4=CfDJ8IvR8gt-BahGrKYDZ06jzHb4Z6kSb16x_Xo7gHWf-dvo_5RuLbN7x9B2D0xJj4_zeFHmmq3puCzDApLcng8Q_8q_cN7XuJ-AY6D0TiFiBBeaZd4vI_AMIGOBor0PkcmlpsCajAM94i_xzBeUxC86MKw; .AspNetCore.Antiforgery.KFqy-xbJLYQ=CfDJ8IvR8gt-BahGrKYDZ06jzHavqhrR17unCJ63QNSRlqzLhwy-zYGog-dIkcn70zgrRsKWVT58ZppxUZdV-2JfFbhHzLmpteUuHs7oIcYY_JE6rCdWHs-UQgjtuDz_Pa0_b30oPGxXOF757TLobgf5BQM; .AspNetCore.Antiforgery.VmeU9LXK4jQ=CfDJ8IvR8gt-BahGrKYDZ06jzHbjktHTgvsbeO84JblIuq6cGqT6XhX9FAKOAb3JjTQM6qGIOu1aTPzvg9JEt3TJh0niksbi9MCQhSIvPEJO2WpkUAs5Mm6jvjsdq5geTrCytsB7w32IsnV46jNoEzWPpoY; .AspNetCore.Identity.Application=CfDJ8IvR8gt-BahGrKYDZ06jzHaaYcIeFR23SLhkcBOrYy54kzKo6QRJKDq8W3Pa9vBeMd27fO7Ag08Ifyn-95e-ygA9K_G5KHnxH5m28m-CcV4bhpiYha_YVVQx9N-p8EQbwSWhgVfLwwAvGQEYHkg_QegajPTikOf8Qb6045Pir-a_tNs3NUpaOOaeMPFweFsebgfYPAfACZreicu0cP12Ff1NEs_UeaTJN76fr4pEZIJSYcDVYtK4GmQf7v9-WiutSxocu2iSLhn0La3B0W6lL4qZoDoo7-3h_0bDYpujbFIV-rVWy2eAoZdCAJxMUkNJIqtzURDxEHKxrAyxa-hQKsNlQh1jlDBII7Z4NyqWuyHaj8gZBBmPFn07Ew65IpX33542PP-uM7-banOaxzrvrQrigk6fgjj9_30p-cwUAUr0T_Gbvo4gcVRv97H0MeDx9iJHvDHJ6cXMIlhgloj5A_Htt-bPSWCZsZ_j4JuoypGGEx3Vqxc3PqSXgUB0vwSsTmb86z_Smh1cLRq86nteeuk0JTd2ypODEUKd04ibKi5y0iNmZJ_kBW6T_Mv1FJ4vO541DzpHriJp94TvEaxLrDWu-w7-eKv2Nt3dtua65eURkbmd1su9Hl3JgLrRfLUQqxDLwKs0A7WCmG399ZT7ELIKHIbzLpdK4APwaJu4mlbf5romTE76_CDNCodLoFQcuI-HZFpJUK2xdlU7GwKsfIPN-O6opW6W8esFDFDmLsjWBu0LeigiV1QuSeET8HvwQztc34uiYijfI_yG_IMLa3Lz5d8nNG4hz4QAxLpMlLqwJvpqE8Gh2n_lPVXrTOWbew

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
```http
POST https://localhost:7034/api/Publishers

HTTP/1.1 201 Created
Content-Type: application/json; charset=utf-8
Date: Sat, 23 Aug 2025 14:06:01 GMT
Server: Kestrel
Location: https://localhost:7034/api/Publishers/6
Transfer-Encoding: chunked

{
  "id": 6,
  "name": "New Publisher",
  "marketValue": 10000000,
  "ceoName": "John Doe",
  "yearFounded": 2023,
  "registeredAddress": "123 New Street, New City, NC 12345, USA",
  "numberOfEmployees": 50,
  "country": "USA",
  "reviews": []
}
Response file saved.
> 2025-08-23T160601.201.json
Response code: 201 (Created); Time: 249ms (249 ms); Content length: 208 bytes (208 B)
```

## Sprint 8

```shell
dotnet test
```

### Code Coverage
![Code coverage](Tests/Pictures/Code_Coverage_Summary.png)

### Fully qualified name of the class with complex authorization requirements
- `ReviewManagementSystem.Controllers.ReviewsController`

### Fully qualified name of the class where verification was used in tests:
- `ReviewManagementSystem.Tests.UnitTests.ReviewControllerTests`

### Tests tab for pipeline
[Tests tab for pipeline(all tests passed)](https://gitlab.com/Ruben_Moons/dotnet_fundamentals_p5/-/pipelines/2000654858/test_report?job_name=tests)

### Code Coverage rapport for pipeline
[Code Coverage rapport for pipeline(100% coverage)](https://ruben_moons.gitlab.io/-/dotnet_fundamentals_p5/-/jobs/11118860182/artifacts/coveragereport/index.html)
