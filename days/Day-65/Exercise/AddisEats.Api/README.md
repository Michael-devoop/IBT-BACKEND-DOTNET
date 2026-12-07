# Day 65 — Email & Notifications

## Notification matrix

| Event | Customer | Restaurant | Courier |
|---|---|---|---|
| Order placed | Email + SMS | Email | — |
| Order accepted | SMS | — | — |
| Order rejected | Email + SMS | — | — |
| Courier assigned | SMS | — | SMS |
| Out for delivery | SMS | — | — |
| Delivered | Email | Email (daily digest) | — |
| Order cancelled | Email | Email | SMS if assigned |
| Payment failed | Email + SMS | — | — |

## Local email

The API writes development messages as multipart `.eml` files under `Outbox/`. The folder is gitignored. The sender only accepts reserved `example.com` recipients; no real provider or inbox is contacted.

## Order-confirmed SMS

`Addis Eats: order AE-2026-0091 confirmed. Yod Abyssinia, 530.50 ETB. Arriving in Bole by 20:15.`

Character count: 95 including spaces and punctuation. This is below the 160-character GSM limit, so it is one SMS.

በአማርኛ ሲጻፍ የዩኒኮድ ኢንኮዲንግ የአንድ ኤስኤምኤስ ገደቡን ወደ 70 ቁምፊዎች ያወርዳል።
