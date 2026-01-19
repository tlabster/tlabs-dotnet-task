namespace TestApp.Server.Controllers;

public class PagedResult<T>
{
    public IList<T> Items { get; set; }
    public int Total { get; set; }
}