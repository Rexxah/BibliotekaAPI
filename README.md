# BibliotekaAPI

Ten plik "README" był wygenerowany przez AI, w celach dokumentacji.

## Encje

### Author

```json
{
  "id": 1,
  "first_name": "Adam",
  "last_name": "Mickiewicz"
}
```

### Book

```json
{
  "id": 1,
  "title": "Pan Tadeusz",
  "year": 1834,
  "author": {
    "id": 1,
    "first_name": "Adam",
    "last_name": "Mickiewicz"
  }
}
```

### Copy

```json
{
  "id": 1,
  "bookId": 1,
  "book": {
    "id": 1,
    "title": "Pan Tadeusz",
    "year": 1834,
    "author": {
      "id": 1,
      "first_name": "Adam",
      "last_name": "Mickiewicz"
    }
  }
}
```

## Endpointy

### Authors

#### GET /authors

Zwraca listę wszystkich autorów.

#### GET /authors/{id}

Zwraca autora o podanym id.

#### POST /authors

Tworzy nowego autora.

**Request Body:**

```json
{
  "first_name": "Adam",
  "last_name": "Mickiewicz"
}
```

**Walidacja:**

- `first_name` - wymagane
- `last_name` - wymagane

#### PUT /authors/{id}

Aktualizuje dane autora.

**Request Body:**

```json
{
  "first_name": "Juliusz",
  "last_name": "Słowacki"
}
```

#### DELETE /authors/{id}

Usuwa autora.

### Books

#### GET /books

Zwraca listę wszystkich książek.

**Query Parameters:**

- `authorId` (opcjonalny) - filtruje książki po autorze

#### GET /books/{id}

Zwraca książkę o podanym id wraz z danymi autora.

#### POST /books

Tworzy nową książkę.

**Request Body:**

```json
{
  "title": "Pan Tadeusz",
  "year": 1834,
  "authorId": 1
}
```

**Walidacja:**

- `title` - wymagane
- `year` - nie może być ujemny
- `authorId` - musi wskazywać na istniejącego autora

#### PUT /books/{id}

Aktualizuje dane książki.

**Request Body:**

```json
{
  "title": "Pan Tadeusz",
  "year": 1834,
  "authorId": 1
}
```

#### DELETE /books/{id}

Usuwa książkę.

### Copies

#### GET /copies

Zwraca listę wszystkich egzemplarzy wraz z danymi książek i autorów.

#### GET /copies/{id}

Zwraca egzemplarz o podanym id.

#### POST /copies

Tworzy nowy egzemplarz.

**Request Body:**

```json
{
  "bookId": 1
}
```

**Walidacja:**

- `bookId` - musi wskazywać na istniejącą książkę

#### PUT /copies/{id}

Aktualizuje egzemplarz.

**Request Body:**

```json
{
  "bookId": 1
}
```

#### DELETE /copies/{id}

Usuwa egzemplarz.

## Kody HTTP

| Kod | Opis                                    |
| --- | --------------------------------------- |
| 200 | OK - pomyślne pobranie lub aktualizacja |
| 201 | Created - pomyślne utworzenie zasobu    |
| 204 | No Content - pomyślne usunięcie zasobu  |
| 400 | Bad Request - błąd walidacji            |
| 404 | Not Found - zasób nie istnieje          |

## Relacje

- Jeden autor może mieć wiele książek
- Jedna książka może mieć wiele egzemplarzy
- Usunięcie autora powoduje usunięcie jego książek (CASCADE)
- Usunięcie książki powoduje usunięcie jej egzemplarzy (CASCADE)
