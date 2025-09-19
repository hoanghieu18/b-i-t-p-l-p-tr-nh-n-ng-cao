using System;

class BaseConverter
{
    // Hàm lấy cơ số từ lựa chọn
    static int GetBaseFromChoice(int choice)
    {
        switch (choice)
        {
            case 1: return 2;   // Binary
            case 2: return 10;  // Decimal
            case 3: return 16;  // Hexadecimal
            default: return 10;
        }
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        while (true)
        {
            Console.WriteLine("\n===== CHƯƠNG TRÌNH ĐỔI CƠ SỐ =====");
            Console.WriteLine("Chọn hệ số của số nhập vào:");
            Console.WriteLine("1. Binary (2)");
            Console.WriteLine("2. Decimal (10)");
            Console.WriteLine("3. Hexadecimal (16)");
            Console.Write("Lựa chọn: ");
            int inputChoice = int.Parse(Console.ReadLine());
            int inputBase = GetBaseFromChoice(inputChoice);

            Console.WriteLine("\nChọn hệ số muốn chuyển đổi:");
            Console.WriteLine("1. Binary (2)");
            Console.WriteLine("2. Decimal (10)");
            Console.WriteLine("3. Hexadecimal (16)");
            Console.Write("Lựa chọn: ");
            int outputChoice = int.Parse(Console.ReadLine());
            int outputBase = GetBaseFromChoice(outputChoice);

            Console.Write("\nNhập giá trị: ");
            string inputValue = Console.ReadLine();

            try
            {
                // Chuyển số nhập vào về decimal
                int decimalValue = Convert.ToInt32(inputValue, inputBase);

                // Chuyển từ decimal sang hệ mong muốn
                string result = "";
                if (outputBase == 2)
                    result = Convert.ToString(decimalValue, 2);
                else if (outputBase == 10)
                    result = decimalValue.ToString();
                else if (outputBase == 16)
                    result = Convert.ToString(decimalValue, 16).ToUpper();

                Console.WriteLine($"\n👉 Kết quả: {result}");
            }
            catch
            {
                Console.WriteLine("X Giá trị nhập vào không hợp lệ cho hệ số đã chọn.");
            }

            Console.WriteLine("\nBạn có muốn tiếp tục? (Y/N): ");
            string cont = Console.ReadLine();
            if (cont.Equals("N", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Thoát chương trình.");
                break;
            }
        }
    }
}

