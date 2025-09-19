using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace TextProcessorApp
{
    class TextProcessor
    {
        // Hàm chuẩn hóa văn bản
        public static string NormalizeText(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            // Xóa khoảng trắng thừa (chỉ giữ 1 khoảng trắng giữa các từ)
            string text = Regex.Replace(input.Trim(), @"\s+", " ");

            // Chuyển ký tự đầu mỗi câu thành chữ hoa
            // Câu kết thúc bởi . ! ?
            string pattern = @"(^\s*[a-z])|([\.!\?]\s+[a-z])";
            text = Regex.Replace(text, pattern, m => m.Value.ToUpper());

            return text;
        }

        // Hàm tách từ và đếm tần suất
        public static Dictionary<string, int> WordFrequency(string text)
        {
            var freq = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            // Tách từ theo ký tự không phải chữ
            var words = Regex.Split(text.ToLower(), @"\W+")
                             .Where(w => !string.IsNullOrWhiteSpace(w));

            foreach (var word in words)
            {
                if (freq.ContainsKey(word))
                    freq[word]++;
                else
                    freq[word] = 1;
            }

            return freq;
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== TEXT PROCESSOR ===");
            Console.WriteLine("Nhập đoạn văn bản:");
            string input = Console.ReadLine();

            // Chuẩn hóa
            string normalized = NormalizeText(input);

            // Thống kê
            var freq = WordFrequency(normalized);
            int totalWords = freq.Values.Sum();
            int distinctWords = freq.Keys.Count;

            // Kết quả
            Console.WriteLine("\n--- Văn bản sau chuẩn hóa ---");
            Console.WriteLine(normalized);

            Console.WriteLine("\n--- Thống kê ---");
            Console.WriteLine($"Tổng số từ: {totalWords}");
            Console.WriteLine($"Số lượng từ khác nhau: {distinctWords}");

            Console.WriteLine("\n--- Bảng tần suất từ ---");
            Console.WriteLine("{0,-15} {1,5}", "Từ", "Số lần");
            Console.WriteLine(new string('-', 25));
            foreach (var kvp in freq.OrderByDescending(x => x.Value).ThenBy(x => x.Key))
            {
                Console.WriteLine("{0,-15} {1,5}", kvp.Key, kvp.Value);
            }

            Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}
