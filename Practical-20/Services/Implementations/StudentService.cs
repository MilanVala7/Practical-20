namespace Practical_20.Services.Implementations;

public class StudentService : IStudentService
{
    private readonly IUnitOfWork _unitOfWork;

    public StudentService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<StudentResponseDTO>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var students = await _unitOfWork.Students.GetAllAsync(cancellationToken);
        return students.Select(MapToResponse).ToList();
    }

    public async Task<StudentResponseDTO?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var student = await _unitOfWork.Students.GetByIdAsync(id, cancellationToken);
        return student is null ? null : MapToResponse(student);
    }

    public async Task<StudentResponseDTO> CreateAsync(StudentCreateDTO dto, CancellationToken cancellationToken = default)
    {
        var student = new Student
        {
            Name = dto.Name,
            Age = dto.Age,
            Email = dto.Email,
            Course = dto.Course
        };

        await _unitOfWork.Students.AddAsync(student, cancellationToken);
        await _unitOfWork.SaveAsync(cancellationToken);

        return MapToResponse(student);
    }

    public async Task<bool> UpdateAsync(int id, StudentUpdateDTO dto, CancellationToken cancellationToken = default)
    {
        var student = await _unitOfWork.Students.GetByIdAsync(id, cancellationToken);

        if (student is null)
        {
            return false;
        }

        student.Name = dto.Name;
        student.Age = dto.Age;
        student.Email = dto.Email;
        student.Course = dto.Course;

        _unitOfWork.Students.Update(student);
        await _unitOfWork.SaveAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var student = await _unitOfWork.Students.GetByIdAsync(id, cancellationToken);

        if (student is null)
        {
            return false;
        }

        _unitOfWork.Students.Remove(student);
        await _unitOfWork.SaveAsync(cancellationToken);

        return true;
    }

    private static StudentResponseDTO MapToResponse(Student student)
    {
        return new StudentResponseDTO
        {
            Id = student.Id,
            Name = student.Name,
            Age = student.Age,
            Email = student.Email,
            Course = student.Course,
            CreatedAt = student.CreatedAt,
            UpdatedAt = student.UpdatedAt
        };
    }
}
