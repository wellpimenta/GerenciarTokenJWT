using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TokenControle
{
    using System.Timers;

    public class TokenBackgroundService
    {
        private readonly System.Timers.Timer _timer;

        public TokenBackgroundService()
        {
            _timer = new System.Timers.Timer(60000); // Verifica a cada 1 minuto
            _timer.Elapsed += VerificarToken;
            _timer.AutoReset = true;
            _timer.Start();
        }

        private void VerificarToken(object sender, ElapsedEventArgs e)
        {
            var tokenManager = JwtTokenManager.Instance;

            if (tokenManager.TokenExpirado())
            {
                Console.WriteLine("Token expirado, gerando novo token...");
                tokenManager.GerarNovoToken();
            }
            else
            {
                var tempoRestante = tokenManager.TempoRestante();
                if (tempoRestante.TotalMinutes < 5) // Aviso quando faltar 5 minutos
                {
                    Console.WriteLine($"ATENÇÃO: Token expira em {tempoRestante:mm\\:ss} minutos");
                }
            }
        }

        public void Stop()
        {
            _timer.Stop();
            _timer.Dispose();
        }
    }
}
