namespace Prisma.Application.Abstractions.Ai.QuestionAnswerGrader;

/// <summary>
/// Evaluates a student's answer against the question's expected answer
/// and grading guidance.
/// </summary>
public interface IQuestionAnswerGrader
{
    /// <summary>
    /// Grades a student's answer and returns the suggested score
    /// along with the grading confidence.
    /// </summary>
    /// <param name="input">
    /// The question, reference answer, grading guidance,
    /// student answer, and maximum score.
    /// </param>
    /// <param name="cancellationToken">
    /// A token used to cancel the grading operation.
    /// </param>
    /// <returns>
    /// The suggested score, maximum score, and confidence of the grading result.
    /// </returns>
    Task<AnswerGradingResult> GradeAsync(
        AnswerGradingInput input,
        CancellationToken cancellationToken = default
    );
}
