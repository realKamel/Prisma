using Microsoft.Extensions.Options;
using Prisma.Application.Abstractions.Ai.QuestionAnswerGrader;
using Prisma.Infrastructure.ExternalServices.Jev;
using Prisma.Infrastructure.ExternalServices.Jev.DTOs;

namespace Prisma.Infrastructure.Ai.QuestionAnswerGrading;

internal sealed class DecisionModelAnswerGrader(
    IDecisionModelClient client,
    IOptions<DecisionModelOptions> options
) : IQuestionAnswerGrader
{
    public async Task<AnswerGradingResult> GradeAsync(
        AnswerGradingInput input,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(input.Question);
        ArgumentException.ThrowIfNullOrWhiteSpace(input.ReferenceAnswer);
        ArgumentException.ThrowIfNullOrWhiteSpace(input.StudentAnswer);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(input.MaxScore);

        var request = DecisionModelAnswerGraderHelper.CreateRequest(input, options.Value.Model);

        var response = await client.EvaluateAsync(request, cancellationToken);

        if (
            !response.Answers.TryGetValue(
                DecisionModelAnswerGraderHelper.AnswerGrading,
                out var answer
            )
        )
        {
            throw new InvalidOperationException(
                "The decision model did not return an answer grading result"
            );
        }

        if (answer.Type != SystemOneQuestionType.Score)
        {
            throw new InvalidOperationException(
                "The decision model returned an unexpected answer type"
            );
        }

        if (answer.Score is < 0m or > DecisionModelAnswerGraderHelper.MaxGradingLevel)
        {
            throw new InvalidOperationException(
                "The decision model returned an invalid grading score"
            );
        }

        var score = answer.Score / DecisionModelAnswerGraderHelper.MaxGradingLevel * input.MaxScore;

        return new AnswerGradingResult(
            Score: score,
            MaxScore: input.MaxScore,
            answer.Confidence,
            Feedback: null
        );
    }
}
