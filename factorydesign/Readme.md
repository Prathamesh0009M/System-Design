# Factory Method Design Pattern - C#

## Overview
Factory Method is a **Creational Design Pattern** used to create objects without exposing object creation logic to the client.

Instead of creating objects directly using `new`, the client asks a factory to create the required object.

---

## Example Used
Notification System

Supported notifications:
- Email Notification
- SMS Notification

---

## Structure

### Product Interface
Defines common behavior.

```csharp
INotification
```

### Concrete Products
Actual implementations.

```csharp
EmailNotification
SMSNotification
```

### Factory Interface
Defines object creation method.

```csharp
INotificationFactory
```

### Concrete Factories
Responsible for creating specific objects.

```csharp
EmailFactory
SMSFactory
```

### Client
Uses factory and product interface without depending on concrete classes.

---

## Flow

Client → Factory → Notification Object → Send()

Example:

Client → EmailFactory → EmailNotification → Send()

---

## Advantages

- Loose Coupling
- Centralized Object Creation
- Easy to Extend
- Better Code Maintainability

---

## Key Idea

> Client should depend on interfaces, not concrete implementations.

Instead of:

```csharp
new EmailNotification()
```

Use:

```csharp
factory.CreateNotification()
```

---

## Run Project

```bash
dotnet run
```

Output:

```text
Sending Email... Hello from Prathamesh
```