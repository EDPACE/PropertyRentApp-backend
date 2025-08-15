# RentApp Backend

A .NET 8 Web API for a property rental application built with Clean Architecture principles.

## Project Structure

### Domain Layer (`RentApp.Domain`)

- **Entities**: Core business objects (User, Property, Booking, Payment, Review, Referral, Notification)
- **Value Objects**: Immutable objects (Address)
- **Enums**: Property types, user roles, booking statuses, payment statuses, referral statuses, notification types
- **Interfaces**: Repository and unit of work contracts (✅ All implemented)
- **Domain Events**: Domain-driven design events

### Application Layer (`RentApp.Application`)

- **DTOs**: Data transfer objects for API communication
- **Services**: Business logic and use cases (✅ All implemented)
- **Interfaces**: Service contracts
- **Mappings**: AutoMapper profiles for all entities
- **Specifications**: Query specifications for filtering

### Infrastructure Layer (`RentApp.Infrastructure`)

- **Data**: Entity Framework DbContext and configurations
- **Repositories**: Data access implementations (✅ All specialized repositories implemented)
- **Unit of Work**: Transaction management
- **Identity**: ASP.NET Core Identity integration
- **External Services**: Email service, OTP service, payment gateway, third-party integrations (✅ All implemented)

### API Layer (`RentApp.API`)

- **Controllers**: REST API endpoints (✅ All implemented)
- **Models**: Request/response models
- **Filters**: Global exception handling
- **Middleware**: JWT authentication middleware
- **Swagger**: API documentation

## Entity Model

### Core Entities

- **User**: Users with roles (Tenant, Owner, Admin)
- **Property**: Rental properties with types (Studio, 1BHK, 2BHK, 3BHK, Villa, etc.)
- **Booking**: Property bookings with lock-in periods
- **Payment**: Payment transactions for bookings
- **Review**: User reviews and ratings for properties
- **Referral**: User referral system with earnings
- **Notification**: User notifications for various events

### Relationships

- User 1 → \* Properties (as Owner)
- User 1 → \* Bookings (as Tenant)
- User 1 → \* Reviews
- User 1 → \* Referrals (as Referrer)
- Property 1 → \* Bookings
- Property 1 → \* Reviews
- Booking 1 → \* Payments

## API Endpoints

### Authentication & OTP

- `POST /api/auth/send-otp` - Send OTP to mobile number
- `POST /api/auth/verify-otp` - Verify OTP and get JWT token

### Properties

- `GET /api/properties` - List all properties with filters & pagination
- `GET /api/properties/search` - Search properties by street, city, pincode, type
- `GET /api/properties/{id}` - Get property details with images, amenities, rules
- `POST /api/properties/{id}/like` - Like/Unlike property
- `POST /api/properties` - Create new property (Owner/Admin only)
- `PUT /api/properties/{id}` - Update property (Owner/Admin only)
- `DELETE /api/properties/{id}` - Delete property (Owner/Admin only)

### Bookings

- `POST /api/bookings` - Create booking
- `GET /api/bookings/{id}` - Get booking detail
- `GET /api/bookings/user` - Get user's bookings list

### Payments

- `POST /api/payments/initiate` - Start payment process
- `POST /api/payments/confirm` - Confirm payment

### Reviews

- `POST /api/reviews` - Add review to property
- `GET /api/reviews/{propertyId}` - Fetch reviews for property

### Referrals

- `GET /api/referrals` - List referrals & earnings
- `POST /api/referrals/withdraw` - Withdraw earnings

### Notifications

- `GET /api/notifications` - Get user notifications
- `POST /api/notifications/{id}/mark-read` - Mark notification as read
- `POST /api/notifications/mark-all-read` - Mark all notifications as read

## Features

- ✅ Clean Architecture with proper separation of concerns
- ✅ Entity Framework Core 8 with SQL Server
- ✅ JWT-based authentication with OTP
- ✅ Role-based authorization
- ✅ AutoMapper for object mapping
- ✅ Repository pattern with Unit of Work
- ✅ Global exception handling
- ✅ Swagger API documentation
- ✅ CORS support
- ✅ Input validation with Data Annotations
- ✅ Comprehensive entity relationships
- ✅ Advanced filtering and specifications
- ✅ Pagination support
- ✅ OTP-based authentication
- ✅ Payment gateway integration
- ✅ Referral system with earnings
- ✅ Notification system
- ✅ **All Service Implementations Complete**
- ✅ **All External Service Integrations Complete**
- ✅ **All Specialized Repository Implementations Complete**

## Service Implementations

### Core Services

- **AuthService**: OTP generation, validation, and JWT token issuance
- **PropertyService**: Property CRUD, search, filtering, and like functionality
- **BookingService**: Booking creation and management
- **PaymentService**: Payment initiation and confirmation
- **ReviewService**: Review creation and property rating updates
- **ReferralService**: Referral tracking and earnings management
- **NotificationService**: User notification management

### External Services

- **OtpService**: OTP generation, caching, and SMS integration
- **PaymentGatewayService**: Payment gateway API integration
- **EmailService**: SMTP email service

## Repository Implementations

### Specialized Repositories

- **UserRepository**: User-specific operations (mobile/email lookup, user type filtering, uniqueness validation)
- **PropertyRepository**: Property-specific operations (availability, type filtering, price ranges, location search, rating updates)
- **BookingRepository**: Booking-specific operations (user/property bookings, availability checking, date range queries, revenue tracking)
- **PaymentRepository**: Payment-specific operations (transaction tracking, status filtering, user payment history)
- **ReviewRepository**: Review-specific operations (property reviews, rating calculations, user review history, top-rated reviews)
- **ReferralRepository**: Referral-specific operations (earnings tracking, status filtering, top referrers, user referral history)
- **NotificationRepository**: Notification-specific operations (user notifications, type filtering, bulk operations, cleanup)

### Repository Features

- **Eager Loading**: Proper entity relationships with Include() statements
- **Advanced Queries**: Complex filtering, sorting, and aggregation operations
- **Performance Optimization**: Efficient database queries with proper indexing considerations
- **Business Logic**: Repository-level business rules and validations
- **Data Consistency**: Proper transaction management and data integrity

## Getting Started

### Prerequisites

- .NET 8 SDK
- SQL Server (LocalDB or full instance)
- Visual Studio 2022 or VS Code

### Setup

1. Clone the repository
2. Update connection string in `appsettings.json`
3. Update JWT secret and email settings
4. Configure OTP and payment gateway settings
5. Run the following commands:

```bash
# Restore packages
dotnet restore

# Build the solution
dotnet build

# Run the API
cd RentApp.API
dotnet run
```

### Database

The application will create the database automatically on first run. For production, use migrations:

```bash
# Add migration
dotnet ef migrations add InitialCreate

# Update database
dotnet ef database update
```

### API Documentation

Once running, visit `https://localhost:7000` (or your configured port) to access Swagger UI.

## Filtering & Pagination

### Property Filtering Options

- `city`: Filter by city name
- `propertyType`: Filter by property type (Studio, 1BHK, 2BHK, etc.)
- `minPrice`/`maxPrice`: Filter by price range
- `minRating`: Filter by minimum rating
- `isAvailable`: Filter by availability

### Pagination

All list endpoints support pagination with:

- `page`: Page number (default: 1)
- `pageSize`: Items per page (default: 10)

## Authentication

The API uses JWT tokens for authentication. Include the token in the Authorization header:

```
Authorization: Bearer <your-jwt-token>
```

## Configuration

Key configuration sections in `appsettings.json`:

- **ConnectionStrings**: Database connection string
- **Jwt**: JWT token configuration
- **Email**: SMTP settings for email service
- **Sms**: SMS service configuration (Twilio, etc.)
- **PaymentGateway**: Payment gateway API configuration
- **Cache**: Redis or memory cache configuration

## Security

- JWT tokens for authentication
- OTP-based mobile verification
- Role-based authorization
- Input validation and sanitization
- HTTPS enforcement
- CORS policy configuration

## Development Notes

### Service Dependencies

All services are properly registered with dependency injection and follow Clean Architecture principles. Services use:

- Repository pattern for data access
- Unit of Work for transaction management
- AutoMapper for object mapping
- Proper exception handling and validation

### Repository Pattern Implementation

- **Generic Repository**: Base `IRepository<T>` interface with common CRUD operations
- **Specialized Repositories**: Entity-specific repositories with business logic and complex queries
- **Dependency Injection**: All repositories properly registered and injected
- **Performance**: Optimized queries with proper Include() statements and filtering

### External Integrations

- **OTP Service**: Uses distributed cache (Redis/Memory) for OTP storage
- **Payment Gateway**: HTTP client-based integration with configurable endpoints
- **Email Service**: SMTP-based email sending

### Mock Implementations

For development purposes, some external services include mock implementations:

- OTP validation always succeeds in development
- Payment gateway returns mock transaction IDs
- SMS sending is simulated

## Contributing

1. Follow the established naming conventions
2. Maintain Clean Architecture principles
3. Add appropriate unit tests
4. Update documentation as needed

## License

This project is licensed under the MIT License.
