
## Exercise 4 – Service Lifetime Experiment

| Lifetime | First Request | Second Request | Result |
|---|---|---|---|
| Transient | New value | New value | Changes |
| Scoped | New value | New value | Changes |
| Singleton | Captured value | Same value | Does not change |

Explanation:

Transient creates a new service instance whenever it is requested, while Scoped creates one instance per HTTP request.

Singleton creates one instance for the entire application lifetime, so its captured value remains the same across requests.
## Exercise 7 – Missing Service Registration

Exception:
InvalidOperationException

Observation:
The error told me that the IClock service was not registered
in the Dependency Injection container, so ASP.NET Core
could not create HealthController.
## Exercise 8 – Middleware Order

Authentication must run before authorization because the
application needs to identify the user before checking
whether that user has permission to access a protected endpoint.