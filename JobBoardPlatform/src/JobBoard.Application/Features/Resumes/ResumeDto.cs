namespace JobBoard.Application.Features.Resumes;

public sealed class ResumeDto
{
    public int Id { get; set; }

    public string FileName { get; set; } = null!;

    public DateTime UploadedAt { get; set; }
}
