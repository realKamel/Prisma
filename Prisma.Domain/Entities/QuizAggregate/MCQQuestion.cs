namespace Prisma.Domain.Entities.QuizAggregate;

public sealed class MCQQuestion : Question
{
    public ICollection<Choice> Choices { get; set; } = new List<Choice>();
}
