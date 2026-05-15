using ProjetoWeb1.Models;

namespace ProjetoWeb1.Interfaces
{
    public interface IusuarioRepositorios
    {
        /*
         Interface funciona como um contrato define
        o que uma classe deve fazer e quais metodos e
        propiedades terá, mas não diz como deve fazer
        */

        LoginViewModel Validar(string email, string senha);
    }
}
