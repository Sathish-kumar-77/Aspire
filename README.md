# UPI Fraud Detection Demo

## Folder Structure

```
.
├── backend
│   ├── Controllers
│   ├── DTOs
│   ├── Data
│   ├── Models
│   ├── Services
│   ├── Program.cs
│   ├── appsettings.json
│   └── UpiFraudApi.csproj
├── frontend
│   ├── angular.json
│   ├── package.json
│   ├── tsconfig.json
│   ├── tsconfig.app.json
│   └── src
│       ├── app
│       │   ├── app.component.html
│       │   ├── app.component.ts
│       │   ├── app-routing.module.ts
│       │   ├── app.module.ts
│       │   ├── components
│       │   ├── guards
│       │   ├── interceptors
│       │   └── services
│       ├── index.html
│       ├── main.ts
│       └── styles.css
└── ml-service
    ├── app.py
    ├── train.py
    └── requirements.txt
```

## Run Instructions

### 1) ML Service

```bash
cd ml-service
python -m venv .venv
source .venv/bin/activate
pip install -r requirements.txt
python train.py
uvicorn app:app --host 0.0.0.0 --port 8000
```

### 2) ASP.NET Core API

```bash
cd backend
dotnet restore
dotnet ef database update
DOTNET_ENVIRONMENT=Development dotnet run --urls http://localhost:5000
```

### 3) Angular UI

```bash
cd frontend
npm install
npm start
```

## Example Requests

### Register

```
POST http://localhost:5000/api/auth/register
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "Pass@123"
}
```

**Response**

```
{
  "token": "<jwt>",
  "email": "user@example.com",
  "role": "User"
}
```

### Login

```
POST http://localhost:5000/api/auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "Pass@123"
}
```

### Create Transaction

```
POST http://localhost:5000/api/transactions
Authorization: Bearer <jwt>
Content-Type: application/json

{
  "upiId": "alex@upi",
  "amount": 4500,
  "note": "Dinner",
  "deviceId": "dev-123",
  "city": "Mumbai"
}
```

**Response**

```
{
  "id": "f1b0f9a8-efc1-4c2b-8b32-0a41c2a4a21f",
  "upiId": "alex@upi",
  "amount": 4500,
  "note": "Dinner",
  "decision": "Safe",
  "probability": 0.18,
  "reasons": [
    "Normal transaction pattern"
  ],
  "createdAt": "2024-06-01T12:20:10.400Z"
}
```

### History

```
GET http://localhost:5000/api/transactions
Authorization: Bearer <jwt>
```

## Troubleshooting

- **CORS**: `Program.cs` enables `http://localhost:4200`. Update if your Angular port differs.
- **HTTPS dev certs**: use `dotnet dev-certs https --trust` if you want HTTPS locally.
- **SMTP**: Update `appsettings.json` SMTP settings to real credentials for alerts.
- **ML service**: Ensure `train.py` has generated artifacts before starting the API.
