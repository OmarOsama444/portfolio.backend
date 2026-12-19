using Domain.Abstractions;
using Microsoft.AspNetCore.Http;

namespace Application.Exceptions;

public class ForbiddenException(string code, params object[] args) : LocalizedHttpException(code, StatusCodes.Status403Forbidden, args);
