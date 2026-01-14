namespace TodoApi.Application.Queries;

public class TaskQuery
{
    public string Status { get; set; } = "all";
    public int? Priority { get; set; }
    public string OrderBy { get; set; } = "createdAt";
    public string Direction { get; set; } = "desc";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
