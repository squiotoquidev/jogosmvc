using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace JogosMVC.Filter
{

    public class SessaoObrigatoriaAttribute : ActionFilterAttribute
    {
        //verifica se há usuário autenticado na session
        // caso não há, direcionado a tela de login
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var usuarioId = context.HttpContext.Session.GetInt32("UsuarioId");

            if (usuarioId == null)
            {
                context.Result = new RedirectToActionResult("Login", "Conta", null);
            }
            base.OnActionExecuting(context);
        }

    }

}
