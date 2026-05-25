namespace Practical_20.Services.Interfaces;

public interface IStudentService
{
    Task<IReadOnlyList<StudentResponseDTO>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<StudentResponseDTO?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<StudentResponseDTO> CreateAsync(StudentCreateDTO dto, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(int id, StudentUpdateDTO dto, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
