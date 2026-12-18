namespace Prisma.Domain.Entities.QuizAggregate;

public sealed class WrittenQuestion : Question
{
    public string? Answer { get; set; }
}
