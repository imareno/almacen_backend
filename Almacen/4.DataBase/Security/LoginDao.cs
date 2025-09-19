using Api._2.Common.Models.Security;
using Api._4.DataBase;


namespace Almacen._4.DataBase.Security
{
    public class LoginDao : EntityDao<Login>
    {
        public LoginDao(DataBaseContext dbContext) : base(dbContext)
        {
        }
    }
}
