# E-Commerce Microservices System

## 🚀 Project Structure

Bu proje, event-driven architecture kullanarak oluşturulmuş kapsamlı bir e-ticaret mikro hizmetler sistemidir.

```
src/
├── ApiGateway/              # YARP ile API Gateway
├── BuildingBlocks/          # Ortak kütüphaneler
│   ├── Common/              # Domain base sınıfları
│   └── EventBus/            # Kafka event bus implementasyonu
├── Services/                # Mikroservisler
│   ├── Identity/            # Kullanıcı yönetimi
│   ├── Orders/              # Sipariş yönetimi  
│   ├── Payments/            # Ödeme işlemleri
│   ├── Inventory/           # Stok yönetimi
│   ├── Shipping/            # Kargo işlemleri
│   └── Notifications/       # Bildirimler
└── Frontend/                # React TypeScript SPA
```

## 🏗️ Architecture

### Clean Architecture
Her mikroservis 4 katmanlı Clean Architecture pattern'ini takip eder:
- **Domain**: Entity'ler, Value Object'ler, Domain Event'ler
- **Application**: Use Case'ler, DTOs, Servis Interface'leri  
- **Infrastructure**: Database, External API entegrasyonları
- **API**: REST Controllers, Middleware'ler

### Event-Driven Design
- Apache Kafka ile asenkron event communication
- Saga Choreography pattern ile distributed transactions
- Domain Event'ler ile loose coupling

### Database Per Service
- Her mikroservis kendi MongoDB veritabanına sahip
- Proper data isolation ve service autonomy

## 🚀 Getting Started

### Prerequisites
- .NET 8 SDK
- Docker & Docker Compose
- Node.js (React frontend için)

### Quick Start
```bash
# Infrastructure'ı başlat
./scripts/start-infrastructure.sh

# Kafka topic'lerini oluştur
./scripts/create-kafka-topics.sh

# Test verileri ekle
./scripts/seed-data.sh

# Microservisleri çalıştır
cd src
dotnet run --project Services/Identity/Identity.API
# Diğer servisler için de aynı şekilde...

# Frontend'i başlat
cd src/Frontend/ecommerce-frontend
npm start
```

## 🔧 Development

### Build
```bash
cd src
dotnet build
```

### Test
```bash
cd src  
dotnet test
```

### Services

#### Identity Service (Port 5001)
- User registration/authentication
- JWT token generation
- Role management
- Swagger: http://localhost:5001/swagger

#### Orders Service (Port 5002)
- Order management
- Order saga orchestration
- Swagger: http://localhost:5002/swagger

#### Payments Service (Port 5003)
- Payment processing
- Integration with payment providers
- Swagger: http://localhost:5003/swagger

#### Inventory Service (Port 5004)
- Product stock management
- Stock reservation
- Swagger: http://localhost:5004/swagger

#### Shipping Service (Port 5005)
- Shipping management
- Tracking integration
- Swagger: http://localhost:5005/swagger

#### Notifications Service (Port 5006)
- Email/SMS notifications
- Event-driven messaging
- Swagger: http://localhost:5006/swagger

## 📋 API Documentation

Tüm servisler Swagger UI ile dokümante edilmiştir:
- API Gateway: http://localhost:5000/swagger
- Identity: http://localhost:5001/swagger
- Orders: http://localhost:5002/swagger
- Payments: http://localhost:5003/swagger
- Inventory: http://localhost:5004/swagger
- Shipping: http://localhost:5005/swagger
- Notifications: http://localhost:5006/swagger

## 🐳 Docker Support

```bash
# Tüm servisleri Docker ile çalıştır
docker-compose up -d

# Sadece infrastructure
docker-compose up -d kafka mongodb redis
```

## 🔄 Event Flows

### Order Creation Saga
1. Order created → OrderCreated event
2. Inventory reserves stock → StockReserved event
3. Payment processed → PaymentProcessed event  
4. Shipping created → ShippingCreated event
5. Notification sent → NotificationSent event

### Compensation Flows
- Stock reservation failure → Cancel order
- Payment failure → Release stock → Cancel order
- Shipping failure → Refund payment → Release stock → Cancel order

## 📊 Monitoring

- Health checks: `/health` endpoint for all services
- Structured logging with Serilog
- Distributed tracing with OpenTelemetry
- Metrics collection with custom providers

## 🚀 Technology Stack

- **Backend**: .NET 8, ASP.NET Core
- **Database**: MongoDB (per service)
- **Message Broker**: Apache Kafka
- **API Gateway**: YARP (Yet Another Reverse Proxy)
- **Frontend**: React 18, TypeScript, Vite
- **Authentication**: JWT Bearer tokens
- **Documentation**: Swagger/OpenAPI
- **Containerization**: Docker, Docker Compose
- **Logging**: Serilog
- **Tracing**: OpenTelemetry

## 📄 Documentation

Detaylı dokümantasyon için `docs/` klasörüne bakınız:
- [Service Responsibilities](../docs/service-responsibilities.md)
- [Event Flows](../docs/event-flows.md)
- [MongoDB Schemas](../docs/mongodb-schemas.md)
- [API Gateway Configuration](../docs/api-gateway.md)
- [Scalability & Resilience](../docs/scalability-resilience.md)

## 🤝 Contributing

1. Fork the repository
2. Create feature branch
3. Commit your changes
4. Push to the branch
5. Create a Pull Request

## 📝 License

This project is licensed under the MIT License.