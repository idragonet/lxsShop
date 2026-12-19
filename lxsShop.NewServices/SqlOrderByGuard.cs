using System;
using System.Collections.Generic;
using System.Linq;

namespace lxsShop.NewServices
{
    /// <summary>
    /// Validates dynamic ORDER BY clauses against an explicit column whitelist to prevent SQL injection.
    /// </summary>
    public static class SqlOrderByGuard
    {
        public static string BuildOrderBy(string field, string defaultDirection, IReadOnlyDictionary<string, string> allowedColumns)
        {
            if (string.IsNullOrWhiteSpace(field) || allowedColumns == null || allowedColumns.Count == 0)
            {
                return string.Empty;
            }

            var safeDirection = NormalizeDirection(defaultDirection);
            var clauses = field.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var validated = new List<string>(clauses.Length);

            foreach (var clause in clauses)
            {
                var parts = clause.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                if (parts.Length == 0 || parts.Length > 2)
                {
                    return string.Empty;
                }

                if (!allowedColumns.TryGetValue(parts[0], out var mappedColumn))
                {
                    return string.Empty;
                }

                var dir = parts.Length == 2
                    ? NormalizeDirectionOrEmpty(parts[1])
                    : (clauses.Length == 1 ? safeDirection : string.Empty);

                if (parts.Length == 2 && string.IsNullOrEmpty(dir))
                {
                    return string.Empty;
                }

                validated.Add(string.IsNullOrEmpty(dir) ? mappedColumn : $"{mappedColumn} {dir}");
            }

            return string.Join(", ", validated);
        }

        private static string NormalizeDirection(string direction)
        {
            var normalized = NormalizeDirectionOrEmpty(direction);
            return string.IsNullOrEmpty(normalized) ? "ASC" : normalized;
        }

        private static string NormalizeDirectionOrEmpty(string direction)
        {
            if (string.Equals(direction, "ASC", StringComparison.OrdinalIgnoreCase))
            {
                return "ASC";
            }

            if (string.Equals(direction, "DESC", StringComparison.OrdinalIgnoreCase))
            {
                return "DESC";
            }

            return string.Empty;
        }
    }
}
