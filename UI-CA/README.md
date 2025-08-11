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