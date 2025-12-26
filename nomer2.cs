using System;
using System.Collections;
using System.Collections.Generic;

public class MyList<T>
{
    private T[] items;
    private int count;
    private int capacity;
    
    public MyList(int capacity = 4)
    {
        this.capacity = capacity;
        items = new T[capacity];
        count = 0;
    }
    
    public void Add(T item)
    {
        if (count == capacity) 
        {
            int newCapacity = capacity * 2;
            T[] newItems = new T[newCapacity];
            
            for (int i = 0; i < count; i++) 
            {
                newItems[i] = items[i];
            }
            
            items = newItems;
            capacity = newCapacity;
        }
        
        items[count] = item;
        count++;
    }
    
    public T this[int index] //Позволяет читать и изменять элементы по индексу
    {
        get
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException($"Индекс {index} вне диапазона [0, {count - 1}]");
            return items[index];
        }
        set
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException($"Индекс {index} вне диапазона [0, {count - 1}]");
            items[index] = value;
        }
    }
    
    public int Count 
    {
        get { return count; }
    }
    
    public IEnumerator<T> GetEnumerator() 
    {
        return new MyListEnumerator(this);
    }
    
    private class MyListEnumerator : IEnumerator<T> //для foreach
    {
        private MyList<T> list;
        private int currentIndex;
        private T currentItem;

        public MyListEnumerator(MyList<T> list)
        {
            this.list = list;
            currentIndex = -1;
            currentItem = default(T);
        }

        public T Current //Возвращает текущий элемент типа T
        {
            get { return currentItem; }
        }

        object IEnumerator.Current //Возвращает текущий элемент как object
        {
            get { return Current; }
        }

        public bool MoveNext()
        {
            if (++currentIndex >= list.count)
            {
                return false;
            }
            else
            {
                currentItem = list.items[currentIndex];
            }
            return true;
        }

        public void Reset() //Позволяет начать перебор заново
        {
            currentIndex = -1;
            currentItem = default(T);
        }

        public void Dispose()
        {
            
        }
    }
}

class MyListNonGeneric<T> : IEnumerable //для yield
{
    private T[] items;
    private int count;
    private int capacity;

    public MyListNonGeneric(int capacity = 4)
    {
        this.capacity = capacity;
        items = new T[capacity];
        count = 0;
    }

    public void Add(T item)
    {
        if (count == capacity)
        {
            int newCapacity = capacity * 2;
            T[] newItems = new T[newCapacity];
            
            for (int i = 0; i < count; i++)
            {
                newItems[i] = items[i];
            }
            
            items = newItems;
            capacity = newCapacity;
        }
        
        items[count] = item;
        count++;
    }

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException("Индекс вне границ списка");
            return items[index];
        }
        set
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException("Индекс вне границ списка");
            items[index] = value;
        }
    }

    public int Count
    {
        get { return count; }
    }
    
    public IEnumerator GetEnumerator()
    {
        for (int i = 0; i < count; i++)
        {
            yield return items[i];
        }
    }
}

class Program
{
    static void Main()
    {
        MyList<string> myStringList = new MyList<string>();
        
        myStringList.Add("4");
        myStringList.Add("9");
        myStringList.Add("15");
        myStringList.Add("19"); 
        myStringList.Add("1");     
        
        Console.WriteLine($"Количество элементов: {myStringList.Count}");
        Console.WriteLine("Элементы :");
        foreach (string item in myStringList)
        {
            Console.WriteLine($"  - {item}");
        }
        
        Console.WriteLine("\n Работа с индексатором:");
        Console.WriteLine($"myStringList[0] = {myStringList[0]}");
        Console.WriteLine($"myStringList[2] = {myStringList[2]}");
        
        myStringList[1] = "Измененный второй";
        Console.WriteLine($"После изменения: myStringList[1] = {myStringList[1]}");
        
        Console.WriteLine("\n Расширение :");
        MyList<int> numbers = new MyList<int>(2); 
        
        for (int i = 1; i <= 10; i++)
        {
            numbers.Add(i * 10);
            Console.WriteLine($"Добавлен {i * 10}, всего элементов: {numbers.Count}");
        }

        Console.WriteLine("Все числа:");
        foreach (int num in numbers)
        {
            Console.Write($"{num} ");
        }
        
        Console.WriteLine();
        
        MyList<bool> flags = new MyList<bool>();
        flags.Add(true);
        flags.Add(false);
        flags.Add(true);
        Console.WriteLine("Логические значения:");
        for (int i = 0; i < flags.Count; i++)
        {
            Console.WriteLine($"  flags[{i}] = {flags[i]}");
        }

    }
}
