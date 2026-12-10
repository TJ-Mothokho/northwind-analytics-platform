using System.Data;

namespace NorthWind.Application.Interfaces;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
