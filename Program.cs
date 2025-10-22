using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TokenControle
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Iniciar serviço em background
            var tokenService = new TokenBackgroundService();

            // Obter instância do gerenciador
            var tokenManager = JwtTokenManager.Instance;

            // Obter token atual (gera novo se necessário)
            var token = tokenManager.ObterTokenAtual();

            Console.WriteLine($"Token: {token.Token}");
            Console.WriteLine($"Válido até: {token.HoraFinal:dd/MM/yyyy HH:mm:ss}");

            // Enviar token por e-mail
            bool enviado = await tokenManager.EnviarTokenPorEmail(
                "usuario@empresa.com",
                "Seu Token de Acesso - Sistema"
            );

            if (enviado)
            {
                Console.WriteLine("Token enviado com sucesso!");
            }

            // Manter aplicação rodando
            Console.WriteLine("Pressione qualquer tecla para sair...");
            Console.ReadKey();

            tokenService.Stop();
        }
    }
}
