// Pointwise suppressions of analyzer findings that change the public API to fix. Every
// entry names one member; nothing here is suppressed project-wide. Remove each entry
// with the rename that fixes it.

using System.Diagnostics.CodeAnalysis;

// CA1707: SCREAMING_CASE enum members (the SQL keywords they stand for). Renaming them
// breaks every caller, so it happens with the naming rework in F2-10.

[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Renamed in F2-10.", Scope = "member", Target = "~F:Buildix.Models.Enums.SqlOperators.ComparisonOperators.NOT_EQUAL")]
[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Renamed in F2-10.", Scope = "member", Target = "~F:Buildix.Models.Enums.SqlOperators.ComparisonOperators.GREATER_THAN")]
[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Renamed in F2-10.", Scope = "member", Target = "~F:Buildix.Models.Enums.SqlOperators.ComparisonOperators.LESS_THAN")]
[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Renamed in F2-10.", Scope = "member", Target = "~F:Buildix.Models.Enums.SqlOperators.ComparisonOperators.GREATER_OR_EQUAL")]
[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Renamed in F2-10.", Scope = "member", Target = "~F:Buildix.Models.Enums.SqlOperators.ComparisonOperators.LESS_OR_EQUAL")]
[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Renamed in F2-10.", Scope = "member", Target = "~F:Buildix.Models.Enums.SqlOperators.InclusionOperators.NOT_IN")]
[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Renamed in F2-10.", Scope = "member", Target = "~F:Buildix.Models.Enums.SqlOperators.JoinOperators.INNER_JOIN")]
[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Renamed in F2-10.", Scope = "member", Target = "~F:Buildix.Models.Enums.SqlOperators.JoinOperators.LEFT_JOIN")]
[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Renamed in F2-10.", Scope = "member", Target = "~F:Buildix.Models.Enums.SqlOperators.JoinOperators.RIGHT_JOIN")]
[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Renamed in F2-10.", Scope = "member", Target = "~F:Buildix.Models.Enums.SqlOperators.JoinOperators.FULL_JOIN")]
[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Renamed in F2-10.", Scope = "member", Target = "~F:Buildix.Models.Enums.SqlOperators.JoinOperators.CROSS_JOIN")]
[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Renamed in F2-10.", Scope = "member", Target = "~F:Buildix.Models.Enums.SqlOperators.JoinOperators.SELF_JOIN")]
[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Renamed in F2-10.", Scope = "member", Target = "~F:Buildix.Models.Enums.SqlOperators.NullOperators.IS_NULL")]
[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Renamed in F2-10.", Scope = "member", Target = "~F:Buildix.Models.Enums.SqlOperators.NullOperators.IS_NOT_NULL")]
[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Renamed in F2-10.", Scope = "member", Target = "~F:Buildix.Models.Enums.SqlOperators.RangeOperators.NOT_BETWEEN")]
[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Renamed in F2-10.", Scope = "member", Target = "~F:Buildix.Models.Enums.SqlOperators.SetOperators.UNION_ALL")]

// CA1716: the parameters named "operator" (a C# keyword, written @operator) and "end" (a
// Visual Basic keyword) on IQueryBuilder. Each entry covers the parameters of one method.

[assembly: SuppressMessage("Naming", "CA1716:Identifiers should not match keywords", Justification = "Renamed in F2-10.", Scope = "member", Target = "~M:Buildix.Interfaces.Builders.IQueryBuilder.FilterBy(System.String,System.String,System.String)")]
[assembly: SuppressMessage("Naming", "CA1716:Identifiers should not match keywords", Justification = "Renamed in F2-10.", Scope = "member", Target = "~M:Buildix.Interfaces.Builders.IQueryBuilder.FilterBy(System.String,Buildix.Models.Enums.SqlOperators.ComparisonOperators,System.String)")]
[assembly: SuppressMessage("Naming", "CA1716:Identifiers should not match keywords", Justification = "Renamed in F2-10.", Scope = "member", Target = "~M:Buildix.Interfaces.Builders.IQueryBuilder.FilterBy(System.String,Buildix.Models.Enums.SqlOperators.InclusionOperators,System.Collections.Generic.IEnumerable{System.String})")]
[assembly: SuppressMessage("Naming", "CA1716:Identifiers should not match keywords", Justification = "Renamed in F2-10.", Scope = "member", Target = "~M:Buildix.Interfaces.Builders.IQueryBuilder.FilterBy(System.String,Buildix.Models.Enums.SqlOperators.NullOperators)")]
[assembly: SuppressMessage("Naming", "CA1716:Identifiers should not match keywords", Justification = "Renamed in F2-10.", Scope = "member", Target = "~M:Buildix.Interfaces.Builders.IQueryBuilder.FilterBy(System.String,Buildix.Models.Enums.SqlOperators.RangeOperators,System.String,System.String)")]
[assembly: SuppressMessage("Naming", "CA1716:Identifiers should not match keywords", Justification = "Renamed in F2-10.", Scope = "member", Target = "~M:Buildix.Interfaces.Builders.IQueryBuilder.FilterBy(System.String,Buildix.Models.Enums.SqlOperators.StringOperators,System.String)")]
[assembly: SuppressMessage("Naming", "CA1716:Identifiers should not match keywords", Justification = "Renamed in F2-10.", Scope = "member", Target = "~M:Buildix.Interfaces.Builders.IQueryBuilder.OrFilterBy(System.String,System.String,System.String)")]
[assembly: SuppressMessage("Naming", "CA1716:Identifiers should not match keywords", Justification = "Renamed in F2-10.", Scope = "member", Target = "~M:Buildix.Interfaces.Builders.IQueryBuilder.OrFilterBy(System.String,Buildix.Models.Enums.SqlOperators.ComparisonOperators,System.String)")]
[assembly: SuppressMessage("Naming", "CA1716:Identifiers should not match keywords", Justification = "Renamed in F2-10.", Scope = "member", Target = "~M:Buildix.Interfaces.Builders.IQueryBuilder.OrFilterBy(System.String,Buildix.Models.Enums.SqlOperators.InclusionOperators,System.Collections.Generic.IEnumerable{System.String})")]
[assembly: SuppressMessage("Naming", "CA1716:Identifiers should not match keywords", Justification = "Renamed in F2-10.", Scope = "member", Target = "~M:Buildix.Interfaces.Builders.IQueryBuilder.OrFilterBy(System.String,Buildix.Models.Enums.SqlOperators.NullOperators)")]
[assembly: SuppressMessage("Naming", "CA1716:Identifiers should not match keywords", Justification = "Renamed in F2-10.", Scope = "member", Target = "~M:Buildix.Interfaces.Builders.IQueryBuilder.OrFilterBy(System.String,Buildix.Models.Enums.SqlOperators.RangeOperators,System.String,System.String)")]
[assembly: SuppressMessage("Naming", "CA1716:Identifiers should not match keywords", Justification = "Renamed in F2-10.", Scope = "member", Target = "~M:Buildix.Interfaces.Builders.IQueryBuilder.OrFilterBy(System.String,Buildix.Models.Enums.SqlOperators.StringOperators,System.String)")]
