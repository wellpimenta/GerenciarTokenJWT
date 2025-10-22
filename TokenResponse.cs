using System;

namespace TokenControle
{
    public class TokenResponse
    {
        public string Token { get; set; }
        public DateTime DataGeracao { get; set; }
        public DateTime HoraInicio { get; set; }
        public DateTime HoraFinal { get; set; }
        public bool IsValido { get; set; }
        public string Mensagem { get; set; }

        public TokenResponse()
        {
            DataGeracao = DateTime.Now;
        }

        public TokenResponse(string token, DateTime inicio, DateTime final)
        {
            Token = token;
            DataGeracao = DateTime.Now;
            HoraInicio = inicio;
            HoraFinal = final;
            IsValido = true;
        }
    }
}
