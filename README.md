# Clinic Scheduling API

ASP.NET Core project for managing patients, doctors, schedules, appointments, GraphQL access, and real-time SignalR notifications.

## Architecture

- `Controllers` expose REST endpoints.
- `GraphQL` exposes the same core functionality via queries and mutations.
- `Services` hold business rules and validation.
- `Data/AppDbContext` handles persistence.
- `SignalR/ClinicHub` publishes real-time events from service methods.

## Run the API

```bash
dotnet run --project "c:\Users\Valentin\source\repos\nomer 5\nomer 5\nomer 5.csproj"
```

REST base URL is shown in the console.
GraphQL endpoint: `/graphql`
SignalR hub endpoint: `/hubs/clinic`

## GraphQL examples

### Query all patients

```graphql
query {
  patients {
    id
    firstName
    lastName
    isActive
  }
}
```

### Query doctor free slots

```graphql
query {
  doctorFreeSlots(doctorId: 1, date: "2026-06-01") 
}
```

### Create and confirm appointment

```graphql
mutation {
  createAppointment(input: {
    patientId: 1
    doctorId: 1
    roomId: 1
    medicalServiceId: 1
    scheduledAt: "2026-06-01T10:00:00Z"
  }) {
    id
    status
  }
}
```

```graphql
mutation {
  confirmAppointment(id: 1, userId: 1) {
    id
    status
  }
}
```

## SignalR events

The hub broadcasts these events with useful payload data:

- `appointment.created`
- `appointment.confirmed`
- `appointment.canceled`
- `appointment.rescheduled`
- `appointment.completed`
- `appointment.noshow`
- `schedule.blocked`
- `doctor.deactivated`
- `room.deactivated`

## Run tests

```bash
dotnet test "c:\Users\Valentin\source\repos\nomer 5\nomer 5.UnitTests\nomer 5.UnitTests.csproj"
dotnet test "c:\Users\Valentin\source\repos\nomer 5\nomer 5.IntegrationTests\nomer 5.IntegrationTests.csproj"
```
