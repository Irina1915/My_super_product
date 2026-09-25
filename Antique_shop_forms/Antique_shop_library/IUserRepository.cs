using Antique_shop_library;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Antique_shop_library
{
    /// <summary>
    /// Интерфейс для абстрагирования доступа к базе данных пользователя.
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>
        /// Поиск и получение объекта пользователя по его уникальному логину.
        /// </summary>
        User FindByLogin(string login);
    }
}