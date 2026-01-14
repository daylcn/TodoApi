namespace TodoApi.Application.Common;

public static class QueryConstants
{
    public static class StatusFilters
    {
        public const string Completed = "completed";
        public const string Pending = "pending";
    }

    public static class OrderByFields
    {
        public const string DueDate = "dueDate";
        public const string Priority = "priority";
        public const string CreatedAt = "createdAt";
    }

    public static class SortDirections
    {
        public const string Asc = "asc";
        public const string Desc = "desc";
    }
}
