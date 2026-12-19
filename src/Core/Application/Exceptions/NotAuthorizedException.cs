using Domain.Abstractions;
using Microsoft.AspNetCore.Http;

namespace Application.Exceptions;

public class NotAuthorizedException(string code, params object[] args) : LocalizedHttpException(code, StatusCodes.Status401Unauthorized, args);
