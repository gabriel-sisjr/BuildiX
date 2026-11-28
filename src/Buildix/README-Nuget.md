# Buildix

A .NET library for building SQL `SELECT` statements with a fluent API, plus a reader that lists the tables and columns of a database.

> **Pre-alpha: don't use it in production.**
>
> - **The API will change.** A rewrite of the core is planned, and nothing here is stable.
> - **No protection against SQL injection.** Values, identifiers (table and column names), join conditions and operators are concatenated into the SQL text, with no parameters and no escaping. Never pass untrusted input. See the [security policy](https://github.com/gabriel-sisjr/DynamicQueryBuilder/blob/develop/SECURITY.md).
> - **Almost no validation.** The only check on names is that the upper-cased `FROM` table is a key of the map passed to `Setup`.
> - **The metadata reader works with PostgreSQL only.** With MySQL its catalog query currently fails.

Buildix was called DynamicQueryBuilder until November 2026. The `DynamicQueryBuilder` package on nuget.org is an unrelated project, not an older version of this library.

## Example

```csharp
using Buildix.Builders;
using Buildix.Models.Enums.SqlOperators;

var tables = new Dictionary<string, List<string>>
{
    ["USERS"] = ["Id", "Name", "Email", "Age"],
};

var sql = QueryBuilder.Create()
    .Setup(tables)
    .FromTable("Users")
    .Columns("Id", "Name")
    .FilterBy("Age", ComparisonOperators.GREATER_THAN, "18")
    .GenerateSql();
// SELECT Id, Name FROM USERS WHERE Age > 18
```

`FromTable` upper-cases the table name before looking it up in the map, so the keys must be upper-case. The value `"18"` is copied into the SQL as written.

## Target frameworks

`net10.0` and `net8.0`.

## Links

- [Documentation](https://gabriel-sisjr.github.io/DynamicQueryBuilder/): getting started and the API reference
- [Source code](https://github.com/gabriel-sisjr/DynamicQueryBuilder), including the known limitations in the README
- [Changelog](https://github.com/gabriel-sisjr/DynamicQueryBuilder/blob/develop/CHANGELOG.md)
- [Security policy](https://github.com/gabriel-sisjr/DynamicQueryBuilder/blob/develop/SECURITY.md)
- [License](https://github.com/gabriel-sisjr/DynamicQueryBuilder/blob/develop/LICENSE): MIT
