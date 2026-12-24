# Library
A library Web API

## Diagram
```mermaid
---
config:
    er:
        rankSpacing: 150
        nodeSpacing: 100
---
erDiagram
    Book ||--|{ BookAuthor : ""
    Author ||--|{ BookAuthor : ""
    Book ||--o{ Review : ""
    Book ||--o| Loan : ""
    LibraryCard |o--o{ Loan : ""

    Book {
        int Id PK
        string Title
        string ISBN
        short PublicationYear
    }
    Author {
        int Id PK
        string FirstName
        string LastName
        string PenName "nullable"
    }
    BookAuthor {
        int BookId PK, FK
        int AuthorId PK, FK
        Book Book
        Author Author
    }
    Review {
        int Id PK
        int BookId FK
        int Score
        Book Book
    }
    Loan {
        int Id PK
        int BookId FK
        int CardId FK "nullable"
        bool CheckedOut
        DateOnly CheckoutDate "nullable"
        DateOnly DueDate "nullable"
        LibraryCard Card "nullable"
        Book Book
    }
    LibraryCard {
        int Id PK
        string FirstName
        string LastName
    }
```
