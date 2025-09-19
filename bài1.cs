using System;

class MaTran
{
    private int[,] data;
    private int[,] data;
    private int rows, cols;

    public MaTran(int rows, int cols)
    {
        this.rows = rows;
        this.cols = cols;
        data = new int[rows, cols];
    }

    public int Rows => rows;
    public int Cols => cols;

    // Nhập ma trận
    public void Nhap(string name)
    {
        Console.WriteLine($"Nhập ma trận {name}:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"[{i},{j}] = ");
                data[i, j] = int.Parse(Console.ReadLine());
            }
        }
    }

    // Hiển thị ma trận
    public void HienThi(string name)
    {
        Console.WriteLine($"\n--- Ma trận {name} ---");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{data[i, j],5}");
            }
            Console.WriteLine();
        }
    }

    // Cộng 2 ma trận
    public static MaTran Cong(MaTran A, MaTran B)
    {
        if (A.rows != B.rows || A.cols != B.cols)
        {
            Console.WriteLine("❌ Không thể cộng, kích thước không bằng nhau!");
            return null;
        }

        MaTran C = new MaTran(A.rows, A.cols);
        for (int i = 0; i < A.rows; i++)
            for (int j = 0; j < A.cols; j++)
                C.data[i, j] = A.data[i, j] + B.data[i, j];
        return C;
    }

    // Nhân 2 ma trận
    public static MaTran Nhan(MaTran A, MaTran B)
    {
        if (A.cols != B.rows)
        {
            Console.WriteLine("❌ Không thể nhân, số cột A phải bằng số dòng B!");
            return null;
        }

        MaTran C = new MaTran(A.rows, B.cols);
        for (int i = 0; i < A.rows; i++)
            for (int j = 0; j < B.cols; j++)
            {
                int sum = 0;
                for (int k = 0; k < A.cols; k++)
                    sum += A.data[i, k] * B.data[k, j];
                C.data[i, j] = sum;
            }
        return C;
    }

    // Chuyển vị
    public MaTran ChuyenVi()
    {
        MaTran T = new MaTran(cols, rows);
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                T.data[j, i] = data[i, j];
        return T;
    }

    // Tìm max, min
    public void TimMaxMin(out int max, out int min)
    {
        max = data[0, 0];
        min = data[0, 0];
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
            {
                if (data[i, j] > max) max = data[i, j];
                if (data[i, j] < min) min = data[i, j];
            }
    }

    // Định thức (nếu vuông)
    public int DinhThuc()
    {
        if (rows != cols)
            throw new InvalidOperationException("❌ Ma trận không vuông, không có định thức!");
        return TinhDet(data, rows);
    }

    private int TinhDet(int[,] mat, int n)
    {
        if (n == 1) return mat[0, 0];
        if (n == 2) return mat[0, 0] * mat[1, 1] - mat[0, 1] * mat[1, 0];

        int det = 0;
        int[,] temp = new int[n, n];
        int sign = 1;

        for (int f = 0; f < n; f++)
        {
            LayPhuHop(mat, temp, 0, f, n);
            det += sign * mat[0, f] * TinhDet(temp, n - 1);
            sign = -sign;
        }
        return det;
    }

    private void LayPhuHop(int[,] mat, int[,] temp, int p, int q, int n)
    {
        int i = 0, j = 0;
        for (int row = 0; row < n; row++)
            for (int col = 0; col < n; col++)
                if (row != p && col != q)
                {
                    temp[i, j++] = mat[row, col];
                    if (j == n - 1)
                    {
                        j = 0;
                        i++;
                    }
                }
    }

    // Kiểm tra đối xứng
    public bool DoiXung()
    {
        if (rows != cols) return false;
        for (int i = 0; i < rows; i++)
            for (int j = i + 1; j < cols; j++)
                if (data[i, j] != data[j, i])
                    return false;
        return true;
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Nhập ma trận A
        Console.Write("Số dòng của A: ");
        int m = int.Parse(Console.ReadLine());
        Console.Write("Số cột của A: ");
        int n = int.Parse(Console.ReadLine());
        MaTran A = new MaTran(m, n);
        A.Nhap("A");

        // Nhập ma trận B
        Console.Write("Số dòng của B: ");
        int p = int.Parse(Console.ReadLine());
        Console.Write("Số cột của B: ");
        int q = int.Parse(Console.ReadLine());
        MaTran B = new MaTran(p, q);
        B.Nhap("B");

        int choice;
        do
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1. Hiển thị ma trận A và B");
            Console.WriteLine("2. Cộng A + B");
            Console.WriteLine("3. Nhân A x B");
            Console.WriteLine("4. Chuyển vị A");
            Console.WriteLine("5. Tìm max/min trong A");
            Console.WriteLine("6. Định thức của A");
            Console.WriteLine("7. Kiểm tra A có đối xứng không");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn chức năng: ");
            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    A.HienThi("A");
                    B.HienThi("B");
                    break;

                case 2:
                    MaTran C = MaTran.Cong(A, B);
                    if (C != null) C.HienThi("A + B");
                    break;

                case 3:
                    MaTran D = MaTran.Nhan(A, B);
                    if (D != null) D.HienThi("A x B");
                    break;

                case 4:
                    A.ChuyenVi().HienThi("Aᵀ");
                    break;

                case 5:
                    A.TimMaxMin(out int max, out int min);
                    Console.WriteLine($"Max trong A = {max}, Min trong A = {min}");
                    break;

                case 6:
                    try
                    {
                        Console.WriteLine($"Định thức A = {A.DinhThuc()}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;

                case 7:
                    Console.WriteLine(A.DoiXung() ? "A là ma trận đối xứng." : "A không đối xứng.");
                    break;

                case 0:
                    Console.WriteLine("Thoát chương trình.");
                    break;

                default:
                    Console.WriteLine("❌ Lựa chọn không hợp lệ!");
                    break;
            }

        } while (choice != 0);
    }
}
