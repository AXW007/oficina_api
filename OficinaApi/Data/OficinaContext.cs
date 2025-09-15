using System.Data;

namespace OficinaApi.Data;

public class OficinaContext
{
    public delegate Task<IDbConnection> GetConnection();
}
