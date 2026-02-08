
using ExceptionHandling.Domain.Exception;
using System.Net;

namespace ExceptionHandling.Api
{
    //https://youtu.be/Cy53ENszjWo?si=IM_1VBSGB3rZkjum
    public class ExceptionHandlingMiddleware : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
			try
			{
				await next(context);
			}
			catch (DomainNotFoundException ex)
			{
				context.Response.StatusCode = (int) HttpStatusCode.NotFound;
				await context.Response.WriteAsync(ex.Message);
			}
            catch (DomainValidationException ex)
            {
                context.Response.StatusCode = (int) HttpStatusCode.BadRequest;
                await context.Response.WriteAsync(ex.Message);
            }
            catch (Exception ex)
			{
				context.Response.StatusCode = (int) HttpStatusCode.InternalServerError;
				await context.Response.WriteAsync($"Exception {ex.Message}");
			}
        }
    }
}
