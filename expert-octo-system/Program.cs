//Задание 1
//Создайте структуру «Трёхмерный вектор». Определите внутри неё необходимые поля и методы. Реализуйте
//следующую функциональность:
//■ Умножение вектора на число;
//■ Сложение векторов;
//■ Вычитание векторов.

using System;

struct Vector3D
{
    public double X;
    public double Y;
    public double Z;

    public Vector3D(double x, double y, double z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public static Vector3D operator *(Vector3D v, double scalar)
    {
        return new Vector3D(v.X * scalar, v.Y * scalar, v.Z * scalar);
    }

    public static Vector3D operator +(Vector3D v1, Vector3D v2)
    {
        return new Vector3D(v1.X + v2.X, v1.Y + v2.Y, v1.Z + v2.Z);
    }

    public static Vector3D operator -(Vector3D v1, Vector3D v2)
    {
        return new Vector3D(v1.X - v2.X, v1.Y - v2.Y, v1.Z - v2.Z);
    }

    public override string ToString()
    {
        return $"({X}, {Y}, {Z})";
    }
}

//Задание 2
//Создайте структуру «Десятичное число». Определите внутри неё необходимые поля и методы. Реализуйте
//следующую функциональность:
//■ Перевод числа в двоичную систему;
//■ Перевод числа в восьмеричную систему;
//■ Перевод числа в шестнадцатеричную систему.

using System;

struct DecimalNumber
{
    public int Value;

    public DecimalNumber(int value)
    {
        Value = value;
    }

    public string ToBinary()
    {
        return Convert.ToString(Value, 2);
    }

    public string ToOctal()
    {
        return Convert.ToString(Value, 8);
    }

    public string ToHex()
    {
        return Convert.ToString(Value, 16).ToUpper();
    }
}

//Задание 3
//Создайте структуру «RGB цвет». Определите внутри
//неё необходимые поля и методы. Реализуйте следующую
//функциональность:
//■ Перевод в HEX формат;
//■ Перевод в HSL;
//■ Перевод в CMYK.

using System;

struct RGB
{
    public int R;
    public int G;
    public int B;

    public RGB(int r, int g, int b)
    {
        R = r;
        G = g;
        B = b;
    }

    public string ToHex()
    {
        return $"#{R:X2}{G:X2}{B:X2}";
    }

    public (double H, double S, double L) ToHSL()
    {
        double r = R / 255.0;
        double g = G / 255.0;
        double b = B / 255.0;

        double max = Math.Max(r, Math.Max(g, b));
        double min = Math.Min(r, Math.Min(g, b));
        double h = 0, s = 0, l = (max + min) / 2.0;

        if (max != min)
        {
            double d = max - min;
            s = l > 0.5 ? d / (2 - max - min) : d / (max + min);

            if (max == r)
                h = (g - b) / d + (g < b ? 6 : 0);
            else if (max == g)
                h = (b - r) / d + 2;
            else
                h = (r - g) / d + 4;

            h /= 6;
        }

        return (H: h * 360, S: s * 100, L: l * 100);
    }

    public (double C, double M, double Y, double K) ToCMYK()
    {
        double r = R / 255.0;
        double g = G / 255.0;
        double b = B / 255.0;

        double k = 1 - Math.Max(r, Math.Max(g, b));
        double c = (1 - r - k) / (1 - k);
        double m = (1 - g - k) / (1 - k);
        double y = (1 - b - k) / (1 - k);

        if (k == 1) c = m = y = 0;

        return (C: c * 100, M: m * 100, Y: y * 100, K: k * 100);
    }
}