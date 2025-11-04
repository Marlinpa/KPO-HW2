using System;
using System.IO;
using System.Text.RegularExpressions;

namespace lib_bigHW1.Validators
{
    public class PathValidator
    {
        private readonly string[] _allowedFormats;

        public PathValidator(params string[] allowedFormats)
        {
            if (allowedFormats == null || allowedFormats.Length == 0)
            {
                throw new ArgumentException("Список допустимых форматов не может быть пустым.");
            }

            _allowedFormats = allowedFormats;
        }

        /// <summary>
        /// Проверяет, содержит ли путь запрещенные символы.
        /// </summary>
        private static bool ContainsInvalidChars(string path)
        {
            // Запрещенные символы: < > : " | ? *
            return Regex.IsMatch(path, @"[<>""|?*]");
        }

        /// <summary>
        /// Проверяет, является ли путь абсолютным.
        /// </summary>
        private static bool IsAbsolutePath(string path)
        {
            return Path.IsPathRooted(path);
        }

        /// <summary>
        /// Проверяет, соответствует ли расширение файла допустимым форматам.
        /// </summary>
        private bool IsValidFileFormat(string path)
        {
            var extension = Path.GetExtension(path)?.TrimStart('.');
            return !string.IsNullOrEmpty(extension) && Array.Exists(_allowedFormats, format => format.Equals(extension, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Проверяет, существует ли директория.
        /// </summary>
        private static bool IsDirectoryExists(string path)
        {
            return Directory.Exists(path);
        }

        /// <summary>
        /// Получает корректный путь до файла от пользователя.
        /// </summary>
        public string GetFilePath(string message = "Введите путь к файлу: ", bool infoFlag = true)
        {
            if (infoFlag)
            {
                Console.WriteLine("Путь не должен содержать запрещенных символов: < > \" | ? *");
            }

            while (true)
            {
                Console.Write(message);
                var path = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(path))
                {
                    Console.WriteLine("Путь не может быть пустым. Попробуйте снова.");
                    continue;
                }

                if (ContainsInvalidChars(path))
                {
                    Console.WriteLine("Путь содержит запрещенные символы. Попробуйте снова.");
                    continue;
                }

                if (!IsAbsolutePath(path))
                {
                    Console.WriteLine("Указан не абсолютный путь. Попробуйте снова.");
                    continue;
                }

                if (!IsValidFileFormat(path))
                {
                    Console.WriteLine($"Недопустимый формат файла. Допустимые форматы: {string.Join(", ", _allowedFormats)}.");
                    continue;
                }

                return path;
            }
        }

        /// <summary>
        /// Получает корректный путь до директории от пользователя.
        /// </summary>
        public string GetDirectoryPath(string message = "Введите путь к директории: ", bool infoFlag = true)
        {
            if (infoFlag)
            {
                Console.WriteLine("Путь не должен содержать запрещенных символов: < > : \" | ? *");
            }

            while (true)
            {
                Console.Write(message);
                var path = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(path))
                {
                    Console.WriteLine("Путь не может быть пустым. Попробуйте снова.");
                    continue;
                }

                if (ContainsInvalidChars(path))
                {
                    Console.WriteLine("Путь содержит запрещенные символы. Попробуйте снова.");
                    continue;
                }

                if (!IsAbsolutePath(path))
                {
                    Console.WriteLine("Указан не абсолютный путь. Попробуйте снова.");
                    continue;
                }

                if (!IsDirectoryExists(path))
                {
                    Console.WriteLine("Указанная директория не существует. Попробуйте снова.");
                    continue;
                }

                return path;
            }
        }
    }
}