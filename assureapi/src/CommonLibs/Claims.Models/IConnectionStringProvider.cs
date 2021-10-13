namespace Claims.Models
{
    public interface IConnectionStringProvider
    {
        ConnectionStrings GetConnectionStrings();
    }
}