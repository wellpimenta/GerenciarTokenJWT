# Author
  Wellington Guimarães Pimenta
  22 October 2025
  
# TokenControle

TokenControle is a .NET-based JWT token management component designed to generate, validate, monitor, and distribute authentication tokens through email.

The project includes automatic token renewal, expiration monitoring, and email delivery capabilities, providing a simple 
centralized solution for managing access tokens within internal applications and services.

---

## Features

- JWT token generation using HMAC SHA256.
- Token validation.
- Automatic token expiration monitoring.
- Singleton token manager implementation.
- Background service for token lifecycle management.
- Email delivery of generated tokens.
- Remaining validity time calculation.
- Configurable token expiration period.

---

## Architecture

### Components

#### JwtTokenManager

Main service responsible for:

- Generating JWT tokens.
- Validating existing tokens.
- Tracking token expiration.
- Providing the current valid token.
- Sending tokens via email.
- Managing token renewal.

Implemented using the Singleton pattern to ensure only one active token instance exists throughout the application.

#### TokenResponse

Data transfer object (DTO) that stores token information:

| Property | Description |
|-----------|-------------|
| Token | Generated JWT token |
| DataGeracao | Token creation date |
| HoraInicio | Token validity start time |
| HoraFinal | Token expiration time |
| IsValido | Indicates whether the token is valid |
| Mensagem | Error or status message |

#### TokenBackgroundService

Background monitoring service responsible for:

- Checking token status every minute.
- Detecting token expiration.
- Generating a new token automatically when needed.
- Warning when the token is close to expiration.

---

## Token Lifecycle

```text
Application Start
       │
       ▼
Generate Token
       │
       ▼
Store Current Token
       │
       ▼
Background Monitor
       │
       ├── Token Valid
       │       │
       │       ▼
       │   Continue Monitoring
       │
       └── Token Expired
               │
               ▼
         Generate New Token
