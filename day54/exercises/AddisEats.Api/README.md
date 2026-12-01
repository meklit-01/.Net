
## Exercise 4 – Service Lifetime Experiment

| Lifetime | First Request | Second Request | Result |
|---|---|---|---|
| Transient | New value | New value | Changes |
| Scoped | New value | New value | Changes |
| Singleton | Captured value | Same value | Does not change |

Explanation:

Transient creates a new service instance whenever it is requested, while Scoped creates one instance per HTTP request.

Singleton creates one instance for the entire application lifetime, so its captured value remains the same across requests.
