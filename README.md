# Museum Entry

A small HTTP service that tells a museum's ticket desk what a visitor pays.

## API

`GET /price?age=40` returns

```json
{ "price": 150, "currency": "SEK" }
```

`GET /health` returns 200 when the service is up.

## Prices

| Visitor | Age | Price |
|---|---|---|
| Child | under 18 | 80 |
| Adult | 18 to 64 | 150 |
| Senior | 65 and over | 100 |

- Ages from 0 to 120 are accepted, as whole years
- Prices are exact decimals and are never rounded

## Run

```sh
dotnet run --project src/MuseumEntry
```

The service listens on port 8080.

## Test

```sh
dotnet test
```

## Errors

`GET /price` returns 400 when the age is

- missing or empty
- not a whole number
- below 0 or above 120

For example, each of these returns 400:

```text
GET /price
GET /price?age=old
GET /price?age=121
```
