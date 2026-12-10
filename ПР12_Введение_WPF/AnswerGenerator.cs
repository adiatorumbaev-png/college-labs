using System;

namespace PR12
{
    public static class AnswerGenerator
    {
        private static string[] answers = new string[]
        {
            "Спроси еще раз",
            "Не могу сразу сказать",
            "Без сомнений",
            "Это действительно так",
            "Сосредоточься и спроси снова",
            "Нет",
            "Именно так",
            "Да, действительно.",
            "Я так не считаю.",
            "Лучше не говори ничего",
            "Очень сомнительно.",
            "Вероятно это так.",
            "Конечно.",
            "Можете быть уверены.",
            "Хорошая точка зрения.",
            "Да."
        };

        public static string GetRandomAnswer()
        {
            return answers[new Random().Next(answers.Length)];
        }
    }
}
