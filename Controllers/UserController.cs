using ASP_421.Models.User;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Linq;

namespace ASP_421.Controllers
{
    public class UserController : Controller
    {
        const String RegisterKey = "RegisterFormModel";

        public IActionResult SignUp()
        {
            UserSignupViewModel viewModel = new();
            
            if(HttpContext.Session.Keys.Contains(RegisterKey))
            {
                UserSignupFormModel formModel =
                    JsonSerializer.Deserialize<UserSignupFormModel>(
                        HttpContext.Session.GetString(RegisterKey)!)!;

                viewModel.FormModel = formModel;
                viewModel.ValidationErrors = ValidateSignupForm(formModel);

                HttpContext.Session.Remove(RegisterKey);
            }
            return View(viewModel);
        }

        [HttpPost]
        public RedirectToActionResult Register(UserSignupFormModel formModel)
        {
            HttpContext.Session.SetString(
                RegisterKey,
                JsonSerializer.Serialize(formModel));

            return RedirectToAction(nameof(SignUp));
        }

        private Dictionary<String, String> ValidateSignupForm(UserSignupFormModel formModel)
        {
            Dictionary<String, String> res = new();

            // Валідація імені
            if (String.IsNullOrEmpty(formModel.Name))
            {
                res[nameof(formModel.Name)] = "Ім'я не може бути порожнім";
            }
            else if (!char.IsUpper(formModel.Name[0]))
            {
                res[nameof(formModel.Name)] = "Ім'я повинно починатися з великої літери";
            }
            else if (!formModel.Name.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            {
                res[nameof(formModel.Name)] = "Ім'я може містити тільки літери та пробіли";
            }

            // Валідація Email
            if (String.IsNullOrEmpty(formModel.Email))
            {
                res[nameof(formModel.Email)] = "E-mail не може бути порожнім";
            }
            else if (!IsValidEmail(formModel.Email))
            {
                res[nameof(formModel.Email)] = "Введіть правильний формат E-mail";
            }

            // Валідація логіну
            if (formModel.Login?.Contains(':') ?? false)
            {
                res[nameof(formModel.Login)] = "У логіні не допускається ':' (двокрапка)";
            }

            // Валідація паролю
            if (String.IsNullOrEmpty(formModel.Password))
            {
                res[nameof(formModel.Password)] = "Пароль не може бути порожнім";
            }
            else if (formModel.Password.Length < 8)
            {
                res[nameof(formModel.Password)] = "Пароль повинен містити мінімум 8 символів";
            }
            else if (!formModel.Password.Any(char.IsUpper))
            {
                res[nameof(formModel.Password)] = "Пароль повинен містити хоча б одну велику літеру";
            }
            else if (!formModel.Password.Any(char.IsDigit))
            {
                res[nameof(formModel.Password)] = "Пароль повинен містити хоча б одну цифру";
            }

            // Валідація повтору паролю
            if (formModel.Password != formModel.Repeat)
            {
                res[nameof(formModel.Repeat)] = "Паролі не збігаються";
            }

            return res;
        }

        // Допоміжний метод для валідації Email
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    
    }
}
/*  Browser           НЕПРАВИЛЬНО               Server
 * POST name=User ----------------------------->  
 *     <---------------------------------------- HTML
 *  Оновити: POST name=User -------------------> ?Conflict - повторні дані
 */

/*  Browser             ПРАВИЛЬНО               Server
 * POST /Register name=User -------------------> Зберігає дані (у сесії)
 *     <------------------302------------------- Redirect /SignUp
 * GET /SignUp  -------------------------------> Відновлює та оброблює дані 
 *     <------------------200------------------- HTML
 * Оновити: GET /SignUp -----------------------> Немає конфлікту    
 */
/* Д.З. Реалізувати повну валідацію даних форми реєстрації користувача:
 * - правильність імені (починається з великої літери, не містить спецзнаки тощо)
 * - правильність E-mail
 * - вимогу до паролю (довжина, склад)
 * Вивести відповідні повідмолення на формі
 */