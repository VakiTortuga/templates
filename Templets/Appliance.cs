using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace templets
{
    /// <summary>
    /// Цвет техники
    /// </summary>
    public enum Color
    {
        None, Red, White, Green, Blue, Black, Pink
    }

    /// <summary>
    /// Класс бытовой техники
    /// </summary>
    public class Appliance : ICloneable, IComparable<Appliance>
    {
        /// <summary>
        /// Структура, хранящая информацию о приборе
        /// </summary>
        /// <remarks>Никакой валидации данных у структуры нет.</remarks>
        public struct Info
        {
            /// <summary>
            /// Бренд прибора
            /// </summary>
            public string? brand;
            /// <summary>
            /// Модель прибора
            /// </summary>
            public string? model;
            /// <summary>
            /// Цена прибора в рублях
            /// </summary>
            public float price;
            /// <summary>
            /// Цвет прибора
            /// </summary>
            public Color color;

            /// <summary>
            /// Конструктор с параметрами
            /// </summary>
            /// <param name="brand">бренд</param>
            /// <param name="model">модель</param>
            /// <param name="price">цена в рублях</param>
            /// <param name="color">цвет</param>
            public Info(string? brand, string? model, float price, Color color)
            {
                this.brand = brand;
                this.model = model;
                this.price = price;
                this.color = color;
            }
        }

        // Поля

        private Info _info;

        // Константы

        /// <summary>
        /// Максимальная длина названия бенда и модели
        /// </summary>
        public static readonly byte MAX_STR_LEN = 30;
        /// <summary>
        /// Значение по умолчанию для бренда
        /// </summary>
        public static readonly string EMPTY_BRAND = "не указан";
        /// <summary>
        /// Значение по умолчанию для модели
        /// </summary>
        public static readonly string EMPTY_MODEL = "не указана";
        /// <summary>
        /// Минимальная цена в рублях
        /// </summary>
        public static readonly float MIN_PRICE = 1000.0f;
        /// <summary>
        /// максимальная цена в рублях
        /// </summary>
        public static readonly float MAX_PRICE = 100000.0f;
        /// <summary>
        /// Цвет прибора по умлолчанию
        /// </summary>
        public static readonly Color EMPTY_COLOR = Color.None;

        // Свойства


        /// <summary>
        /// Получение значения бренда.
        /// Установка значения бренда с проверкой
        /// </summary>
        /// <exception cref="ArgumentException">Возникает, когда строка бренда пуста или длиннее определенного значения</exception>
        public string? Brand 
        {
            get => _info.brand;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length > MAX_STR_LEN) throw new ArgumentException("Некорректное название бренда!");
                else _info.brand = value;
            }
        }

        /// <summary>
        /// Получение значения модели.
        /// Установка значения модели с проверкой
        /// </summary>
        /// <exception cref="ArgumentException">Возникает, когда строка модели пуста или длиннее определенного значения</exception>
        public string? Model
        {
            get =>_info.model;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length > MAX_STR_LEN) throw new ArgumentException("Некорректное название модели!");
                else _info.model = value;
            }
        }

        /// <summary>
        /// Получение значения цены в рублях.
        /// Установка значения цены с проверкой
        /// </summary>
        /// <exception cref="ArgumentException">Возникает, когда цена выходит за интервал корректных значений</exception>
        public float Price
        {
            get => _info.price;
            set
            {
                if (value >= MIN_PRICE && value <= MAX_PRICE) _info.price = value;
                else throw new ArgumentException("Некорректное значение цены!");
            }
        }
        /// <summary>
        /// Получение/установка значения цвета
        /// </summary>
        public Color Color
        { 
            get => _info.color;
            set => _info.color = value;
        }


        // Конструкторы

        protected Appliance()
        {
            _info = new Info(EMPTY_BRAND, EMPTY_MODEL, MIN_PRICE, EMPTY_COLOR);
        }

        /// <summary>
        /// Конструктор для техники
        /// </summary>
        /// <param name="info">Структура с информацией для инициализации</param>
        public Appliance(Info info) : this()
        {
            Brand = info.brand;
            Model = info.model;
            Price = info.price;
            Color = info.color;
        }

        // Методы

        /// <summary>
        /// Вывод информации о приборе
        /// </summary>
        public virtual void PrintInfo()
        {
            Console.WriteLine($"Марка - {Brand}, модель - {Model}.");
            Console.WriteLine($"Цвет модели - {Color}. Цена - {Price} рублей.");
        }

        public static Color IntToColor(int? num) => num switch
        {
            1 => Color.Red,
            2 => Color.White,
            3 => Color.Green,
            4 => Color.Blue,
            5 => Color.Black,
            6 => Color.Pink,
            _ => Color.None
        };

        /// <summary>
        /// Глубокое копирование объекта
        /// </summary>
        public object Clone()
        {
            return new Appliance(new Info(
                brand: Brand,
                model: Model,
                price: Price,
                color: Color
            ));
        }

        /// <summary>
        /// Сравнение приборов по цене
        /// </summary>
        public int CompareTo(Appliance? other)
        {
            if (other == null) return 1;
            if (other == this) return 0;
            return Price.CompareTo(other.Price);
        }

        /// <summary>
        /// Сравнение по бренду и модели
        /// </summary>
        public class ApplianceBrandModelComparer : IComparer<Appliance>
        {
            public int Compare(Appliance? x, Appliance? y)
            {
                if (x == null && y == null) return 0;
                if (x == null) return -1;
                if (y == null) return 1;

                int brandCompare = string.Compare(x.Brand, y.Brand, StringComparison.Ordinal);
                if (brandCompare != 0) return brandCompare;

                return string.Compare(x.Model, y.Model, StringComparison.Ordinal);
            }
        }

        /// <summary>
        /// Сравнение по цвету
        /// </summary>
        public class ApplianceColorComparer : IComparer<Appliance>
        {
            public int Compare(Appliance? x, Appliance? y)
            {
                if (x == null && y == null) return 0;
                if (x == null) return -1;
                if (y == null) return 1;

                return x.Color.CompareTo(y.Color);
            }
        }
    }
}
