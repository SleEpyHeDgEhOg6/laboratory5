using System;
using System.Collections;
using System.Collections.Generic;

public class MyDictionary<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>
{
    private KeyValuePair<TKey, TValue>[] items;
    private int count;
    private int capacity;
    
    public MyDictionary(int capacity = 4)
    {
        this.capacity = capacity;
        items = new KeyValuePair<TKey, TValue>[capacity];
        count = 0;
    }
    
    public void Add(TKey key, TValue value)
    {
        for (int i = 0; i < count; i++) 
        {
            if (items[i].Key.Equals(key))
                throw new ArgumentException("Элемент с таким ключом уже существует");
        }
        
        if (count == capacity)
        {
            capacity *= 2;
            KeyValuePair<TKey, TValue>[] newItems = new KeyValuePair<TKey, TValue>[capacity];
            
            for (int i = 0; i < count; i++) 
            {
                newItems[i] = items[i];
            }
            
            items = newItems;
        }

        items[count] = new KeyValuePair<TKey, TValue>(key, value);
        count++;
    }
    
    public TValue this[TKey key] 
    {
        get //читаем 
        {
            for (int i = 0; i < count; i++)
            {
                if (items[i].Key.Equals(key))
                    return items[i].Value;
            }
            throw new KeyNotFoundException("Ключ не найден");
        }
        set //записываем
        {
            for (int i = 0; i < count; i++)
            {
                if (items[i].Key.Equals(key))
                {
                    items[i] = new KeyValuePair<TKey, TValue>(key, value);
                    return;
                }
            }
            Add(key, value);
        }
    }
    
    public int Count => count;
    
    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() 
    {
        for (int i = 0; i < count; i++)
        {
            yield return items[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

class Program
{
    static void Main()
    {
        MyDictionary<string, string> dictt = new MyDictionary<string, string>();
        
        dictt.Add("trip", "поездка");
        dictt.Add("flat", "квартира");
        dictt.Add("city", "город");
        dictt.Add("bird", "птица");
        
        Console.WriteLine($"Количество элементов: {dictt.Count}");
        
        Console.WriteLine("Все слова и их перевод:");
        foreach (var pair in dictt)
        {
            Console.WriteLine($"  {pair.Key} -> {pair.Value}");
        }
        
        Console.WriteLine("\nРабота с индексатором:");
        Console.WriteLine($"Перевод слова trip: {dictt["trip"]}");
        Console.WriteLine($"Перевод слова city: {dictt["city"]}");
        
        Console.WriteLine("\nИзменяем :");
        dictt["flat"] = "плоский";
        Console.WriteLine($"Новый перевод слова flat: {dictt["flat"]}");
        
        Console.WriteLine("\nДобавляем:");
        dictt["car"] = "машина";
        Console.WriteLine($"Перевод слова car: {dictt["car"]}");
        Console.WriteLine($"Теперь в словаре: {dictt.Count} элементов");
        
        Console.WriteLine("\nСловарь с числовыми ключами и значениями:");
        MyDictionary<int, string> numbers = new MyDictionary<int, string>();
        
        numbers.Add(1, "Один");
        numbers.Add(2, "Два");
        numbers.Add(3, "Три");
        numbers[4] = "Четыре"; 
        numbers[2] = "Два (изменено)"; 
        
        Console.WriteLine("Числа:");
        foreach (var pair in numbers)
        {
            Console.WriteLine($"  {pair.Key} -> {pair.Value}");
        }
        
        Console.WriteLine("\nРасширение словаря:");
        MyDictionary<string, int> ages = new MyDictionary<string, int>(2);
        
        Console.WriteLine("Добавляем в словарь:");
        string[] people = { "Анна", "Борис", "Виктор", "Дарья", "Елена" };
        
        for (int i = 0; i < people.Length; i++)
        {
            ages.Add(people[i], 20 + i);
            Console.WriteLine($"  Добавлен {people[i]}, возраст: {ages[people[i]]}, всего: {ages.Count} человек");
        }
        
        Console.WriteLine("\n Поиск людей определенного возраста:");
        Console.WriteLine("Люди старше 23 лет:");
        foreach (var person in ages)
        {
            if (person.Value > 23)
            {
                Console.WriteLine($"  {person.Key} - {person.Value} лет");
            }
        }
        
    }
}
