## Hur programmet körs och vad den gör 
På detta program kan man boka, avboka, se tillgängliga rum, pris m.m för hotel Grandioso.
Programmet körs med "run" och där efetr väljer man alternativen som kommer upp.


## GDPR
Jag har valt att bara ha gästens namn i min guest.cs, och inte tagit med religion osv. 
Pga det behövs inte för en kund att boks ett rum. 


## Databasarbete
Jag använder klassen HotelRepository för att hantera databasen, till exempel att spara och hämta rum och bokningar.
Databasarbetet ligger i en egen klass för att hålla Program.cs enklare och koden mer organiserad.

## Uml-diagram
// Bilden av diagramet som är skapad med "mermaid" syns där uppe åt höger på "Editor and Preview"

```mermaid
classDiagram
    class RoomType {
        +int Id
        +string Name
        +string Description
    }

    class Room {
        +int Id
        +int RoomNumber
        +int Floor
        +int SizeM2
        +decimal PricePerNight
        +int RoomTypeId
    }

    class Guest {
        +int Id
        +string Name
    }

    class Booking {
        +int Id
        +int GuestId
        +int RoomId
        +DateTime CheckIn
        +DateTime CheckOut
    }

    RoomType "1" --> "0..*" Room : har
    Guest "1" --> "0..*" Booking : gör
    Room "1" --> "0..*" Booking : bokas
```
