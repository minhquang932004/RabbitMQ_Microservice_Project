# ElectricVehicleM Microservices Solution

## Overview

This solution demonstrates a microservices architecture using .NET 8, MassTransit, RabbitMQ, Ocelot API Gateway and MAUI application for testing. It consists of three microservices and one API gateway, communicating via HTTP and RabbitMQ queues.

- `ElectricVehicleM.MauiBlazorApp.QuangNM` 
- `ElectricVehicleM.PromotionQuangNms.Microservices.QuangNM` (Port 7100)
- `ElectricVehicleM.PromotionUsageQuangNms.Microservices.QuangNM` (Port 7159)
- `ElectricVehicleM.Responses.Microservices.QuangNM` (Port 7275)
- `ElectricVehicleM.OcelotAPIGateway.QuangNM` (Gateway; example port 7221)

Message broker: RabbitMQ (localhost)

## How it works (end-to-end)

1. Client sends HTTP request to Ocelot (gateway).
2. Ocelot forwards the request to the 1st microservice `PromotionQuangNms`.
3. `PromotionQuangNms` publishes a `PromotionsQuangNm` message to RabbitMQ queue `promotionQueue` and returns an immediate HTTP response.
4. The 2nd microservice `PromotionUsageQuangNms` consumes the message from `promotionQueue`, processes it, and publishes a `PromotionResponse` message to `promotionResponseQueue`.
5. The 3rd microservice `Responses` consumes messages from `promotionResponseQueue` and stores them in an in-memory dictionary for retrieval via HTTP.
6. Client polls the result via Ocelot (`/gateway/PromotionResponses/{promotionId}`), which forwards to the `Responses` microservice.
7. Maui app can be used to test the end-to-end flow.

## RabbitMQ access

- Management UI: http://127.0.0.1:15672
- User: `guest`
- Pass: `guest`
- Queues used:
  - `promotionQueue`
  - `promotionResponseQueue`
  - MassTransit may create diagnostic queues (e.g., `<queue>_skipped`) if a message cannot be delivered or processed.

## Important configuration

### Ocelot (`ElectricVehicleM.OcelotAPIGateway.QuangNM/ocelot.json`)

```json
{
  "Routes": [
    {
      "DownstreamPathTemplate": "/api/PromotionQuangNms",
      "DownstreamScheme": "https",
      "DownstreamHostAndPorts": [{ "Host": "localhost", "Port": 7100 }],
      "UpstreamPathTemplate": "/gateway/Promotion",
      "UpstreamHttpMethod": ["POST", "PUT", "GET"]
    },
    {
      "DownstreamPathTemplate": "/api/PromotionUsageQuangNms",
      "DownstreamScheme": "https",
      "DownstreamHostAndPorts": [{ "Host": "localhost", "Port": 7159 }],
      "UpstreamPathTemplate": "/gateway/Usage",
      "UpstreamHttpMethod": ["POST", "PUT", "GET"]
    },
    {
      "DownstreamPathTemplate": "/api/PromotionResponses/{promotionId}",
      "DownstreamScheme": "https",
      "DownstreamHostAndPorts": [{ "Host": "localhost", "Port": 7275 }],
      "UpstreamPathTemplate": "/gateway/PromotionResponses/{promotionId}",
      "UpstreamHttpMethod": ["POST", "PUT", "GET"]
    }
  ]
}
```

Notes:
- Ensure ports match the actual ports used by each microservice.
- For local dev with self-signed certs, either trust the dev certificate or switch `DownstreamScheme` to `http` and run downstream services on HTTP.
- Somehow my Maui project cannot use packages for IOS and MacCatalyst, therefore Maui app only targets Android and Windows.

### Shared message contract

`PromotionResponse` is defined once in the shared project `ElectricVehicleM.BusinessObject.Shared.Model.QuangNM` and referenced by both producer and consumer. This prevents type-mismatch issues that lead to messages in `_skipped` queues.

## Run the solution

Prerequisites:
- .NET 8 SDK
- RabbitMQ running locally (Docker or installed)
- Dev HTTPS certificates trusted (or use HTTP everywhere for local testing)

Recommended order (each in its own terminal):
1. Start RabbitMQ and open the management UI (http://127.0.0.1:15672, guest/guest).
2. Run `ElectricVehicleM.PromotionQuangNms.Microservices.QuangNM` (port 7100).
3. Run `ElectricVehicleM.PromotionUsageQuangNms.Microservices.QuangNM` (port 7159).
4. Run `ElectricVehicleM.Responses.Microservices.QuangNM` (port 7275).
5. Run `ElectricVehicleM.OcelotAPIGateway.QuangNM` (gateway; e.g., port 7221).

Each service logs a banner like:
- `=== PromotionQuangNms Microservice Started ===`
- `=== PromotionUsageQuangNms Microservice Started ===`
- `=== Response Microservice Started ===`
- `=== Ocelot Gateway Started ===`

## Use the APIs via Ocelot (Postman examples)

Replace `<gateway-port>` with your Ocelot port (e.g., `7221`).

1) Create a promotion (publish to RabbitMQ)
- Method: POST
- URL: `https://localhost:<gateway-port>/gateway/Promotion`
- Body (JSON):
```json
{
  "promotionQuangNmid": 24,
  "title": "Test Promotion",
  "applicableModel": "ModelX",
  "createdAt": "2025-10-29T10:00:00Z",
  "isActive": true
}
```
- Expected: `200 OK` (acknowledges publish). Processing is async.

2) Poll for the processed result
- Method: GET
- URL: `https://localhost:<gateway-port>/gateway/PromotionResponses/24`
- If processed:
```json
{
  "status": 200,
  "message": "Promotion processed successfully.",
  "data": {
    "promotionId": 24,
    "status": "Processed",
    "timestamp": "2025-10-29T10:35:10.848544Z"
  }
}
```
- If not yet processed:
```json
{
  "status": 404,
  "message": "Promotion response not found."
}
```

## Troubleshooting

- 404 via Ocelot but works directly: verify Ocelot downstream ports and schemes. Ensure the Responses service has consumed and stored the message before polling.
- `_skipped` queue messages in RabbitMQ: usually a message contract mismatch or a consumer exception. Ensure both services reference the shared `PromotionResponse` type and check consumer logs.
- SSL/HTTPS errors locally: trust the ASP.NET Core dev certificate or use HTTP by setting `DownstreamScheme` to `http` and running downstream services on HTTP.
- In-memory store is per-process: running multiple instances of the Responses service will not share memory. For production, use a shared store (Redis/SQL/etc.).

## Project structure (key projects)

- `ElectricVehicleM.BusinessObject.Shared.Model.QuangNM` — Shared message contracts (`PromotionResponse`, etc.)
- `ElectricVehicleM.PromotionQuangNms.Microservices.QuangNM` — Publishes `promotionQueue`
- `ElectricVehicleM.PromotionUsageQuangNms.Microservices.QuangNM` — Consumes `promotionQueue`, publishes `promotionResponseQueue`
- `ElectricVehicleM.Responses.Microservices.QuangNM` — Consumes `promotionResponseQueue`, exposes HTTP GET
- `ElectricVehicleM.OcelotAPIGateway.QuangNM` — API Gateway
- `ElectricVehicleM.MauiBlazorApp.QuangNM` — MAUI app for testing


## License

MIT