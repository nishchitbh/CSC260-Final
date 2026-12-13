using System;
using System.Collections.Generic;
using System.Text;

using AgentAAS.Interfaces;

namespace AgentAAS.Agents
{
    public class ConversationalRagAgent : RagAgent
    {
        private readonly Queue<
            (string Question, string Answer)
        > history = new();

        private const int MaxHistory = 5;

        public override void Remember(
            string question,
            string answer)
        {
            history.Enqueue((question, answer));

            while (history.Count > MaxHistory)
            {
                history.Dequeue();
            }
        }

        private string GetHistory()
        {
            StringBuilder builder = new();

            foreach (var turn in history)
            {
                builder.AppendLine(
                    $"User: {turn.Question}");

                builder.AppendLine(
                    $"Assistant: {turn.Answer}");

                builder.AppendLine();
            }

            return builder.ToString();
        }

        public override async Task<string> RewriteQueryAsync(
            string question,
            ILanguageModel llm)
        {
            if (history.Count == 0)
                return question;

            string prompt = $"""
                Rewrite the user's latest question into a
                standalone search query using the conversation
                history.

                Do not answer the question.
                Do not introduce new facts.
                If the question is already standalone,
                return it unchanged.

                Return only the rewritten question.

                Conversation history:
                {GetHistory()}

                Latest question:
                {question}

                Standalone question:
                """;

            string rewritten = await llm.GenerateAsync(prompt);

            if (string.IsNullOrWhiteSpace(rewritten))
                return question;

            return rewritten.Trim();
        }

        public override string BuildPrompt(
            string question,
            List<string> context,
            string systemPrompt)
        {
            string contextText = string.Join(
                "\n\n",
                context
            );

            return $"""
                {systemPrompt}

                Use the retrieved document context to answer.
                Use conversation history to understand references
                and follow-up questions.

                Do not invent missing document information.
                If the context is insufficient, say so.

                Conversation history:
                {GetHistory()}

                Retrieved document context:
                {contextText}

                Latest question:
                {question}

                Answer:
                """;
        }
    }
}