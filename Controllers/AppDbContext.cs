
public class AppDbContext
{
    public object Products { get; internal set; }

    internal async Task SaveChangesAsync()
    {
        throw new NotImplementedException();
    }
}