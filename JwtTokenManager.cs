using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Mail;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace TokenControle
{
    public class JwtTokenManager
    {
        private static JwtTokenManager _instance;
        private static readonly object _lock = new object();
        private TokenResponse _currentToken;

        // Configurações (em produção, use appsettings.json)
        private readonly string _secretKey = "sua_chave_secreta_super_segura_aqui_2024";
        private readonly string _issuer = "SeuSistema";
        private readonly string _audience = "SeusUsuarios";
        private readonly TimeSpan _tokenValidity = TimeSpan.FromHours(2);

        public static JwtTokenManager Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new JwtTokenManager();
                    }
                    return _instance;
                }
            }
        }

        private JwtTokenManager()
        {
            GerarNovoToken();
        }

        public TokenResponse GerarNovoToken()
        {
            try
            {
                var dataAtual = DateTime.Now;
                var dataExpiracao = dataAtual.Add(_tokenValidity);

                var claims = new[]
                {
                new Claim(JwtRegisteredClaimNames.Sub, "sistema"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, new DateTimeOffset(dataAtual).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
            };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: _issuer,
                    audience: _audience,
                    claims: claims,
                    notBefore: dataAtual,
                    expires: dataExpiracao,
                    signingCredentials: creds
                );

                var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

                _currentToken = new TokenResponse(tokenString, dataAtual, dataExpiracao);

                Console.WriteLine($"Novo token gerado: {dataAtual:dd/MM/yyyy HH:mm:ss} - Expira: {dataExpiracao:dd/MM/yyyy HH:mm:ss}");

                return _currentToken;
            }
            catch (Exception ex)
            {
                return new TokenResponse
                {
                    IsValido = false,
                    Mensagem = $"Erro ao gerar token: {ex.Message}"
                };
            }
        }

        public TokenResponse ObterTokenAtual()
        {
            if (_currentToken == null || TokenExpirado())
            {
                return GerarNovoToken();
            }

            return _currentToken;
        }

        public bool TokenExpirado()
        {
            if (_currentToken == null)
                return true;

            return DateTime.Now >= _currentToken.HoraFinal;
        }

        public TimeSpan TempoRestante()
        {
            if (_currentToken == null || TokenExpirado())
                return TimeSpan.Zero;

            return _currentToken.HoraFinal - DateTime.Now;
        }

        public bool ValidarToken(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(_secretKey);

                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = _issuer,
                    ValidateAudience = true,
                    ValidAudience = _audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> EnviarTokenPorEmail(string emailDestinatario, string assunto = "Seu Token de Acesso")
        {
            try
            {
                var tokenResponse = ObterTokenAtual();

                if (!tokenResponse.IsValido)
                {
                    Console.WriteLine("Token inválido, não foi possível enviar por e-mail");
                    return false;
                }

                using (var smtpClient = new SmtpClient("smtp.seuprovedor.com", 587))
                {
                    smtpClient.Credentials = new NetworkCredential("seuemail@dominio.com", "sua_senha");
                    smtpClient.EnableSsl = true;

                    var mensagem = new MailMessage
                    {
                        From = new MailAddress("noreply@seusistema.com"),
                        Subject = assunto,
                        Body = CriarCorpoEmail(tokenResponse),
                        IsBodyHtml = true
                    };
                    mensagem.To.Add(emailDestinatario);

                    await smtpClient.SendMailAsync(mensagem);
                }

                Console.WriteLine($"Token enviado com sucesso para: {emailDestinatario}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao enviar token por e-mail: {ex.Message}");
                return false;
            }
        }

        private string CriarCorpoEmail(TokenResponse token)
        {
            return $@"
            <html>
            <head>
                <style>
                    body {{ font-family: Arial, sans-serif; }}
                    .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                    .header {{ background-color: #007cba; color: white; padding: 10px; text-align: center; }}
                    .content {{ padding: 20px; background-color: #f9f9f9; }}
                    .token {{ background-color: #eee; padding: 10px; margin: 10px 0; font-family: monospace; word-break: break-all; }}
                    .info {{ margin: 10px 0; }}
                </style>
            </head>
            <body>
                <div class='container'>
                    <div class='header'>
                        <h2>Token de Acesso - Seu Sistema</h2>
                    </div>
                    <div class='content'>
                        <p>Prezado usuário,</p>
                        <p>Segue seu token de acesso gerado em {token.DataGeracao:dd/MM/yyyy às HH:mm:ss}:</p>
                        
                        <div class='token'>{token.Token}</div>
                        
                        <div class='info'>
                            <strong>Data de Geração:</strong> {token.DataGeracao:dd/MM/yyyy HH:mm:ss}<br>
                            <strong>Válido de:</strong> {token.HoraInicio:dd/MM/yyyy HH:mm:ss}<br>
                            <strong>Válido até:</strong> {token.HoraFinal:dd/MM/yyyy HH:mm:ss}<br>
                            <strong>Tempo restante:</strong> {TempoRestante():hh\\:mm\\:ss}
                        </div>
                        
                        <p><strong>Atenção:</strong> Este token expirará automaticamente após 2 horas.</p>
                        <p>Caso necessário, solicite um novo token.</p>
                    </div>
                </div>
            </body>
            </html>";
        }
    }
}
