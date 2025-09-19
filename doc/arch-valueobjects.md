# Architectural Decision: When to create Value objects vs Primitive property

``` mermaid
flowchart TD
    A[Does the field represent a domain concept beyond raw data?] -->|No| B[Keep as primitive property\nUse annotations/validators]
    A -->|Yes| C[Does it have business rules or invariants?]
    C -->|No| B
    C -->|Yes| D[Is it reusable across multiple entities/aggregates?]
    D -->|Yes| E[Create as Value Object\nEncapsulate rules, immutability, equality]
    D -->|No| F[Create as VO only if complexity justifies it]
```

| Aspect               | Primitive Property         | Value Object (VO)                                | Entity                                         |
| -------------------- | -------------------------- | ------------------------------------------------ | ---------------------------------------------- |
| **Identity**         | None (just raw data)       | No identity, equality by value                   | Has identity (ID), equality by identity        |
| **Immutability**     | Usually mutable            | Always immutable                                 | Often mutable                                  |
| **Domain Meaning**   | Low                        | High → encapsulates domain concepts/rules        | High → represents domain actors/records        |
| **Validation Rules** | Basic (length, format)     | Domain-specific, complex, reusable rules         | Entity-level invariants, business processes    |
| **Behavior/Methods** | None                       | Rich → encapsulates behavior and rules           | Rich → business logic spanning multiple fields |
| **Reusability**      | Low                        | High → used in multiple entities                 | Limited to one aggregate                       |
| **Examples**         | `string CustomerName`      | `Address`, `ContactNumber`, `GSTNumber`, `Money` | `Customer`, `Order`, `Invoice`                 |
| **When to Use**      | Simple, UI validation only | Domain concept, invariants, composite fields     | When you need lifecycle + identity             |
