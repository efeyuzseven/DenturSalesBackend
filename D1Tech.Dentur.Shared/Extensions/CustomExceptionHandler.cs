using D1Tech.Dentur.Shared.DTOs;
using D1Tech.Dentur.Shared.Exceptions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mime;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace D1Tech.Dentur.Shared.Extensions
{
    public static class CustomExceptionHandler
    {
        public static void UseCustomException(this IApplicationBuilder app, ILoggerFactory loggerFactory)
        {
            app.UseExceptionHandler(conf =>
            {
                conf.Run(async context =>
                {
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    context.Response.ContentType = MediaTypeNames.Application.Json;

                    var errorFeature = context.Features.Get<IExceptionHandlerFeature>();

                    if (errorFeature != null)
                    {
                        var logger = loggerFactory.CreateLogger(errorFeature.Error.Source);

                        var ex = errorFeature.Error;
                        logger.LogCritical(ex, "Beklenemdik bir hatalı ile kaşılaşıldı");


                        ErrorDto errorDto = null;

                        if (ex is CustomException)
                        {
                            errorDto = new ErrorDto(ex.Message, true);
                        }

                        else if (ex is NotFoundException)
                        {
                            if (!String.IsNullOrEmpty(ex.Message))
                                errorDto = new ErrorDto(ex.Message, true);
                            else
                                errorDto = new ErrorDto("Aradığınız kayda ulaşılamamıştır.", true);

                            context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                        }

                        else if(ex is UniqueConstraintException || ex is ExistsRecordException)
                        {
                            errorDto = new ErrorDto(ex.Message, true);
                            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        }

                        else if (ex is NotAuthorizedException)
                        {
                            errorDto = new ErrorDto("Bu işlemi yapmaya yetkiniz bulunmamaktadır.", true);
                            context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                        }

                        else
                        {
                            errorDto = new ErrorDto(ex.Message, false);
                            if (ex.InnerException != null)
                            {
                                var message = $"Inner Exception: {ex.InnerException}";
                                errorDto.Errors.Add(message);
                                logger.LogInformation(ex.InnerException, message);

                            }
                        }
                        var response = Response<NoDataDto>.Fail(errorDto, context.Response.StatusCode);

                        await context.Response.WriteAsJsonAsync(response);
                    }

                });
            });
        }
    }
}
