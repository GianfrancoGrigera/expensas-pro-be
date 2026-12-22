using System.Globalization;
using System.Net;

namespace ExpensasPro.Services.Services.Email;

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
    
    public static string BoletasAdministrador(
        string nombreAdministrador,
        string consorcio,
        string periodo,
        string archivoOrigen,
        int cantidadBoletas)
    {
        var nombreAdminSafe = WebUtility.HtmlEncode(nombreAdministrador);
        var consorcioSafe = WebUtility.HtmlEncode(consorcio);
        var periodoSafe = WebUtility.HtmlEncode(periodo);
        var archivoOrigenSafe = WebUtility.HtmlEncode(archivoOrigen);

      return $@"<!DOCTYPE html>
        <html lang=""es"">
        <head>
          <meta charset=""UTF-8"" />
          <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
          <title>Boletas consolidadas - ExpensasPro</title>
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
                      <h2 style=""margin: 0 0 12px; font-size: 20px; font-weight: 600; color: #1e293b;"">Boletas consolidadas disponibles</h2>
                      <p style=""margin: 0 0 20px; font-size: 15px; line-height: 1.6; color: #475569;"">
                        Hola, <strong>{nombreAdminSafe}</strong>. El procesamiento de expensas finalizó correctamente. Adjunto a este correo encontrarás el archivo PDF consolidado con todas las boletas generadas.
                      </p>
                      <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""background-color: #f8fafc; border: 1px solid #e2e8f0; border-radius: 6px; margin-bottom: 24px;"">
                        <tr>
                          <td style=""padding: 18px 20px;"">
                            <p style=""margin: 0 0 10px; font-size: 14px; color: #334155;"">
                              <strong style=""display: inline-block; width: 130px; color: #64748b;"">Consorcio:</strong>
                              <span style=""font-size: 14px; color: #0f172a; font-weight: 600;"">{consorcioSafe}</span>
                            </p>
                            <p style=""margin: 0 0 10px; font-size: 14px; color: #334155;"">
                              <strong style=""display: inline-block; width: 130px; color: #64748b;"">Período:</strong>
                              <span style=""font-family: 'Courier New', monospace; font-size: 14px; color: #0f172a;"">{periodoSafe}</span>
                            </p>
                            <p style=""margin: 0 0 10px; font-size: 14px; color: #334155;"">
                              <strong style=""display: inline-block; width: 130px; color: #64748b;"">Archivo origen:</strong>
                              <span style=""font-family: 'Courier New', monospace; font-size: 13px; color: #0f172a;"">{archivoOrigenSafe}</span>
                            </p>
                            <p style=""margin: 0 0 10px; font-size: 14px; color: #334155;"">
                              <strong style=""display: inline-block; width: 130px; color: #64748b;"">Boletas emitidas:</strong>
                              <span style=""font-size: 14px; color: #0f172a;"">{cantidadBoletas}</span>
                            </p>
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
    
    public static string BoletaUsuario(
        string nombreUsuarioFinal,
        string consorcio,
        string periodo,
        string ubicacion,
        string codigoUnidadFuncional,
        string codigoPago,
        string nombrePdfAdjunto,
        DateTime fechaPrimerVencimiento,
        decimal importePrimerVencimiento,
        DateTime? fechaSegundoVencimiento,
        decimal? importeSegundoVencimiento)
    {
        var cultura = CultureInfo.GetCultureInfo("es-AR");

        var nombreSafe = WebUtility.HtmlEncode(nombreUsuarioFinal);
        var consorcioSafe = WebUtility.HtmlEncode(consorcio);
        var periodoSafe = WebUtility.HtmlEncode(periodo);
        var ubicacionSafe = WebUtility.HtmlEncode(ubicacion);
        var codigoPagoSafe = WebUtility.HtmlEncode(codigoPago);
        var nombrePdfAdjuntoSafe = WebUtility.HtmlEncode(nombrePdfAdjunto);

        var fechaPrimerVtoSafe = fechaPrimerVencimiento.ToString("dd/MM/yyyy", cultura);
        var importePrimerVtoSafe = importePrimerVencimiento.ToString("N2", cultura);

        var segundoVtoHtml = fechaSegundoVencimiento.HasValue && importeSegundoVencimiento.HasValue
            ? $@"<p style=""margin: 0 0 10px; font-size: 14px; color: #334155;"">
                   <strong style=""display: inline-block; width: 140px; color: #64748b;"">2° vencimiento:</strong>
                   <span style=""font-size: 14px; color: #0f172a;"">{fechaSegundoVencimiento.Value.ToString("dd/MM/yyyy", cultura)} — <strong>$ {importeSegundoVencimiento.Value.ToString("N2", cultura)}</strong></span>
                 </p>"
            : string.Empty;

        return $@"<!DOCTYPE html>
            <html lang=""es"">
            <head>
              <meta charset=""UTF-8"" />
              <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
              <title>Expensa período {periodoSafe} - ExpensasPro</title>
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
                            Ya se encuentra disponible tu boleta de expensas correspondiente al período <strong>{periodoSafe}</strong>. A continuación te dejamos el resumen:
                          </p>
                          <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""background-color: #f8fafc; border: 1px solid #e2e8f0; border-radius: 6px; margin-bottom: 24px;"">
                            <tr>
                              <td style=""padding: 18px 20px;"">
                                <p style=""margin: 0 0 10px; font-size: 14px; color: #334155;"">
                                  <strong style=""display: inline-block; width: 140px; color: #64748b;"">Consorcio:</strong>
                                  <span style=""font-size: 14px; color: #0f172a; font-weight: 600;"">{consorcioSafe}</span>
                                </p>
                                <p style=""margin: 0 0 10px; font-size: 14px; color: #334155;"">
                                  <strong style=""display: inline-block; width: 140px; color: #64748b;"">Unidad / Ubicación:</strong>
                                  <span style=""font-size: 14px; color: #0f172a;"">UF {codigoUnidadFuncional} — {ubicacionSafe}</span>
                                </p>
                                <p style=""margin: 0 0 10px; font-size: 14px; color: #334155;"">
                                  <strong style=""display: inline-block; width: 140px; color: #64748b;"">Período:</strong>
                                  <span style=""font-family: 'Courier New', monospace; font-size: 14px; color: #0f172a;"">{periodoSafe}</span>
                                </p>
                                <p style=""margin: 0 0 10px; font-size: 14px; color: #334155;"">
                                  <strong style=""display: inline-block; width: 140px; color: #64748b;"">1° vencimiento:</strong>
                                  <span style=""font-size: 14px; color: #0f172a;"">{fechaPrimerVtoSafe} — <strong>$ {importePrimerVtoSafe}</strong></span>
                                </p>
                                {segundoVtoHtml}
                                <p style=""margin: 0; font-size: 14px; color: #334155;"">
                                  <strong style=""display: inline-block; width: 140px; color: #64748b;"">Código de pago:</strong>
                                  <span style=""font-family: 'Courier New', monospace; font-size: 14px; color: #0f172a; background-color: #e2e8f0; padding: 2px 6px; border-radius: 4px;"">{codigoPagoSafe}</span>
                                </p>
                              </td>
                            </tr>
                          </table>
                          <p style=""margin: 0; padding: 12px 16px; background-color: #eff6ff; border-left: 4px solid #1976d2; border-radius: 4px; font-size: 13px; line-height: 1.5; color: #1e40af;"">
                            <strong>Adjunto:</strong> Encontrarás el detalle completo y los medios de pago habilitados en el archivo <span style=""font-family: 'Courier New', monospace;"">{nombrePdfAdjuntoSafe}</span>.
                          </p>
                        </td>
                      </tr>
                      <tr>
                        <td style=""background-color: #f8fafc; border-top: 1px solid #e2e8f0; padding: 18px 32px; text-align: center;"">
                          <p style=""margin: 0; font-size: 12px; color: #94a3b8; line-height: 1.5;"">
                            Este es un correo automático enviado por <strong>ExpensasPro</strong>.<br />
                            Por favor, no respondas a este mensaje. Ante cualquier consulta, contactá a la administración de tu consorcio.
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
    
    public static string ErroresProcesamientoArchivo(string nombreArchivo, IEnumerable<string> errores)
    {
        var archivoSafe = WebUtility.HtmlEncode(nombreArchivo);
        var listaErrores = errores?.ToList() ?? new List<string>();

        var listaHtml = string.Join("", listaErrores.Select(e =>
            $@"<li style=""margin-bottom: 6px; font-size: 13px; line-height: 1.5; color: #334155;"">{WebUtility.HtmlEncode(e)}</li>"));

        return $@"<!DOCTYPE html>
          <html lang=""es"">
          <head>
            <meta charset=""UTF-8"" />
            <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
            <title>Errores al procesar archivo - ExpensasPro</title>
          </head>
          <body style=""margin: 0; padding: 0; background-color: #f4f6f8; font-family: 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; color: #333333;"">
            <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""background-color: #f4f6f8; padding: 24px 16px;"">
              <tr>
                <td align=""center"">
                  <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""max-width: 560px; background-color: #ffffff; border-radius: 8px; overflow: hidden; box-shadow: 0 2px 8px rgba(0, 0, 0, 0.06);"">
                    <tr>
                      <td style=""background-color: #d32f2f; padding: 18px 24px;"">
                        <h1 style=""margin: 0; color: #ffffff; font-size: 18px; font-weight: 600;"">ExpensasPro · Error de procesamiento</h1>
                      </td>
                    </tr>
                    <tr>
                      <td style=""padding: 24px;"">
                        <p style=""margin: 0 0 16px; font-size: 14px; line-height: 1.6; color: #475569;"">
                          Se detectaron <strong>{listaErrores.Count}</strong> error(es) al procesar el archivo
                          <span style=""font-family: 'Courier New', monospace; font-size: 13px; color: #0f172a; background-color: #e2e8f0; padding: 2px 6px; border-radius: 4px;"">{archivoSafe}</span>:
                        </p>
                        <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""background-color: #fef2f2; border-left: 4px solid #d32f2f; border-radius: 4px;"">
                          <tr>
                            <td style=""padding: 14px 18px;"">
                              <ul style=""margin: 0; padding-left: 18px;"">
                                {listaHtml}
                              </ul>
                            </td>
                          </tr>
                        </table>
                      </td>
                    </tr>
                    <tr>
                      <td style=""background-color: #f8fafc; border-top: 1px solid #e2e8f0; padding: 14px 24px; text-align: center;"">
                        <p style=""margin: 0; font-size: 12px; color: #94a3b8;"">
                          Notificación interna automática · <strong>ExpensasPro</strong>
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