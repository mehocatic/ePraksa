using ePraksa.Application.Modules.StudentProfile.Dtos;
using MediatR;

namespace ePraksa.Application.Modules.StudentProfile.Commands.UploadCv;

public sealed record UploadStudentCvCommand(
    Stream FileStream,
    string FileName,
    long ContentLength
) : IRequest<StudentProfileDto>;
