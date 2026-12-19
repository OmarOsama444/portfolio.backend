using Domain.Abstractions;
using Microsoft.AspNetCore.Http;

namespace Application.Exceptions;

public class BadRequestException(string code, params object[] args) : LocalizedHttpException(code, StatusCodes.Status400BadRequest, args);
