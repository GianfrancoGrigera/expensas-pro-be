using System.Net;

namespace ExpensasPro.Api.Services.Email;

public class EmailTemplates
{
    public static string Bienvenida(string nombre, string email, string passwordTemporal, string loginUrl)
    {
        var nombreSafe = WebUtility.HtmlEncode(nombre);
        var emailSafe = WebUtility.HtmlEncode(email);
        var passwordSafe = WebUtility.HtmlEncode(passwordTemporal);
        var urlSafe = WebUtility.HtmlEncode(loginUrl);

        return $@"
          <!DOCTYPE html>
          <html lang=""es"">
          <head>
            <meta charset=""UTF-8"" />
            <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
            <title>Bienvenido a ExpensasPro</title>
          </head>
          <body style=""margin: 0; padding: 0; background-color: #f4f6f8; font-family: 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; color: #333333;"">
            <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""background-color: #f4f6f8; padding: 32px 16px;"">
              <tr>
                <td align=""center"">
                  <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""max-width: 560px; background-color: #ffffff; border-radius: 8px; overflow: hidden; box-shadow: 0 2px 8px rgba(0, 0, 0, 0.06);"">
                    <tr>
                      <td style=""background-color: #1976d2; padding: 28px 32px; text-align: center;"">
                        <h1 style=""margin: 0; color: #ffffff; font-size: 24px; font-weight: 600;"">ExpensasPro</h1>
                        <p style=""margin: 6px 0 0; color: #e3f2fd; font-size: 14px;"">Gestión de consorcios y expensas</p>
                      </td>
                    </tr>
                    <tr>
                      <td style=""padding: 32px;"">
                        <h2 style=""margin: 0 0 12px; font-size: 20px; font-weight: 600; color: #1e293b;"">¡Bienvenido/a, {nombreSafe}!</h2>
                        <p style=""margin: 0 0 20px; font-size: 15px; line-height: 1.6; color: #475569;"">
                          Tu cuenta en <strong>ExpensasPro</strong> fue creada correctamente. A continuación te dejamos tus credenciales para ingresar al sistema:
                        </p>
                        <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""background-color: #f8fafc; border: 1px solid #e2e8f0; border-radius: 6px; margin-bottom: 24px;"">
                          <tr>
                            <td style=""padding: 18px 20px;"">
                              <p style=""margin: 0 0 10px; font-size: 14px; color: #334155;"">
                                <strong style=""display: inline-block; width: 100px; color: #64748b;"">Usuario:</strong>
                                <span style=""font-family: 'Courier New', monospace; font-size: 14px; color: #0f172a;"">{emailSafe}</span>
                              </p>
                              <p style=""margin: 0; font-size: 14px; color: #334155;"">
                                <strong style=""display: inline-block; width: 100px; color: #64748b;"">Contraseña:</strong>
                                <span style=""font-family: 'Courier New', monospace; font-size: 14px; color: #0f172a; background-color: #e2e8f0; padding: 2px 6px; border-radius: 4px;"">{passwordSafe}</span>
                              </p>
                            </td>
                          </tr>
                        </table>
                        <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""margin-bottom: 24px;"">
                          <tr>
                            <td align=""center"">
                              <a href=""{urlSafe}"" target=""_blank"" style=""display: inline-block; background-color: #1976d2; color: #ffffff; text-decoration: none; font-size: 15px; font-weight: 600; padding: 12px 28px; border-radius: 6px;"">
                                Ingresar a ExpensasPro
                              </a>
                            </td>
                          </tr>
                        </table>
                      </td>
                    </tr>
                    <tr>
                      <td style=""background-color: #f8fafc; border-top: 1px solid #e2e8f0; padding: 18px 32px; text-align: center;"">
                        <p style=""margin: 0; font-size: 12px; color: #94a3b8; line-height: 1.5;"">
                          Este es un correo automático enviado por <strong>ExpensasPro</strong>.<br />
                          Por favor, no respondas a este mensaje.
                        </p>
                      </td>
                    </tr>
                  </table>
                </td>
              </tr>
            </table>
          </body>
          </html>";
    }
    
    public static string RecuperarPassword(string usuario, string nombreCompleto, string passwordGenerada)
    {
        var usuarioSafe = WebUtility.HtmlEncode(usuario);
        var nombreSafe = WebUtility.HtmlEncode(nombreCompleto);
        var passwordSafe = WebUtility.HtmlEncode(passwordGenerada);

        return $@"<!DOCTYPE html>
          <html lang=""es"">
          <head>
            <meta charset=""UTF-8"" />
            <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
            <title>Recuperación de contraseña - ExpensasPro</title>
          </head>
          <body style=""margin: 0; padding: 0; background-color: #f4f6f8; font-family: 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; color: #333333;"">
            <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""background-color: #f4f6f8; padding: 32px 16px;"">
              <tr>
                <td align=""center"">
                  <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""max-width: 560px; background-color: #ffffff; border-radius: 8px; overflow: hidden; box-shadow: 0 2px 8px rgba(0, 0, 0, 0.06);"">
                    <tr>
                      <td style=""background-color: #1976d2; padding: 28px 32px; text-align: center;"">
                        <h1 style=""margin: 0; color: #ffffff; font-size: 24px; font-weight: 600;"">ExpensasPro</h1>
                        <p style=""margin: 6px 0 0; color: #e3f2fd; font-size: 14px;"">Gestión de consorcios y expensas</p>
                      </td>
                    </tr>
                    <tr>
                      <td style=""padding: 32px;"">
                        <h2 style=""margin: 0 0 12px; font-size: 20px; font-weight: 600; color: #1e293b;"">Hola, {nombreSafe}</h2>
                        <p style=""margin: 0 0 20px; font-size: 15px; line-height: 1.6; color: #475569;"">
                          Recibimos una solicitud para recuperar el acceso a tu cuenta en <strong>ExpensasPro</strong>. A continuación te dejamos una contraseña provisoria para ingresar al sistema:
                        </p>
                        <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""background-color: #f8fafc; border: 1px solid #e2e8f0; border-radius: 6px; margin-bottom: 24px;"">
                          <tr>
                            <td style=""padding: 18px 20px;"">
                              <p style=""margin: 0 0 10px; font-size: 14px; color: #334155;"">
                                <strong style=""display: inline-block; width: 140px; color: #64748b;"">Usuario:</strong>
                                <span style=""font-family: 'Courier New', monospace; font-size: 14px; color: #0f172a;"">{usuarioSafe}</span>
                              </p>
                              <p style=""margin: 0; font-size: 14px; color: #334155;"">
                                <strong style=""display: inline-block; width: 140px; color: #64748b;"">Clave provisoria:</strong>
                                <span style=""font-family: 'Courier New', monospace; font-size: 14px; color: #0f172a; background-color: #e2e8f0; padding: 2px 6px; border-radius: 4px;"">{passwordSafe}</span>
                              </p>
                            </td>
                          </tr>
                        </table>
                        <p style=""margin: 0; padding: 12px 16px; background-color: #fff8e1; border-left: 4px solid #ffb300; border-radius: 4px; font-size: 13px; line-height: 1.5; color: #5d4037;"">
                          <strong>Importante:</strong> Una vez que inicies sesión, te recomendamos modificar esta contraseña provisoria desde la sección <em>Cambiar contraseña</em>. Si no solicitaste este cambio, comunicate con el administrador del sistema.
                        </p>
                      </td>
                    </tr>
                    <tr>
                      <td style=""background-color: #f8fafc; border-top: 1px solid #e2e8f0; padding: 18px 32px; text-align: center;"">
                        <p style=""margin: 0; font-size: 12px; color: #94a3b8; line-height: 1.5;"">
                          Este es un correo automático enviado por <strong>ExpensasPro</strong>.<br />
                          Por favor, no respondas a este mensaje.
                        </p>
                      </td>
                    </tr>
                  </table>
                </td>
              </tr>
            </table>
          </body>
          </html>";
    }
}