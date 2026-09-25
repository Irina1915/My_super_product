using System.Text;

namespace Antique_shop_library
{
    /// <summary>
    /// Перечисление ролей пользователей системы.
    /// </summary>
    public enum Role
    {
        Admin,
        Employee,
        Guest
    }

    /// <summary>
    /// Модель пользователя (сотрудника) системы.
    /// </summary>
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        /// <summary>
        /// Возвращает логин пользователя.
        /// </summary>
        public string GetLogin()
        {
            return Login;
        }

        /// <summary>
        /// Возвращает роль пользователя.
        /// </summary>
        public string GetRole()
        {
            return Role;
        }

        /// <summary>
        /// Сравнивает переданный пароль с паролем учётной записи.
        /// </summary>
        public bool CheckPassword(string password)
        {
            if (Password == password)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    /// <summary>
    /// Вспомогательный класс для работы с ролями.
    /// </summary>
    public static class RoleHelper
    {
        /// <summary>
        /// Преобразует строку в значение перечисления Role.
        /// </summary>
        public static Role Parse(string role)
        {
            if (role == null)
            {
                return Role.Guest;
            }

            string lowerRole = role.Trim().ToLower();

            if (lowerRole == "admin")
            {
                return Role.Admin;
            }
            else if (lowerRole == "employee")
            {
                return Role.Employee;
            }
            else if (lowerRole == "guest")
            {
                return Role.Guest;
            }
            else
            {
                return Role.Guest;
            }
        }

        /// <summary>
        /// Возвращает читаемое название роли на русском языке.
        /// </summary>
        public static string ToDisplayString(Role role)
        {
            if (role == Role.Admin)
            {
                return "Администратор";
            }
            else if (role == Role.Employee)
            {
                return "Сотрудник";
            }
            else if (role == Role.Guest)
            {
                return "Гость";
            }
            else
            {
                return "Неизвестно";
            }
        }
    }
}